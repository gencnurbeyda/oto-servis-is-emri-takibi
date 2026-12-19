using OtoServis.Business.Guvenlik;
using OtoServis.Business.Yardimcilar;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Tests;

/// <summary>
/// BİRİM TESTLERİ: Veritabanı gerektirmez; sınıfların kendi kurallarını tek tek dener.
/// Her test "Hazırla - Çalıştır - Doğrula" (Arrange - Act - Assert) düzenindedir.
/// </summary>
public class BirimTestleri
{
    // ---------------- Şifreleme ----------------

    [Fact]
    public void Sifre_hashlenir_ve_dogrulanir()
    {
        var hash = SifreHasher.Hashle("Servis2026");

        Assert.DoesNotContain("Servis2026", hash);           // Şifrenin kendisi saklanmaz.
        Assert.True(SifreHasher.Dogrula("Servis2026", hash));
        Assert.False(SifreHasher.Dogrula("servis2026", hash)); // Büyük/küçük harf duyarlı.
    }

    [Fact]
    public void Ayni_sifrenin_hashleri_tuz_sayesinde_farklidir()
    {
        Assert.NotEqual(SifreHasher.Hashle("Servis2026"), SifreHasher.Hashle("Servis2026"));
    }

    [Theory]                                  // Aynı test, farklı girdilerle birden çok kez çalışır.
    [InlineData("abc1")]                      // Çok kısa
    [InlineData("abcdefgh")]                  // Rakam yok
    [InlineData("12345678")]                  // Harf yok
    public void Zayif_sifre_reddedilir(string sifre)
    {
        Assert.Throws<IsKuraliException>(() => SifreHasher.Hashle(sifre));
    }

    [Fact]
    public void Bozuk_hash_dogrulanmaz_ve_hata_firlatmaz()
    {
        Assert.False(SifreHasher.Dogrula("Servis2026", "bozuk-veri"));
        Assert.False(SifreHasher.Dogrula("Servis2026", "PBKDF2$100000$!!!$???"));
    }

    // ---------------- Varlık doğrulamaları ----------------

    [Fact]
    public void Plaka_ve_telefon_normallestirilir()
    {
        var arac = new Arac { Plaka = "23 abc 123" };
        var musteri = new Musteri { Telefon = "(532) 111 22 33" };

        Assert.Equal("23ABC123", arac.Plaka);
        Assert.Equal("05321112233", musteri.Telefon);
    }

    [Theory]
    [InlineData("")]
    [InlineData("ABC123")]     // Rakamla başlamıyor
    [InlineData("23A")]        // Çok kısa
    public void Gecersiz_plaka_reddedilir(string plaka)
    {
        Assert.Throws<IsKuraliException>(() => new Arac { Plaka = plaka });
    }

    [Fact]
    public void Kilometre_geri_alinamaz()
    {
        var arac = new Arac { Kilometre = 50_000 };
        Assert.Throws<IsKuraliException>(() => arac.KilometreGuncelle(49_000));
    }

    [Fact]
    public void Yetersiz_stok_dusulemez()
    {
        var parca = new Parca { Ad = "Balata" };
        parca.StokEkle(3);

        Assert.Throws<IsKuraliException>(() => parca.StokDus(5));
        Assert.Equal(3, parca.StokMiktari);
    }

    // ---------------- İş emri: durum makinesi ve hesaplar ----------------

    private static IsEmri YeniIsEmri() => IsEmri.Olustur("IE-TEST-0001", 1, 1, "Test şikayeti", 1000);

    [Fact]
    public void Yeni_is_emri_kabul_durumunda_ve_gecmisli_baslar()
    {
        var ie = YeniIsEmri();

        Assert.Equal(IsEmriDurumu.Kabul, ie.Durum);
        Assert.Single(ie.DurumGecmisi);
        Assert.Equal(new[] { IsEmriDurumu.ArizaTespit, IsEmriDurumu.IptalEdildi }, ie.GecilebilecekDurumlar());
    }

    [Fact]
    public void Kural_disi_durum_gecisi_reddedilir()
    {
        var ie = YeniIsEmri();
        Assert.Throws<IsKuraliException>(() => ie.DurumDegistir(IsEmriDurumu.TeslimEdildi, 1));
        Assert.Throws<IsKuraliException>(() => ie.DurumDegistir(IsEmriDurumu.Hazir, 1));
    }

    [Fact]
    public void Kalemsiz_is_emri_teslim_edilemez()
    {
        var ie = YeniIsEmri();
        ie.DurumDegistir(IsEmriDurumu.ArizaTespit, 1);
        ie.DurumDegistir(IsEmriDurumu.Onarimda, 1);
        ie.DurumDegistir(IsEmriDurumu.Hazir, 1);

        Assert.Throws<IsKuraliException>(() => ie.DurumDegistir(IsEmriDurumu.TeslimEdildi, 1));
    }

    [Fact]
    public void Tutarlar_dogru_hesaplanir()
    {
        var ie = YeniIsEmri();
        ie.IskontoOrani = 10;  // KDV varsayılan %20
        ie.KalemEkle(new ParcaKalemi { Aciklama = "Balata", Miktar = 2, BirimFiyat = 500 });     // 1000
        ie.KalemEkle(new IscilikKalemi { Aciklama = "Montaj", Saat = 2, SaatlikUcret = 400 });  //  800

        Assert.Equal(1000m, ie.ParcaToplami);
        Assert.Equal(800m, ie.IscilikToplami);
        Assert.Equal(1800m, ie.AraToplam);
        Assert.Equal(180m, ie.IskontoTutari);
        Assert.Equal(324m, ie.KdvTutari);      // (1800 - 180) × %20
        Assert.Equal(1944m, ie.GenelToplam);
        Assert.Equal(ie.GenelToplam, ie.ToplamTutar());
    }

    [Fact]
    public void Teslim_edilen_is_emrine_kalem_eklenemez()
    {
        var ie = YeniIsEmri();
        ie.KalemEkle(new IscilikKalemi { Aciklama = "Kontrol", Saat = 1, SaatlikUcret = 400 });
        foreach (var d in new[] { IsEmriDurumu.ArizaTespit, IsEmriDurumu.Onarimda, IsEmriDurumu.Hazir, IsEmriDurumu.TeslimEdildi })
            ie.DurumDegistir(d, 1);

        Assert.False(ie.DuzenlenebilirMi);
        Assert.NotNull(ie.TeslimTarihi);
        Assert.Throws<IsKuraliException>(() =>
            ie.KalemEkle(new IscilikKalemi { Aciklama = "Ek iş", Saat = 1, SaatlikUcret = 400 }));
    }

    // ---------------- Yardımcılar ----------------

    [Fact]
    public void Enum_turkce_adiyla_gosterilir()
    {
        Assert.Equal("Parça Bekleniyor", IsEmriDurumu.ParcaBekleniyor.GorunenAd());
        Assert.Equal(7, EnumYardimcisi.Secenekler<IsEmriDurumu>().Count);
    }

    [Fact]
    public void Oturum_yokken_yetki_kontrolu_hata_verir()
    {
        Oturum.Bitir();
        Assert.Throws<YetkiException>(() => Oturum.YetkiKontrol(PersonelRolu.Yonetici));
    }
}
