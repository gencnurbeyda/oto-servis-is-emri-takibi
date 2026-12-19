using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;

namespace OtoServis.DataAccess.Repositories.Abstract;

// Bazı tabloların genel CRUD dışında ÖZEL sorgulara ihtiyacı var.
// Bu arayüzler IRepository<T>'den KALITIM alır ve yeni metotlar ekler (arayüz kalıtımı).

public interface IMusteriRepository : IRepository<Musteri>
{
    Task<List<Musteri>> AraclariylaListeleAsync();
}

public interface IAracRepository : IRepository<Arac>
{
    Task<Arac?> PlakaIleGetirAsync(string plaka);
    Task<List<Arac>> MusteriyleListeleAsync();
}

public interface IPersonelRepository : IRepository<Personel>
{
    Task<Personel?> KullaniciAdiIleGetirAsync(string kullaniciAdi);
    Task<List<Personel>> RoleGoreListeleAsync(PersonelRolu rol);
}

public interface IParcaRepository : IRepository<Parca>
{
    Task<List<Parca>> KategorisiyleListeleAsync();
    Task<List<Parca>> KritikStoktakileriGetirAsync();

    /// <summary>Parça herhangi bir iş emrinde kullanılmış mı? (Kullanılmışsa silinemez.)</summary>
    Task<bool> IsEmrindeKullanildiMiAsync(int parcaId);
}

public interface IIsEmriRepository : IRepository<IsEmri>
{
    /// <summary>Araç, müşteri, personel, kalemler ve geçmiş dahil tüm bilgileriyle getirir.</summary>
    Task<IsEmri?> DetayliGetirAsync(int id);

    Task<List<IsEmri>> DetayliListeleAsync(IsEmriDurumu? durum = null, DateTime? baslangic = null, DateTime? bitis = null);

    Task<List<IsEmri>> AracGecmisiAsync(int aracId);

    /// <summary>Yılın bir sonraki iş emri numarası: IE-2026-0001, IE-2026-0002...</summary>
    Task<string> SonrakiIsEmriNoAsync();
}
