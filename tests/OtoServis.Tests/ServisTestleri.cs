using OtoServis.Business.Guvenlik;
using OtoServis.Business.Modeller;
using OtoServis.Business.Servisler.Concrete;
using OtoServis.Business.VeriTohumlama;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Tests;

/// <summary>
/// ENTEGRASYON TESTLERİ: Servisler gerçek PostgreSQL üzerinde (test veritabanında) denenir.
/// Böylece Business + DataAccess + veritabanı birlikte doğru çalışıyor mu görülür.
/// </summary>
public class ServisTestleri : IClassFixture<VeritabaniFixture>
{
    private const string Sifre = "Servis2026";

    private readonly VeritabaniFixture _db;
    private readonly KimlikServisi _kimlik;
    private readonly MusteriServisi _musteri;
    private readonly AracServisi _arac;
    private readonly PersonelServisi _personel;
    private readonly ParcaServisi _parca;
    private readonly IsEmriServisi _isEmri;
    private readonly RaporServisi _rapor;

    public ServisTestleri(VeritabaniFixture db)
    {
        _db = db;
        _db.Temizle();
        Oturum.Bitir();

        var f = db.UowFabrikasi;
        _kimlik = new KimlikServisi(f);
        _musteri = new MusteriServisi(f);
        _arac = new AracServisi(f);
        _personel = new PersonelServisi(f);
        _parca = new ParcaServisi(f);
        _isEmri = new IsEmriServisi(f);
        _rapor = new RaporServisi(f);
    }

    /// <summary>İlk kurulumu yapar ve yönetici olarak giriş yapar.</summary>
    private async Task YoneticiGirisiAsync()
    {
        await _kimlik.IlkYoneticiyiOlusturAsync(
            new Personel { Ad = "Nur Beyda", Soyad = "Genç", Telefon = "05300000000", KullaniciAdi = "admin" }, Sifre);
        await _kimlik.GirisYapAsync("admin", Sifre);
    }

    /// <summary>Bir müşteri, araç, usta ve stoklu parça hazırlar.</summary>
    private async Task<(Arac arac, Personel usta, Parca parca)> TemelVeriAsync()
    {
        await YoneticiGirisiAsync();

        var musteri = new Musteri { Ad = "Ali", Soyad = "Veli", Telefon = "05321112233" };
        await _musteri.KaydetAsync(musteri);

        var arac = new Arac { Plaka = "23 ABC 123", Marka = "Fiat", Model = "Egea", ModelYili = 2020,
                              Kilometre = 50_000, MusteriId = musteri.Id };
        await _arac.KaydetAsync(arac);

        var usta = new Personel { Ad = "Hasan", Soyad = "Usta", Telefon = "05320000001", KullaniciAdi = "hasan",
                                  Rol = PersonelRolu.Usta, SaatlikUcret = 400 };
        await _personel.EkleAsync(usta, Sifre);

        var kategori = new ParcaKategori { Ad = "Fren" };
        await _parca.KategoriKaydetAsync(kategori);

        var parca = new Parca { StokKodu = "FRN-1", Ad = "Balata", KategoriId = kategori.Id,
                                AlisFiyati = 300, SatisFiyati = 500 };
        parca.StokEkle(10);
        await _parca.KaydetAsync(parca);

        return (arac, usta, parca);
    }

    private async Task<int> StokAsync(int parcaId) =>
        (await _parca.ListeleAsync()).Single(p => p.Id == parcaId).StokMiktari;

    // ---------------- Kimlik ----------------

    [Fact]
    public async Task Ilk_kurulum_ve_giris_calisir()
    {
        Assert.True(await _kimlik.IlkKurulumGerekliMiAsync());

        await YoneticiGirisiAsync();

        Assert.False(await _kimlik.IlkKurulumGerekliMiAsync());
        Assert.True(Oturum.YoneticiMi);
        Assert.Equal("admin", Oturum.Kullanici.KullaniciAdi);
    }

    [Fact]
    public async Task Yanlis_sifre_ve_bilinmeyen_kullanici_ayni_mesaji_alir()
    {
        await YoneticiGirisiAsync();
        _kimlik.CikisYap();

        var e1 = await Assert.ThrowsAsync<IsKuraliException>(() => _kimlik.GirisYapAsync("admin", "Yanlis123"));
        var e2 = await Assert.ThrowsAsync<IsKuraliException>(() => _kimlik.GirisYapAsync("yokboyle", Sifre));

        Assert.Equal(e1.Message, e2.Message);
        Assert.False(Oturum.AcikMi);
    }

    [Fact]
    public async Task Usta_musteri_ekleyemez()
    {
        await TemelVeriAsync();
        await _kimlik.GirisYapAsync("hasan", Sifre);

        await Assert.ThrowsAsync<YetkiException>(() =>
            _musteri.KaydetAsync(new Musteri { Ad = "Yeni", Soyad = "Kişi", Telefon = "05329998877" }));
    }

    // ---------------- Kayıt kuralları ----------------

    [Fact]
    public async Task Ayni_plaka_iki_kez_kaydedilemez()
    {
        var (arac, _, _) = await TemelVeriAsync();

        var kopya = new Arac { Plaka = "23abc123", Marka = "Renault", Model = "Clio", ModelYili = 2019,
                               MusteriId = arac.MusteriId };

        await Assert.ThrowsAsync<IsKuraliException>(() => _arac.KaydetAsync(kopya));
    }

    // ---------------- İş emri akışı ----------------

    [Fact]
    public async Task Is_emri_bastan_sona_akis_ve_stok_hareketleri()
    {
        var (arac, usta, parca) = await TemelVeriAsync();

        var ie = await _isEmri.OlusturAsync(arac.Id, "Frenden ses geliyor", 50_500);
        Assert.Equal($"IE-{DateTime.Now.Year}-0001", ie.IsEmriNo);

        // Usta atanmadan onarıma geçilemez.
        await _isEmri.DurumDegistirAsync(ie.Id, IsEmriDurumu.ArizaTespit);
        await Assert.ThrowsAsync<IsKuraliException>(() => _isEmri.DurumDegistirAsync(ie.Id, IsEmriDurumu.Onarimda));

        await _isEmri.BilgileriGuncelleAsync(ie.Id,
            new IsEmriBilgileri(usta.Id, "Frenden ses geliyor", "Balatalar bitmiş", null, 0, 20));

        // Parça eklenince stok düşer.
        await _isEmri.ParcaEkleAsync(ie.Id, parca.Id, 2);
        Assert.Equal(8, await StokAsync(parca.Id));

        // Yetersiz stokta işlem reddedilir, stok değişmez.
        await Assert.ThrowsAsync<IsKuraliException>(() => _isEmri.ParcaEkleAsync(ie.Id, parca.Id, 50));
        Assert.Equal(8, await StokAsync(parca.Id));

        // İşçilik: ücret ustanın saatlik ücretinden gelir.
        await _isEmri.IscilikEkleAsync(ie.Id, "Balata değişimi", 1.5m, usta.Id);

        var detay = (await _isEmri.DetayGetirAsync(ie.Id))!;
        Assert.Equal(2, detay.Kalemler.Count);
        Assert.Equal(1000m + 600m, detay.AraToplam);

        // Parça kalemi silinince stok geri gelir.
        var parcaKalemi = detay.Kalemler.OfType<ParcaKalemi>().Single();
        await _isEmri.KalemSilAsync(ie.Id, parcaKalemi.Id);
        Assert.Equal(10, await StokAsync(parca.Id));

        // Teslime kadar ilerlet.
        await _isEmri.DurumDegistirAsync(ie.Id, IsEmriDurumu.Onarimda);
        await _isEmri.DurumDegistirAsync(ie.Id, IsEmriDurumu.Hazir);
        await _isEmri.DurumDegistirAsync(ie.Id, IsEmriDurumu.TeslimEdildi, "Müşteri teslim aldı");

        detay = (await _isEmri.DetayGetirAsync(ie.Id))!;
        Assert.Equal(IsEmriDurumu.TeslimEdildi, detay.Durum);
        Assert.Equal(5, detay.DurumGecmisi.Count);
        Assert.Equal(50_500, (await _arac.PlakaIleBulAsync("23ABC123"))!.Kilometre);

        // Teslim edilmiş iş emrine dokunulamaz.
        await Assert.ThrowsAsync<IsKuraliException>(() => _isEmri.ParcaEkleAsync(ie.Id, parca.Id, 1));
    }

    [Fact]
    public async Task Iptal_edilen_isin_parcalari_stoga_doner()
    {
        var (arac, _, parca) = await TemelVeriAsync();
        var ie = await _isEmri.OlusturAsync(arac.Id, "Kontrol", 50_100);

        await _isEmri.ParcaEkleAsync(ie.Id, parca.Id, 3);
        Assert.Equal(7, await StokAsync(parca.Id));

        await _isEmri.DurumDegistirAsync(ie.Id, IsEmriDurumu.IptalEdildi, "Müşteri vazgeçti");
        Assert.Equal(10, await StokAsync(parca.Id));
    }

    [Fact]
    public async Task Aracin_ikinci_acik_is_emri_acilamaz()
    {
        var (arac, _, _) = await TemelVeriAsync();
        await _isEmri.OlusturAsync(arac.Id, "İlk iş", 50_100);

        await Assert.ThrowsAsync<IsKuraliException>(() => _isEmri.OlusturAsync(arac.Id, "İkinci iş", 50_200));
    }

    [Fact]
    public async Task Kullanilan_parca_silinemez()
    {
        var (arac, _, parca) = await TemelVeriAsync();
        var ie = await _isEmri.OlusturAsync(arac.Id, "Kontrol", 50_100);
        await _isEmri.ParcaEkleAsync(ie.Id, parca.Id, 1);

        await Assert.ThrowsAsync<IsKuraliException>(() => _parca.SilAsync(parca.Id));
    }

    // ---------------- Demo veri ve gösterge paneli ----------------

    [Fact]
    public async Task Demo_veri_yuklenir_ve_pano_ozeti_hesaplanir()
    {
        await YoneticiGirisiAsync();

        Assert.True(await new DemoVeriOlusturucu(_db.UowFabrikasi).YukleAsync(Sifre));
        Assert.False(await new DemoVeriOlusturucu(_db.UowFabrikasi).YukleAsync(Sifre)); // İkinci kez eklenmez.

        var ozet = await _rapor.PanoOzetiGetirAsync();

        Assert.Equal(8, ozet.MusteriSayisi);
        Assert.Equal(10, ozet.AracSayisi);
        Assert.Equal(5, ozet.AcikIsEmriSayisi);
        Assert.Equal(1, ozet.TeslimeHazirSayisi);
        Assert.Equal(3, ozet.KritikStokSayisi);
        Assert.Equal(6, ozet.AylikCirolar.Count);
        Assert.True(ozet.AylikCirolar.Sum(a => a.Toplam) > 0);
        Assert.Equal(3, ozet.UstaPerformanslari.Count);
        Assert.Equal(16, ozet.DurumDagilimi.Sum(d => d.Sayi));

        // Demo personeli giriş yapabilir.
        await _kimlik.GirisYapAsync("zeynep", Sifre);
        Assert.Equal(PersonelRolu.ServisDanismani, Oturum.Kullanici.Rol);
    }

    // ===================== Yapay zekâ =====================

    /// <summary>
    /// Gerçek Claude API'sine gitmeyen sahte servis: ModeliCagirAsync metodunu ezer (override)
    /// ve hazır bir JSON döndürür. Böylece internet ve API anahtarı olmadan akış test edilir.
    /// </summary>
    private sealed class SahteYapayZekaServisi(Func<OtoServis.DataAccess.IUnitOfWork> f, string cevap) : YapayZekaServisi(f)
    {
        public string? GonderilenIstem { get; private set; }
        public override bool HazirMi => true;

        protected override Task<string> ModeliCagirAsync(string sistem, string kullanici, CancellationToken iptal)
        {
            GonderilenIstem = kullanici;
            return Task.FromResult(cevap);
        }
    }

    private const string OrnekCevap = """
        {"ozet":"Ön fren balatalarında aşınma olası","aciliyet":"Yüksek",
         "guvenlikUyarisi":"Fren performansı düşmüş olabilir; araç kontrol edilmeden kullanılmamalı.",
         "olasiNedenler":[{"neden":"Balata aşınması","olasilik":"Yüksek","aciklama":"Sesli frenleme tipik belirtidir."}],
         "onerilenKontroller":["Balata kalınlığını ölç","Disk yüzeyini kontrol et"],
         "muhtemelParcalar":["Ön fren balatası"],"tahminiIscilikSaati":1.5}
        """;

    [Fact]
    public async Task Yapay_zeka_onerisi_istemi_hazirlar_ve_is_emrine_kaydeder()
    {
        var (arac, _, _) = await TemelVeriAsync();
        var ie = await _isEmri.OlusturAsync(arac.Id, "Frenden ses geliyor", 50_500);

        var ai = new SahteYapayZekaServisi(_db.UowFabrikasi, OrnekCevap);
        var teshis = await ai.TeshisOnerAsync(ie.Id);

        // İstem; aracı, şikayeti ve kilometreyi içermeli.
        Assert.Contains("Fiat Egea", ai.GonderilenIstem);
        Assert.Contains("Frenden ses geliyor", ai.GonderilenIstem);
        Assert.Contains("50.500", ai.GonderilenIstem);

        // Cevap nesneye çevrildi.
        Assert.Equal("Yüksek", teshis.Aciliyet);
        Assert.Single(teshis.OlasiNedenler);
        Assert.Equal(2, teshis.OnerilenKontroller.Count);

        // Öneri iş emrine kaydedildi.
        var kayit = await _isEmri.DetayGetirAsync(ie.Id);
        Assert.Contains("Balata aşınması", kayit!.YapayZekaOnerisi);
        Assert.Contains("GÜVENLİK", kayit.YapayZekaOnerisi);
    }

    [Fact]
    public async Task Yapay_zeka_bozuk_cevapta_anlasilir_hata_verir()
    {
        var (arac, _, _) = await TemelVeriAsync();
        var ie = await _isEmri.OlusturAsync(arac.Id, "Motor tekliyor", 50_500);

        var ai = new SahteYapayZekaServisi(_db.UowFabrikasi, "bu JSON değil");
        var hata = await Assert.ThrowsAsync<IsKuraliException>(() => ai.TeshisOnerAsync(ie.Id));
        Assert.Contains("beklenmeyen", hata.Message);

        // Hatalı cevap iş emrine kaydedilmemeli.
        var kayit = await _isEmri.DetayGetirAsync(ie.Id);
        Assert.Null(kayit!.YapayZekaOnerisi);
    }
}

