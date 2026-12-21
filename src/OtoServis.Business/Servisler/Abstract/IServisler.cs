using OtoServis.Business.Modeller;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;

namespace OtoServis.Business.Servisler.Abstract;

// SERVİS ARAYÜZLERİ: Arayüz (UI) katmanı yalnızca bu sözleşmeleri bilir.
// Arka plandaki uygulamanın nasıl çalıştığı (EF, PostgreSQL...) arayüzü ilgilendirmez.
// Bu, SOLID'in "D" harfi: Dependency Inversion — somut sınıfa değil, soyutlamaya bağımlı ol.

public interface IKimlikServisi
{
    /// <summary>Sistemde hiç personel yoksa true: ilk açılışta yönetici hesabı oluşturulmalı.</summary>
    Task<bool> IlkKurulumGerekliMiAsync();

    Task<Personel> IlkYoneticiyiOlusturAsync(Personel yonetici, string sifre);

    /// <summary>Başarılıysa oturumu başlatır ve kullanıcıyı döner; değilse IsKuraliException fırlatır.</summary>
    Task<Personel> GirisYapAsync(string kullaniciAdi, string sifre);

    void CikisYap();

    Task SifreDegistirAsync(string eskiSifre, string yeniSifre);
}

public interface IMusteriServisi
{
    Task<List<Musteri>> ListeleAsync();
    Task<Musteri?> GetirAsync(int id);
    Task KaydetAsync(Musteri musteri);
    Task SilAsync(int id);
}

public interface IAracServisi
{
    Task<List<Arac>> ListeleAsync();
    Task<List<Arac>> MusteriAraclariAsync(int musteriId);
    Task<Arac?> PlakaIleBulAsync(string plaka);
    Task KaydetAsync(Arac arac);
    Task SilAsync(int id);
}

public interface IPersonelServisi
{
    Task<List<Personel>> ListeleAsync(bool sadeceAktifler = false);
    Task<List<Personel>> UstalarAsync();
    Task<List<Personel>> DanismanlarAsync();
    Task EkleAsync(Personel personel, string sifre);
    Task GuncelleAsync(Personel personel);
    Task SifreSifirlaAsync(int personelId, string yeniSifre);
    Task AktiflikDegistirAsync(int personelId, bool aktif);
}

public interface IParcaServisi
{
    Task<List<Parca>> ListeleAsync();
    Task<List<Parca>> KritikStoklarAsync();
    Task KaydetAsync(Parca parca);
    Task SilAsync(int id);
    Task StokGirisiAsync(int parcaId, int miktar);

    Task<List<ParcaKategori>> KategorilerAsync();
    Task KategoriKaydetAsync(ParcaKategori kategori);
    Task KategoriSilAsync(int id);
}

public interface IIsEmriServisi
{
    Task<List<IsEmri>> ListeleAsync(IsEmriDurumu? durum = null, DateTime? baslangic = null, DateTime? bitis = null);
    Task<IsEmri?> DetayGetirAsync(int id);
    Task<List<IsEmri>> AracGecmisiAsync(int aracId);

    Task<IsEmri> OlusturAsync(int aracId, string sikayet, int girisKilometresi, int? ustaId = null, DateTime? tahminiTeslim = null);
    Task BilgileriGuncelleAsync(int isEmriId, IsEmriBilgileri bilgiler);
    Task DurumDegistirAsync(int isEmriId, IsEmriDurumu yeniDurum, string? not = null);

    Task ParcaEkleAsync(int isEmriId, int parcaId, int miktar);
    Task IscilikEkleAsync(int isEmriId, string aciklama, decimal saat, int? ustaId, decimal? saatlikUcret = null);
    Task KalemSilAsync(int isEmriId, int kalemId);

    Task YapayZekaOnerisiKaydetAsync(int isEmriId, string oneri);
}

public interface IRaporServisi
{
    Task<PanoOzeti> PanoOzetiGetirAsync();
}

/// <summary>Yapay zekâ ile arıza teşhis önerisi (Claude API).</summary>
public interface IYapayZekaServisi
{
    /// <summary>API anahtarı tanımlı mı? (Değilse arayüz düğmeyi açıklamayla devre dışı bırakır.)</summary>
    bool HazirMi { get; }

    /// <summary>Kullanılan model adı (öneri metninde ve raporda gösterilir).</summary>
    string Model { get; }

    /// <summary>İş emri için teşhis önerisi alır ve iş emrine kaydeder.</summary>
    Task<ArizaTeshisi> TeshisOnerAsync(int isEmriId, CancellationToken iptal = default);
}
