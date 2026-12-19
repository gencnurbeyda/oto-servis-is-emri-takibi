using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using OtoServis.DataAccess.Context;
using OtoServis.DataAccess.Repositories.Abstract;
using OtoServis.Entities.Abstract;

namespace OtoServis.DataAccess.Repositories.Concrete;

/// <summary>
/// IRepository&lt;T&gt; arayüzünün Entity Framework ile yazılmış GENERIC uygulaması.
/// Bu tek sınıf, tüm tabloların temel CRUD işlemlerini yapar (kod tekrarı yok).
/// Metotlar "virtual": Özel repository'ler gerekirse bunları override edebilir.
/// </summary>
public class EfRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly OtoServisDbContext Context;
    protected readonly DbSet<T> Tablo;

    public EfRepository(OtoServisDbContext context)
    {
        Context = context;
        Tablo = context.Set<T>();
    }

    public virtual Task<T?> GetirAsync(int id) =>
        Tablo.FirstOrDefaultAsync(x => x.Id == id);

    public virtual Task<List<T>> ListeleAsync(Expression<Func<T, bool>>? filtre = null) =>
        filtre is null ? Tablo.ToListAsync() : Tablo.Where(filtre).ToListAsync();

    public virtual Task<bool> VarMiAsync(Expression<Func<T, bool>> filtre) =>
        Tablo.AnyAsync(filtre);

    public virtual Task<int> SayAsync(Expression<Func<T, bool>>? filtre = null) =>
        filtre is null ? Tablo.CountAsync() : Tablo.CountAsync(filtre);

    public virtual async Task EkleAsync(T varlik) =>
        await Tablo.AddAsync(varlik);

    /// <summary>
    /// Yalnızca verilen kaydın kendisini "değişti" olarak işaretler.
    /// (Tablo.Update() ilişkili tüm nesneleri de güncellemeye çalışırdı; bu yöntem daha güvenli.)
    /// </summary>
    public virtual void Guncelle(T varlik) =>
        Context.Entry(varlik).State = EntityState.Modified;

    public virtual void Sil(T varlik) =>
        Tablo.Remove(varlik);
}
