using Microsoft.EntityFrameworkCore;
using Npgsql;
using OtoServis.DataAccess;
using OtoServis.DataAccess.Ayarlar;
using OtoServis.DataAccess.Context;

namespace OtoServis.Tests;

/// <summary>
/// Entegrasyon testleri için AYRI bir test veritabanı (oto_servis_test) hazırlar.
/// Gerçek verilere asla dokunulmaz: bağlantı dizesindeki veritabanı adı değiştirilir.
///
/// xUnit "fixture": Test sınıfı başlamadan BİR KEZ oluşturulur, tüm testler paylaşır.
/// </summary>
public sealed class VeritabaniFixture : IDisposable
{
    public const string TestVeritabaniAdi = "oto_servis_test";

    public DbContextOptions<OtoServisDbContext> Secenekler { get; }

    public VeritabaniFixture()
    {
        var baglanti = new NpgsqlConnectionStringBuilder(UygulamaAyarlari.VeritabaniBaglantisi)
        {
            Database = TestVeritabaniAdi
        }.ConnectionString;

        Secenekler = new DbContextOptionsBuilder<OtoServisDbContext>().UseNpgsql(baglanti).Options;

        using var context = new OtoServisDbContext(Secenekler);
        context.Database.EnsureDeleted();
        context.Database.Migrate();   // Gerçek uygulamadaki migration'lar aynen uygulanır.
    }

    /// <summary>Servislere verilecek fabrika: her çağrıda test veritabanına bağlı yeni bir UoW.</summary>
    public Func<IUnitOfWork> UowFabrikasi => () => new UnitOfWork(new OtoServisDbContext(Secenekler));

    /// <summary>Her testten önce tüm tablolar boşaltılır; testler birbirini etkilemez.</summary>
    public void Temizle()
    {
        using var context = new OtoServisDbContext(Secenekler);
        context.Database.ExecuteSqlRaw("""
            TRUNCATE "IsEmriDurumGecmisleri", "IsKalemleri", "IsEmirleri", "Araclar", "Musteriler",
                     "Parcalar", "ParcaKategorileri", "Personeller" RESTART IDENTITY CASCADE;
            """);
    }

    public void Dispose()
    {
        using var context = new OtoServisDbContext(Secenekler);
        context.Database.EnsureDeleted();
    }
}
