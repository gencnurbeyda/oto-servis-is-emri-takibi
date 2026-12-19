using OtoServis.DataAccess;

namespace OtoServis.Business.Servisler.Concrete;

/// <summary>
/// Tüm servislerin ortak atası (soyut sınıf).
///
/// Her servis metodu kendi kısa ömürlü Unit of Work'ünü açar ve iş bitince kapatır:
///     await using var uow = YeniUow();
/// Masaüstü uygulamalarında önerilen yöntem budur: Uzun süre açık kalan bir DbContext
/// zamanla şişer ve eski (bayat) veri göstermeye başlar.
///
/// "Func&lt;IUnitOfWork&gt;" (fabrika metodu): Servis, UoW'ün NASIL oluşturulduğunu bilmez.
/// Normalde gerçek veritabanına bağlanır; testlerde ise test veritabanına bağlanan
/// bir fabrika verilebilir (Dependency Injection).
/// </summary>
public abstract class ServisTabani(Func<IUnitOfWork>? uowFabrikasi = null)
{
    private readonly Func<IUnitOfWork> _uowFabrikasi = uowFabrikasi ?? (() => new UnitOfWork());

    protected IUnitOfWork YeniUow() => _uowFabrikasi();
}
