using OtoServis.Business.Guvenlik;
using OtoServis.Business.Servisler.Concrete;
using OtoServis.DataAccess;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;

namespace OtoServis.Business.VeriTohumlama;

/// <summary>
/// Boş veritabanını, sunum ve test için anlamlı örnek verilerle doldurur ("seed data").
/// Son ~6 aya yayılmış, farklı durumlarda iş emirleri oluşturur; böylece gösterge panelindeki
/// grafikler ilk açılışta dolu görünür.
///
/// Tüm kişi, telefon ve plakalar UYDURMADIR.
/// </summary>
public class DemoVeriOlusturucu(Func<IUnitOfWork>? uowFabrikasi = null) : ServisTabani(uowFabrikasi)
{
    /// <summary>
    /// Veritabanında müşteri yoksa demo verilerini ekler. Eklediyse true döner.
    /// personelSifresi: Demo personel hesaplarının (zeynep, hasan, emre, murat) ortak şifresi.
    /// </summary>
    public async Task<bool> YukleAsync(string personelSifresi)
    {
        await using var uow = YeniUow();
        if (await uow.Musteriler.SayAsync() > 0)
            return false;

        var hash = SifreHasher.Hashle(personelSifresi);

        // ---------------- Personel ----------------
        var danisman = await PersonelGetirVeyaEkle(uow, "zeynep", () => new Personel
        { Ad = "Zeynep", Soyad = "Arslan", Telefon = "05301112201", Rol = PersonelRolu.ServisDanismani, SifreHash = hash });
        var hasan = await PersonelGetirVeyaEkle(uow, "hasan", () => new Personel
        { Ad = "Hasan", Soyad = "Demir", Telefon = "05301112202", Rol = PersonelRolu.Usta, UzmanlikAlani = "Motor ve Mekanik", SaatlikUcret = 450, SifreHash = hash });
        var emre = await PersonelGetirVeyaEkle(uow, "emre", () => new Personel
        { Ad = "Emre", Soyad = "Çelik", Telefon = "05301112203", Rol = PersonelRolu.Usta, UzmanlikAlani = "Elektrik ve Elektronik", SaatlikUcret = 400, SifreHash = hash });
        var murat = await PersonelGetirVeyaEkle(uow, "murat", () => new Personel
        { Ad = "Murat", Soyad = "Aydın", Telefon = "05301112204", Rol = PersonelRolu.Usta, UzmanlikAlani = "Süspansiyon ve Kaporta", SaatlikUcret = 380, SifreHash = hash });
        var ustalar = new Dictionary<string, Personel> { ["hasan"] = hasan, ["emre"] = emre, ["murat"] = murat };

        // ---------------- Kategoriler ve parçalar ----------------
        var kategoriler = new[] { "Fren", "Motor", "Filtre", "Elektrik", "Süspansiyon", "Yağ ve Sıvılar" }
            .ToDictionary(ad => ad, ad => new ParcaKategori { Ad = ad });

        var parcalar = new List<Parca>();
        void P(string kod, string ad, string marka, string kat, decimal alis, decimal satis, int stok, int kritik)
        {
            var p = new Parca { StokKodu = kod, Ad = ad, Marka = marka, Kategori = kategoriler[kat],
                                AlisFiyati = alis, SatisFiyati = satis, KritikStokSeviyesi = kritik };
            p.StokEkle(stok);
            parcalar.Add(p);
        }
        P("FRN-001", "Ön Fren Balatası", "Bosch", "Fren", 650, 950, 20, 5);
        P("FRN-002", "Fren Diski (Çift)", "Brembo", "Fren", 1800, 2600, 8, 3);
        P("FRN-003", "Fren Hidroliği DOT4", "Castrol", "Yağ ve Sıvılar", 180, 290, 15, 5);
        P("MTR-001", "Triger Seti", "Gates", "Motor", 2400, 3400, 4, 2);
        P("MTR-002", "Buji Takımı (4'lü)", "NGK", "Motor", 520, 780, 12, 4);
        P("MTR-003", "Devirdaim Pompası", "SKF", "Motor", 1300, 1900, 2, 3);
        P("FLT-001", "Yağ Filtresi", "Mann", "Filtre", 140, 240, 30, 10);
        P("FLT-002", "Hava Filtresi", "Mann", "Filtre", 210, 340, 25, 8);
        P("FLT-003", "Polen Filtresi", "Bosch", "Filtre", 190, 320, 4, 5);
        P("FLT-004", "Yakıt Filtresi", "Mahle", "Filtre", 280, 450, 10, 4);
        P("ELK-001", "Akü 60 Ah", "Varta", "Elektrik", 2900, 3900, 6, 2);
        P("ELK-002", "Alternatör Kömürü", "Valeo", "Elektrik", 350, 560, 3, 3);
        P("SSP-001", "Ön Amortisör", "Sachs", "Süspansiyon", 1700, 2450, 8, 2);
        P("SSP-002", "Rotil", "Lemförder", "Süspansiyon", 420, 650, 10, 4);
        P("YAG-001", "Motor Yağı 5W-30 (4 L)", "Castrol", "Yağ ve Sıvılar", 950, 1350, 40, 10);
        var parcaKod = parcalar.ToDictionary(p => p.StokKodu);

        // ---------------- Müşteriler ve araçlar ----------------
        var musteriler = new List<Musteri>
        {
            new() { Ad = "Ahmet", Soyad = "Yılmaz", Telefon = "05324121827", Eposta = "ahmet.yilmaz@ornek.com", Adres = "Elazığ Merkez" },
            new() { Ad = "Elif", Soyad = "Kaya", Telefon = "05412339014", Eposta = "elif.kaya@ornek.com" },
            new() { Ad = "Mustafa", Soyad = "Şahin", Telefon = "05056712248" },
            new() { Ad = "Fatma", Soyad = "Öztürk", Telefon = "05339084561", Eposta = "fatma.ozturk@ornek.com" },
            new() { Ad = "Can", Soyad = "Doğan", Telefon = "05441207739" },
            new() { Ad = "Selin", Soyad = "Koç", Telefon = "05523468105", Eposta = "selin.koc@ornek.com" },
            new() { Ad = "Kemal", Soyad = "Aksoy", Telefon = "05304551288", Tip = MusteriTipi.Kurumsal,
                    FirmaAdi = "Aksoy Lojistik A.Ş.", VergiNo = "1234567890", Adres = "Elazığ OSB" },
            new() { Ad = "Derya", Soyad = "Polat", Telefon = "05367893421", Tip = MusteriTipi.Kurumsal,
                    FirmaAdi = "Polat Gıda Ltd. Şti.", VergiNo = "9876543210" }
        };

        Arac A(string plaka, string marka, string model, int yil, YakitTipi yakit, string renk, int km, int musteri) =>
            new() { Plaka = plaka, Marka = marka, Model = model, ModelYili = yil, YakitTipi = yakit,
                    Renk = renk, Kilometre = km, Musteri = musteriler[musteri] };

        var araclar = new List<Arac>
        {
            A("23 ABC 123", "Fiat", "Egea", 2020, YakitTipi.Dizel, "Beyaz", 84500, 0),
            A("23 DE 4512", "Renault", "Clio", 2018, YakitTipi.Benzin, "Kırmızı", 112300, 1),
            A("34 KLM 78", "Volkswagen", "Passat", 2021, YakitTipi.Dizel, "Siyah", 65400, 2),
            A("23 F 9087", "Toyota", "Corolla", 2022, YakitTipi.Hibrit, "Gri", 38200, 3),
            A("44 HN 321", "Ford", "Focus", 2016, YakitTipi.Lpg, "Mavi", 168900, 4),
            A("23 AS 650", "Hyundai", "i20", 2023, YakitTipi.Benzin, "Beyaz", 21400, 5),
            A("23 LJ 1001", "Ford", "Transit", 2019, YakitTipi.Dizel, "Beyaz", 245000, 6),
            A("23 LJ 1002", "Ford", "Transit", 2020, YakitTipi.Dizel, "Beyaz", 198700, 6),
            A("23 PG 220", "Fiat", "Doblo", 2021, YakitTipi.Dizel, "Gri", 132000, 7),
            A("06 TES 55", "Tesla", "Model Y", 2024, YakitTipi.Elektrik, "Siyah", 18900, 1)
        };

        foreach (var k in kategoriler.Values) await uow.ParcaKategorileri.EkleAsync(k);
        foreach (var p in parcalar) await uow.Parcalar.EkleAsync(p);
        foreach (var m in musteriler) await uow.Musteriler.EkleAsync(m);
        foreach (var a in araclar) await uow.Araclar.EkleAsync(a);
        await uow.KaydetAsync(); // Id'ler oluşsun diye ana veriler önce kaydedilir.

        // ---------------- İş emirleri ----------------
        // Teslim edilen işler son 6 aya yayılır; böylece gösterge panelindeki aylık ciro grafiğinin
        // her ayında veri olur ve "bu ay" kartları boş kalmaz.
        var senaryolar = new List<Senaryo>
        {
            new(0, 160, "Fren pedalına basınca sürtme sesi geliyor.", IsEmriDurumu.TeslimEdildi, "hasan",
                "Ön balatalar bitmiş, diskler aşınmış.", [("FRN-001", 1), ("FRN-002", 1)], [("Ön fren balata ve disk değişimi", 2.5m)]),
            new(1, 140, "Periyodik bakım zamanı geldi.", IsEmriDurumu.TeslimEdildi, "hasan",
                "Periyodik bakım yapıldı.", [("YAG-001", 1), ("FLT-001", 1), ("FLT-002", 1), ("FLT-003", 1)], [("Periyodik bakım işçiliği", 1.5m)]),
            new(6, 120, "Araç sabah zor çalışıyor, akü ışığı yanıyor.", IsEmriDurumu.TeslimEdildi, "emre",
                "Akü ömrünü tamamlamış.", [("ELK-001", 1)], [("Akü testi ve değişimi", 0.5m)]),
            new(4, 100, "Motordan tıkırtı sesi geliyor, rölantide titreme var.", IsEmriDurumu.TeslimEdildi, "hasan",
                "Bujiler aşınmış, triger kayışının değişim zamanı geçmiş.", [("MTR-001", 1), ("MTR-002", 1)], [("Triger seti değişimi", 4m), ("Buji değişimi", 0.5m)]),
            new(2, 82, "Kasisten geçerken ön taraftan vuruntu sesi geliyor.", IsEmriDurumu.TeslimEdildi, "murat",
                "Sol ön amortisör patlamış, rotil boşluk yapıyor.", [("SSP-001", 2), ("SSP-002", 1)], [("Ön amortisör değişimi (çift)", 3m), ("Rotil değişimi", 1m)]),
            new(7, 64, "Klima soğutmuyor, havalandırmadan koku geliyor.", IsEmriDurumu.TeslimEdildi, "emre",
                "Polen filtresi tıkanmış.", [("FLT-003", 1)], [("Polen filtresi değişimi ve klima bakımı", 1m)]),
            new(3, 46, "Periyodik bakım.", IsEmriDurumu.TeslimEdildi, "hasan",
                "Periyodik bakım yapıldı.", [("YAG-001", 1), ("FLT-001", 1), ("FLT-002", 1)], [("Periyodik bakım işçiliği", 1.5m)]),
            new(8, 30, "Motor arıza lambası yanıyor, çekiş düştü.", IsEmriDurumu.TeslimEdildi, "hasan",
                "Yakıt filtresi tıkanmış, enjektörler kirli.", [("FLT-004", 1)], [("Yakıt filtresi değişimi", 1m), ("Enjektör temizliği", 2m)]),
            new(5, 14, "Direksiyon sağa çekiyor.", IsEmriDurumu.TeslimEdildi, "murat",
                "Rot ayarı bozuk, sağ rotil yıpranmış.", [("SSP-002", 1)], [("Rotil değişimi", 1m), ("Rot balans ayarı", 1m)]),
            new(6, 5, "Fren yaparken direksiyon titriyor.", IsEmriDurumu.TeslimEdildi, "hasan",
                "Ön diskler eğrilmiş.", [("FRN-002", 1), ("FRN-001", 1), ("FRN-003", 1)], [("Disk-balata değişimi ve hidrolik yenileme", 3m)]),
            new(9, 20, "Şarj sırasında uyarı mesajı veriyor.", IsEmriDurumu.IptalEdildi, "emre",
                null, [], [], "Müşteri aracı yetkili servise götürmek istedi."),
            new(0, 12, "Motor hararet yapıyor, su eksiltiyor.", IsEmriDurumu.Hazir, "hasan",
                "Devirdaim pompası sızdırıyor.", [("MTR-003", 1)], [("Devirdaim pompası değişimi", 2.5m)]),
            new(1, 6, "Akü ışığı yanıyor, araç şarj etmiyor.", IsEmriDurumu.ParcaBekleniyor, "emre",
                "Alternatör kömürleri bitmiş; parça siparişte.", [], [("Arıza tespiti", 0.5m)]),
            new(7, 3, "Arka taraftan uğultu sesi geliyor.", IsEmriDurumu.Onarimda, "murat",
                "Sağ arka teker rulmanı arızalı.", [], [("Rulman değişimi", 2m)]),
            new(3, 1, "Silecekler iz bırakıyor, ön camda taş izi var.", IsEmriDurumu.ArizaTespit, "murat",
                null, [], []),
            new(2, 0, "Klima çalışmıyor.", IsEmriDurumu.Kabul, null, null, [], [])
        };

        var rastgele = new Random(2026);          // Sabit tohum: her çalıştırmada aynı veriler.
        var simdi = DateTime.Now;
        var onEk = $"IE-{simdi.Year}-";
        var sira = 0;

        foreach (var s in senaryolar.OrderByDescending(s => s.GunOnce))
        {
            var arac = araclar[s.AracIndex];
            arac.KilometreGuncelle(arac.Kilometre + rastgele.Next(800, 6000));

            var acilis = simdi.Date.AddDays(-s.GunOnce).AddHours(9).AddMinutes(rastgele.Next(0, 360));
            if (acilis > simdi.AddMinutes(-30)) acilis = simdi.AddMinutes(-30);

            var isEmri = IsEmri.Olustur($"{onEk}{++sira:D4}", arac.Id, danisman.Id, s.Sikayet, arac.Kilometre, acilis);
            var usta = s.Usta is null ? null : ustalar[s.Usta];
            isEmri.UstaId = usta?.Id;
            isEmri.ArizaTespiti = s.ArizaTespiti;
            isEmri.TahminiTeslimTarihi = acilis.Date.AddDays(2);
            if (arac.Musteri.Tip == MusteriTipi.Kurumsal)
                isEmri.IskontoOrani = 10; // Kurumsal müşterilere %10 iskonto.

            foreach (var (kod, miktar) in s.Parcalar)
            {
                var parca = parcaKod[kod];
                parca.StokDus(miktar);
                isEmri.KalemEkle(new ParcaKalemi { Parca = parca, Miktar = miktar, BirimFiyat = parca.SatisFiyati,
                                                    Aciklama = $"{parca.StokKodu} - {parca.Ad}" });
            }
            foreach (var (aciklama, saat) in s.Iscilikler)
                isEmri.KalemEkle(new IscilikKalemi { Aciklama = aciklama, Saat = saat, UstaId = usta?.Id,
                                                      SaatlikUcret = usta?.SaatlikUcret ?? 400 });

            // Hedef duruma kadar izin verilen yol boyunca ilerlet.
            var adimSaatleri = new[] { 1, 4, 26, 30 };
            var yol = Yol(s.SonDurum);
            for (int i = 0; i < yol.Length; i++)
            {
                var tarih = acilis.AddHours(adimSaatleri[i]);
                if (tarih > simdi) tarih = simdi;

                var musteriIslemi = yol[i] is IsEmriDurumu.TeslimEdildi or IsEmriDurumu.IptalEdildi;
                var yapan = musteriIslemi || usta is null ? danisman : usta;
                var not = yol[i] switch
                {
                    IsEmriDurumu.TeslimEdildi => "Araç müşteriye teslim edildi.",
                    IsEmriDurumu.IptalEdildi => s.IptalNotu,
                    _ => null
                };
                isEmri.DurumDegistir(yol[i], yapan.Id, not, tarih);
            }

            await uow.IsEmirleri.EkleAsync(isEmri);
        }

        await uow.KaydetAsync();
        return true;
    }

    /// <summary>Kabul durumundan hedef duruma giden geçerli adımlar.</summary>
    private static IsEmriDurumu[] Yol(IsEmriDurumu hedef) => hedef switch
    {
        IsEmriDurumu.Kabul => [],
        IsEmriDurumu.ArizaTespit => [IsEmriDurumu.ArizaTespit],
        IsEmriDurumu.ParcaBekleniyor => [IsEmriDurumu.ArizaTespit, IsEmriDurumu.ParcaBekleniyor],
        IsEmriDurumu.Onarimda => [IsEmriDurumu.ArizaTespit, IsEmriDurumu.Onarimda],
        IsEmriDurumu.Hazir => [IsEmriDurumu.ArizaTespit, IsEmriDurumu.Onarimda, IsEmriDurumu.Hazir],
        IsEmriDurumu.TeslimEdildi => [IsEmriDurumu.ArizaTespit, IsEmriDurumu.Onarimda, IsEmriDurumu.Hazir, IsEmriDurumu.TeslimEdildi],
        IsEmriDurumu.IptalEdildi => [IsEmriDurumu.ArizaTespit, IsEmriDurumu.IptalEdildi],
        _ => []
    };

    private static async Task<Personel> PersonelGetirVeyaEkle(IUnitOfWork uow, string kullaniciAdi, Func<Personel> olustur)
    {
        var mevcut = await uow.Personeller.KullaniciAdiIleGetirAsync(kullaniciAdi);
        if (mevcut is not null) return mevcut;

        var yeni = olustur();
        yeni.KullaniciAdi = kullaniciAdi;
        await uow.Personeller.EkleAsync(yeni);
        return yeni;
    }

    /// <summary>Bir demo iş emrinin tarifi.</summary>
    private record Senaryo(
        int AracIndex, int GunOnce, string Sikayet, IsEmriDurumu SonDurum, string? Usta, string? ArizaTespiti,
        (string Kod, int Miktar)[] Parcalar, (string Aciklama, decimal Saat)[] Iscilikler, string? IptalNotu = null);
}
