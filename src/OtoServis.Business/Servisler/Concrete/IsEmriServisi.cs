using OtoServis.Business.Guvenlik;
using OtoServis.Business.Modeller;
using OtoServis.Business.Servisler.Abstract;
using OtoServis.DataAccess;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Business.Servisler.Concrete;

/// <summary>
/// Sistemin kalbi: iş emri açma, kalem ekleme/silme, durum değiştirme.
///
/// Kuralların bir kısmı IsEmri sınıfının KENDİSİNDE (durum geçiş tablosu, teslimde kalem şartı...),
/// birden fazla nesneyi ilgilendiren kurallar ise BURADA uygulanır:
///   - Parça eklenince stok düşer, kalem silinince / iş iptal edilince stok geri eklenir.
///   - Bir aracın aynı anda yalnızca bir açık iş emri olabilir.
///   - "Onarımda" durumuna geçmek için usta atanmış olmalıdır.
/// Hepsi tek bir Unit of Work içinde kaydedilir: ya hepsi olur ya hiçbiri.
/// </summary>
public class IsEmriServisi(Func<IUnitOfWork>? uowFabrikasi = null) : ServisTabani(uowFabrikasi), IIsEmriServisi
{
    // ---------------- Sorgular ----------------

    public async Task<List<IsEmri>> ListeleAsync(IsEmriDurumu? durum = null, DateTime? baslangic = null, DateTime? bitis = null)
    {
        await using var uow = YeniUow();
        return await uow.IsEmirleri.DetayliListeleAsync(durum, baslangic, bitis);
    }

    public async Task<IsEmri?> DetayGetirAsync(int id)
    {
        await using var uow = YeniUow();
        return await uow.IsEmirleri.DetayliGetirAsync(id);
    }

    public async Task<List<IsEmri>> AracGecmisiAsync(int aracId)
    {
        await using var uow = YeniUow();
        return await uow.IsEmirleri.AracGecmisiAsync(aracId);
    }

    // ---------------- Oluşturma ve bilgi güncelleme ----------------

    public async Task<IsEmri> OlusturAsync(int aracId, string sikayet, int girisKilometresi,
                                           int? ustaId = null, DateTime? tahminiTeslim = null)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici, PersonelRolu.ServisDanismani);

        await using var uow = YeniUow();

        var arac = await uow.Araclar.GetirAsync(aracId)
                   ?? throw new IsKuraliException("Araç bulunamadı.");

        var acikIsEmri = await uow.IsEmirleri.ListeleAsync(i => i.AracId == aracId
                                                              && i.Durum != IsEmriDurumu.TeslimEdildi
                                                              && i.Durum != IsEmriDurumu.IptalEdildi);
        if (acikIsEmri.Count > 0)
            throw new IsKuraliException($"{arac.Plaka} plakalı aracın zaten açık bir iş emri var ({acikIsEmri[0].IsEmriNo}).");

        if (ustaId.HasValue)
            await UstaKontrolAsync(uow, ustaId.Value);

        if (tahminiTeslim.HasValue && tahminiTeslim.Value.Date < DateTime.Today)
            throw new IsKuraliException("Tahmini teslim tarihi geçmiş bir tarih olamaz.");

        // Aracın kilometresi de güncellenir (geri gidemez kuralı Arac sınıfında).
        arac.KilometreGuncelle(girisKilometresi);

        var no = await uow.IsEmirleri.SonrakiIsEmriNoAsync();
        var isEmri = IsEmri.Olustur(no, aracId, Oturum.Kullanici.Id, sikayet, girisKilometresi);
        isEmri.UstaId = ustaId;
        isEmri.TahminiTeslimTarihi = tahminiTeslim;

        await uow.IsEmirleri.EkleAsync(isEmri);
        await uow.KaydetAsync();
        return isEmri;
    }

    public async Task BilgileriGuncelleAsync(int isEmriId, IsEmriBilgileri bilgiler)
    {
        await using var uow = YeniUow();
        var isEmri = await DuzenlenebilirIsEmriGetirAsync(uow, isEmriId);

        bool fiyatDegisti = isEmri.IskontoOrani != bilgiler.IskontoOrani || isEmri.KdvOrani != bilgiler.KdvOrani;
        if (fiyatDegisti)
            Oturum.YetkiKontrol(PersonelRolu.Yonetici, PersonelRolu.ServisDanismani); // Usta fiyat değiştiremez.

        if (bilgiler.UstaId.HasValue && bilgiler.UstaId != isEmri.UstaId)
            await UstaKontrolAsync(uow, bilgiler.UstaId.Value);

        isEmri.UstaId = bilgiler.UstaId;
        isEmri.Sikayet = bilgiler.Sikayet;
        isEmri.ArizaTespiti = string.IsNullOrWhiteSpace(bilgiler.ArizaTespiti) ? null : bilgiler.ArizaTespiti.Trim();
        isEmri.TahminiTeslimTarihi = bilgiler.TahminiTeslimTarihi;
        isEmri.IskontoOrani = bilgiler.IskontoOrani;
        isEmri.KdvOrani = bilgiler.KdvOrani;

        await uow.KaydetAsync();
    }

    public async Task YapayZekaOnerisiKaydetAsync(int isEmriId, string oneri)
    {
        await using var uow = YeniUow();
        var isEmri = await uow.IsEmirleri.GetirAsync(isEmriId)
                     ?? throw new IsKuraliException("İş emri bulunamadı.");

        isEmri.YapayZekaOnerisi = oneri;
        await uow.KaydetAsync();
    }

    // ---------------- Durum ----------------

    public async Task DurumDegistirAsync(int isEmriId, IsEmriDurumu yeniDurum, string? not = null)
    {
        var kullanici = Oturum.Kullanici;

        // Teslim ve iptal müşteriyle ilgili kararlardır; usta yapamaz.
        if (yeniDurum is IsEmriDurumu.TeslimEdildi or IsEmriDurumu.IptalEdildi)
            Oturum.YetkiKontrol(PersonelRolu.Yonetici, PersonelRolu.ServisDanismani);

        await using var uow = YeniUow();
        var isEmri = await uow.IsEmirleri.DetayliGetirAsync(isEmriId)
                     ?? throw new IsKuraliException("İş emri bulunamadı.");

        if (yeniDurum == IsEmriDurumu.Onarimda && isEmri.UstaId is null)
            throw new IsKuraliException("Onarıma başlamak için önce iş emrine bir usta atayın.");

        // Önce entity kendi kurallarını kontrol eder; geçersizse burada istisna fırlar ve hiçbir şey değişmez.
        isEmri.DurumDegistir(yeniDurum, kullanici.Id, not);

        // İptal edilen işte kullanılan parçalar stoğa geri döner.
        if (yeniDurum == IsEmriDurumu.IptalEdildi)
        {
            foreach (var kalem in isEmri.Kalemler.OfType<ParcaKalemi>())
            {
                var parca = await uow.Parcalar.GetirAsync(kalem.ParcaId);
                parca?.StokEkle(kalem.Miktar);
            }
        }

        await uow.KaydetAsync();
    }

    // ---------------- Kalemler ----------------

    public async Task ParcaEkleAsync(int isEmriId, int parcaId, int miktar)
    {
        await using var uow = YeniUow();
        var isEmri = await DuzenlenebilirIsEmriGetirAsync(uow, isEmriId);

        var parca = await uow.Parcalar.GetirAsync(parcaId)
                    ?? throw new IsKuraliException("Parça bulunamadı.");

        var kalem = new ParcaKalemi
        {
            ParcaId = parca.Id,
            Parca = parca,
            Miktar = miktar,
            BirimFiyat = parca.SatisFiyati,   // O anki fiyat kalemin içine kopyalanır.
            Aciklama = $"{parca.StokKodu} - {parca.Ad}"
        };

        parca.StokDus(miktar);     // Yetersiz stokta istisna fırlar, hiçbir şey kaydedilmez.
        isEmri.KalemEkle(kalem);

        await uow.KaydetAsync();
    }

    public async Task IscilikEkleAsync(int isEmriId, string aciklama, decimal saat, int? ustaId, decimal? saatlikUcret = null)
    {
        await using var uow = YeniUow();
        var isEmri = await DuzenlenebilirIsEmriGetirAsync(uow, isEmriId);

        Personel? usta = ustaId.HasValue ? await UstaKontrolAsync(uow, ustaId.Value) : null;

        // Ücret elle girilmediyse ustanın kayıtlı saatlik ücreti kullanılır.
        var ucret = saatlikUcret ?? usta?.SaatlikUcret
                    ?? throw new IsKuraliException("Usta seçilmediyse saatlik ücret girilmelidir.");

        isEmri.KalemEkle(new IscilikKalemi
        {
            Aciklama = aciklama,
            Saat = saat,
            UstaId = usta?.Id,
            SaatlikUcret = ucret
        });

        await uow.KaydetAsync();
    }

    public async Task KalemSilAsync(int isEmriId, int kalemId)
    {
        await using var uow = YeniUow();
        var isEmri = await uow.IsEmirleri.DetayliGetirAsync(isEmriId)
                     ?? throw new IsKuraliException("İş emri bulunamadı.");

        var kalem = isEmri.Kalemler.FirstOrDefault(k => k.Id == kalemId)
                    ?? throw new IsKuraliException("Kalem bulunamadı.");

        isEmri.KalemSil(kalem); // Teslim/iptal edilmiş işte istisna fırlar.

        // Silinen parça kalemiyse parça stoğa geri döner. "is" ile tür kontrolü + dönüşüm (pattern matching).
        if (kalem is ParcaKalemi parcaKalemi)
        {
            var parca = await uow.Parcalar.GetirAsync(parcaKalemi.ParcaId);
            parca?.StokEkle(parcaKalemi.Miktar);
        }

        await uow.KaydetAsync();
    }

    // ---------------- Yardımcılar ----------------

    private static async Task<IsEmri> DuzenlenebilirIsEmriGetirAsync(IUnitOfWork uow, int isEmriId)
    {
        var isEmri = await uow.IsEmirleri.DetayliGetirAsync(isEmriId)
                     ?? throw new IsKuraliException("İş emri bulunamadı.");
        if (!isEmri.DuzenlenebilirMi)
            throw new IsKuraliException("Teslim edilmiş veya iptal edilmiş iş emri değiştirilemez.");
        return isEmri;
    }

    private static async Task<Personel> UstaKontrolAsync(IUnitOfWork uow, int ustaId)
    {
        var usta = await uow.Personeller.GetirAsync(ustaId)
                   ?? throw new IsKuraliException("Usta bulunamadı.");
        if (usta.Rol != PersonelRolu.Usta)
            throw new IsKuraliException($"{usta.AdSoyad} bir usta değil ({usta.KisiTuru}).");
        if (!usta.AktifMi)
            throw new IsKuraliException($"{usta.AdSoyad} pasif durumda; iş atanamaz.");
        return usta;
    }
}
