using Microsoft.EntityFrameworkCore;
using OtoServis.DataAccess.Context;
using OtoServis.DataAccess.Repositories.Abstract;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;

namespace OtoServis.DataAccess.Repositories.Concrete;

// Her özel repository: EfRepository<T>'den genel CRUD'u KALITIMLA alır,
// kendi arayüzündeki özel sorguları da EKLER.
// Include(): İlişkili tabloları da aynı sorguda getirir (SQL'deki JOIN).

public class MusteriRepository(OtoServisDbContext context) : EfRepository<Musteri>(context), IMusteriRepository
{
    public Task<List<Musteri>> AraclariylaListeleAsync() =>
        Tablo.Include(m => m.Araclar).OrderBy(m => m.Ad).ThenBy(m => m.Soyad).ToListAsync();
}

public class AracRepository(OtoServisDbContext context) : EfRepository<Arac>(context), IAracRepository
{
    public Task<Arac?> PlakaIleGetirAsync(string plaka)
    {
        var temiz = plaka.Replace(" ", string.Empty).ToUpperInvariant();
        return Tablo.Include(a => a.Musteri).FirstOrDefaultAsync(a => a.Plaka == temiz);
    }

    public Task<List<Arac>> MusteriyleListeleAsync() =>
        Tablo.Include(a => a.Musteri).OrderBy(a => a.Plaka).ToListAsync();
}

public class PersonelRepository(OtoServisDbContext context) : EfRepository<Personel>(context), IPersonelRepository
{
    public Task<Personel?> KullaniciAdiIleGetirAsync(string kullaniciAdi) =>
        Tablo.FirstOrDefaultAsync(p => p.KullaniciAdi == kullaniciAdi.Trim().ToLowerInvariant());

    public Task<List<Personel>> RoleGoreListeleAsync(PersonelRolu rol) =>
        Tablo.Where(p => p.Rol == rol && p.AktifMi).OrderBy(p => p.Ad).ToListAsync();
}

public class ParcaRepository(OtoServisDbContext context) : EfRepository<Parca>(context), IParcaRepository
{
    public Task<List<Parca>> KategorisiyleListeleAsync() =>
        Tablo.Include(p => p.Kategori).OrderBy(p => p.Ad).ToListAsync();

    public Task<List<Parca>> KritikStoktakileriGetirAsync() =>
        // KritikStoktaMi veritabanında olmayan hesaplanan bir özellik olduğu için
        // koşul SQL'e çevrilebilecek şekilde açıkça yazılır.
        Tablo.Include(p => p.Kategori)
             .Where(p => p.StokMiktari <= p.KritikStokSeviyesi)
             .OrderBy(p => p.StokMiktari)
             .ToListAsync();

    public Task<bool> IsEmrindeKullanildiMiAsync(int parcaId) =>
        Context.ParcaKalemleri.AnyAsync(k => k.ParcaId == parcaId);
}

public class IsEmriRepository(OtoServisDbContext context) : EfRepository<IsEmri>(context), IIsEmriRepository
{
    /// <summary>İş emrini tüm ilişkileriyle birlikte getiren ortak sorgu (tekrar yazmamak için).</summary>
    private IQueryable<IsEmri> DetayliSorgu() =>
        Tablo.Include(i => i.Arac).ThenInclude(a => a.Musteri)
             .Include(i => i.Danisman)
             .Include(i => i.Usta)
             .Include(i => i.Kalemler)
             .Include(i => i.DurumGecmisi).ThenInclude(g => g.Personel)
             .AsSplitQuery();   // Çok sayıda Include varken sorguyu parçalara bölerek performansı korur.

    public Task<IsEmri?> DetayliGetirAsync(int id) =>
        DetayliSorgu().FirstOrDefaultAsync(i => i.Id == id);

    public Task<List<IsEmri>> DetayliListeleAsync(IsEmriDurumu? durum = null, DateTime? baslangic = null, DateTime? bitis = null)
    {
        var sorgu = DetayliSorgu();

        if (durum.HasValue)
            sorgu = sorgu.Where(i => i.Durum == durum.Value);
        if (baslangic.HasValue)
            sorgu = sorgu.Where(i => i.AcilisTarihi >= baslangic.Value);
        if (bitis.HasValue)
            sorgu = sorgu.Where(i => i.AcilisTarihi < bitis.Value.Date.AddDays(1));

        return sorgu.OrderByDescending(i => i.AcilisTarihi).ToListAsync();
    }

    public Task<List<IsEmri>> AracGecmisiAsync(int aracId) =>
        DetayliSorgu().Where(i => i.AracId == aracId).OrderByDescending(i => i.AcilisTarihi).ToListAsync();

    public async Task<string> SonrakiIsEmriNoAsync()
    {
        var onEk = $"IE-{DateTime.Now.Year}-";
        var sonNo = await Tablo.Where(i => i.IsEmriNo.StartsWith(onEk))
                               .OrderByDescending(i => i.IsEmriNo)
                               .Select(i => i.IsEmriNo)
                               .FirstOrDefaultAsync();

        var siradaki = sonNo is null ? 1 : int.Parse(sonNo[onEk.Length..]) + 1;
        return $"{onEk}{siradaki:D4}";
    }
}
