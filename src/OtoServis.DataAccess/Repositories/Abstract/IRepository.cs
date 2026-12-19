using System.Linq.Expressions;
using OtoServis.Entities.Abstract;

namespace OtoServis.DataAccess.Repositories.Abstract;

/// <summary>
/// GENERIC depo arayüzü: Her tablo için ortak CRUD işlemlerinin sözleşmesi.
/// "T" yerine Musteri, Arac, Parca... ne gelirse gelsin aynı metotlar çalışır.
/// "where T : BaseEntity" kısıtı: Yalnızca BaseEntity'den türeyen sınıflar kullanılabilir.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetirAsync(int id);

    /// <summary>Filtre verilmezse tüm kayıtlar gelir. Örn: ListeleAsync(m => m.Ad.StartsWith("A"))</summary>
    Task<List<T>> ListeleAsync(Expression<Func<T, bool>>? filtre = null);

    Task<bool> VarMiAsync(Expression<Func<T, bool>> filtre);

    Task<int> SayAsync(Expression<Func<T, bool>>? filtre = null);

    Task EkleAsync(T varlik);

    void Guncelle(T varlik);

    void Sil(T varlik);
}
