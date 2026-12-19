using OtoServis.Business.Guvenlik;
using OtoServis.Business.Servisler.Abstract;
using OtoServis.DataAccess;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Business.Servisler.Concrete;

/// <summary>Yedek parça, kategori ve stok işlemleri.</summary>
public class ParcaServisi(Func<IUnitOfWork>? uowFabrikasi = null) : ServisTabani(uowFabrikasi), IParcaServisi
{
    public async Task<List<Parca>> ListeleAsync()
    {
        await using var uow = YeniUow();
        return await uow.Parcalar.KategorisiyleListeleAsync();
    }

    public async Task<List<Parca>> KritikStoklarAsync()
    {
        await using var uow = YeniUow();
        return await uow.Parcalar.KritikStoktakileriGetirAsync();
    }

    public async Task KaydetAsync(Parca parca)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici, PersonelRolu.ServisDanismani);

        if (parca.SatisFiyati < parca.AlisFiyati)
            throw new IsKuraliException("Satış fiyatı alış fiyatından düşük olamaz.");

        await using var uow = YeniUow();

        if (!await uow.ParcaKategorileri.VarMiAsync(k => k.Id == parca.KategoriId))
            throw new IsKuraliException("Lütfen bir kategori seçin.");

        if (await uow.Parcalar.VarMiAsync(p => p.StokKodu == parca.StokKodu && p.Id != parca.Id))
            throw new IsKuraliException($"'{parca.StokKodu}' stok kodu başka bir parçada kullanılıyor.");

        if (parca.Id == 0)
        {
            parca.Kategori = null!; // KategoriId yeterli (bkz. AracServisi'ndeki açıklama).
            await uow.Parcalar.EkleAsync(parca);
        }
        else
        {
            // Stok miktarı bu ekrandan DEĞİŞTİRİLMEZ; yalnızca stok girişi ve iş emirleriyle değişir.
            // Bu yüzden kayıt okunup sadece bilgi alanları kopyalanır.
            var kayit = await uow.Parcalar.GetirAsync(parca.Id)
                        ?? throw new IsKuraliException("Parça bulunamadı.");
            kayit.StokKodu = parca.StokKodu;
            kayit.Ad = parca.Ad;
            kayit.Marka = parca.Marka;
            kayit.AlisFiyati = parca.AlisFiyati;
            kayit.SatisFiyati = parca.SatisFiyati;
            kayit.KritikStokSeviyesi = parca.KritikStokSeviyesi;
            kayit.KategoriId = parca.KategoriId;
        }

        await uow.KaydetAsync();
    }

    public async Task SilAsync(int id)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici);

        await using var uow = YeniUow();
        var parca = await uow.Parcalar.GetirAsync(id)
                    ?? throw new IsKuraliException("Parça bulunamadı.");

        if (await uow.Parcalar.IsEmrindeKullanildiMiAsync(id))
            throw new IsKuraliException("Bu parça iş emirlerinde kullanılmış; geçmiş kayıtlar bozulmasın diye silinemez.");

        uow.Parcalar.Sil(parca);
        await uow.KaydetAsync();
    }

    public async Task StokGirisiAsync(int parcaId, int miktar)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici, PersonelRolu.ServisDanismani);

        await using var uow = YeniUow();
        var parca = await uow.Parcalar.GetirAsync(parcaId)
                    ?? throw new IsKuraliException("Parça bulunamadı.");

        parca.StokEkle(miktar);
        await uow.KaydetAsync();
    }

    // ---------------- Kategoriler ----------------

    public async Task<List<ParcaKategori>> KategorilerAsync()
    {
        await using var uow = YeniUow();
        var liste = await uow.ParcaKategorileri.ListeleAsync();
        return liste.OrderBy(k => k.Ad).ToList();
    }

    public async Task KategoriKaydetAsync(ParcaKategori kategori)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici, PersonelRolu.ServisDanismani);

        await using var uow = YeniUow();
        if (await uow.ParcaKategorileri.VarMiAsync(k => k.Ad == kategori.Ad && k.Id != kategori.Id))
            throw new IsKuraliException($"'{kategori.Ad}' adında bir kategori zaten var.");

        if (kategori.Id == 0)
            await uow.ParcaKategorileri.EkleAsync(kategori);
        else
            uow.ParcaKategorileri.Guncelle(kategori);

        await uow.KaydetAsync();
    }

    public async Task KategoriSilAsync(int id)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici);

        await using var uow = YeniUow();
        var kategori = await uow.ParcaKategorileri.GetirAsync(id)
                       ?? throw new IsKuraliException("Kategori bulunamadı.");

        if (await uow.Parcalar.VarMiAsync(p => p.KategoriId == id))
            throw new IsKuraliException("Bu kategoride parçalar var; önce onları başka kategoriye taşıyın.");

        uow.ParcaKategorileri.Sil(kategori);
        await uow.KaydetAsync();
    }
}
