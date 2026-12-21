using Microsoft.EntityFrameworkCore;
using Npgsql;
using OtoServis.DataAccess.Context;

namespace OtoServis.Business.Kurulum;

/// <summary>
/// Uygulama açılırken veritabanını kullanıma hazırlar.
///
/// MigrateAsync(): Veritabanı yoksa oluşturur, varsa henüz uygulanmamış migration'ları uygular.
/// Böylece program yeni bir bilgisayara kurulduğunda (setup.exe) tabloları elle oluşturmaya gerek kalmaz.
/// Zaten güncel olan bir veritabanında hiçbir şey değiştirmez; bu yüzden her açılışta güvenle çağrılabilir.
/// </summary>
public static class VeritabaniHazirlayici
{
    public static async Task HazirlaAsync()
    {
        await using var context = new OtoServisDbContext();
        await context.Database.MigrateAsync();
    }

    /// <summary>
    /// Verilen bağlantı bilgileriyle PostgreSQL SUNUCUSUNA bağlanmayı dener.
    /// Veritabanının kendisine değil "postgres" bakım veritabanına bağlanır: Böylece
    /// oto_servis veritabanı henüz oluşturulmamış olsa bile sunucu/kullanıcı/şifre doğrulanabilir
    /// (veritabanını ilk açılışta MigrateAsync oluşturur).
    /// </summary>
    public static async Task BaglantiyiDeneAsync(string baglantiDizesi, CancellationToken iptal = default)
    {
        var deneme = new NpgsqlConnectionStringBuilder(baglantiDizesi)
        {
            Database = "postgres",
            Timeout = 5
        };
        await using var baglanti = new NpgsqlConnection(deneme.ConnectionString);
        await baglanti.OpenAsync(iptal);
    }
}
