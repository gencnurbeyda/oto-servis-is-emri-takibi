using OtoServis.DataAccess.Context;
using OtoServis.DataAccess.Repositories.Abstract;
using OtoServis.DataAccess.Repositories.Concrete;
using OtoServis.Entities.Concrete;

namespace OtoServis.DataAccess;

/// <summary>
/// Birlikte yapılması gereken veritabanı işlemlerini TEK BİR PAKET olarak yöneten arayüz.
/// Örn: İş emrine parça eklerken hem kalem eklenmeli hem stok düşmeli.
/// İkisi birlikte kaydedilir; biri başarısız olursa hiçbiri kaydedilmez.
///
/// IDisposable / IAsyncDisposable: "using" bloğu bitince veritabanı bağlantısı otomatik kapanır.
/// </summary>
public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    IMusteriRepository Musteriler { get; }
    IAracRepository Araclar { get; }
    IPersonelRepository Personeller { get; }
    IRepository<ParcaKategori> ParcaKategorileri { get; }
    IParcaRepository Parcalar { get; }
    IIsEmriRepository IsEmirleri { get; }

    /// <summary>Bekleyen tüm değişiklikleri tek seferde veritabanına yazar.</summary>
    Task<int> KaydetAsync();
}

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly OtoServisDbContext _context;

    // Repository'ler ilk kullanıldıklarında oluşturulur ("??=" operatörü: boşsa oluştur, doluysa olanı ver).
    private IMusteriRepository? _musteriler;
    private IAracRepository? _araclar;
    private IPersonelRepository? _personeller;
    private IRepository<ParcaKategori>? _parcaKategorileri;
    private IParcaRepository? _parcalar;
    private IIsEmriRepository? _isEmirleri;

    public UnitOfWork() : this(new OtoServisDbContext()) { }

    public UnitOfWork(OtoServisDbContext context) => _context = context;

    public IMusteriRepository Musteriler => _musteriler ??= new MusteriRepository(_context);
    public IAracRepository Araclar => _araclar ??= new AracRepository(_context);
    public IPersonelRepository Personeller => _personeller ??= new PersonelRepository(_context);
    public IRepository<ParcaKategori> ParcaKategorileri => _parcaKategorileri ??= new EfRepository<ParcaKategori>(_context);
    public IParcaRepository Parcalar => _parcalar ??= new ParcaRepository(_context);
    public IIsEmriRepository IsEmirleri => _isEmirleri ??= new IsEmriRepository(_context);

    public Task<int> KaydetAsync() => _context.SaveChangesAsync();

    public void Dispose() => _context.Dispose();

    public ValueTask DisposeAsync() => _context.DisposeAsync();
}
