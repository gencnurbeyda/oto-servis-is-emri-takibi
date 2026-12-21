using Microsoft.EntityFrameworkCore;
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
}
