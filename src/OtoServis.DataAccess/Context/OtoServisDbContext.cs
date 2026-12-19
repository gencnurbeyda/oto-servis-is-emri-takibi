using Microsoft.EntityFrameworkCore;
using OtoServis.DataAccess.Ayarlar;
using OtoServis.Entities.Abstract;
using OtoServis.Entities.Concrete;

namespace OtoServis.DataAccess.Context;

/// <summary>
/// Veritabanı ile C# dünyası arasındaki köprü (Entity Framework Core).
/// Her DbSet bir tabloyu temsil eder. Tablolar, Configurations klasöründeki
/// ayar sınıflarına göre oluşturulur.
/// </summary>
public class OtoServisDbContext : DbContext
{
    public OtoServisDbContext() { }

    public OtoServisDbContext(DbContextOptions<OtoServisDbContext> options) : base(options) { }

    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Arac> Araclar => Set<Arac>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<ParcaKategori> ParcaKategorileri => Set<ParcaKategori>();
    public DbSet<Parca> Parcalar => Set<Parca>();
    public DbSet<IsEmri> IsEmirleri => Set<IsEmri>();
    public DbSet<IsKalemi> IsKalemleri => Set<IsKalemi>();
    public DbSet<ParcaKalemi> ParcaKalemleri => Set<ParcaKalemi>();
    public DbSet<IscilikKalemi> IscilikKalemleri => Set<IscilikKalemi>();
    public DbSet<IsEmriDurumGecmisi> IsEmriDurumGecmisleri => Set<IsEmriDurumGecmisi>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Dışarıdan ayar verilmediyse bağlantı dizesini ayar dosyasından al.
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseNpgsql(UygulamaAyarlari.VeritabaniBaglantisi);
    }

    /// <summary>Tüm tablolara uygulanacak genel kurallar.</summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Para alanları: toplam 18 basamak, virgülden sonra 2 basamak.
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);

        // PostgreSQL'de saat dilimsiz tarih kullanıyoruz (yerel saat: DateTime.Now).
        configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurations klasöründeki tüm IEntityTypeConfiguration sınıflarını otomatik bul ve uygula.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OtoServisDbContext).Assembly);
    }

    /// <summary>
    /// Kaydetmeden hemen önce, değiştirilen her kaydın GuncellemeTarihi alanını otomatik doldurur.
    /// override: DbContext'in orijinal metodunu kendi davranışımızla genişletiyoruz.
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var kayit in ChangeTracker.Entries<BaseEntity>())
        {
            if (kayit.State == EntityState.Added)
                kayit.Entity.OlusturmaTarihi = DateTime.Now;
            else if (kayit.State == EntityState.Modified)
                kayit.Entity.GuncellemeTarihi = DateTime.Now;
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
