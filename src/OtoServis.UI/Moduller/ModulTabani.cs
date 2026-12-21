using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Moduller;

/// <summary>
/// Ana formun ortasında gösterilen tüm ekranların (Gösterge Paneli, Müşteriler, Araçlar...) ortak atası.
///
/// OOP açısından:
///  - "abstract": Tek başına nesnesi oluşturulamaz, yalnızca kalıtım için vardır.
///  - Her modül Baslik ve YenileAsync'i KENDİNE GÖRE yazmak ZORUNDADIR (abstract üyeler).
///  - Ana form, hangi modül olduğunu bilmeden hepsine aynı şekilde davranır:
///        await aktifModul.YenileAsync();   // Müşteri modülü müşterileri, parça modülü parçaları yükler.
///    Bu, çok biçimliliğin (polymorphism) arayüzdeki karşılığıdır.
///
/// XtraUserControl: DevExpress'in UserControl'ü; uygulamanın temasına (skin) uyar.
/// </summary>
public abstract class ModulTabani : XtraUserControl
{
    protected ModulTabani()
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(12);
    }

    /// <summary>Ana formun başlığında ve gezinme menüsünde görünen ad.</summary>
    public abstract string Baslik { get; }

    /// <summary>Modül ekrana her geldiğinde verileri veritabanından yeniden yükler.</summary>
    public abstract Task YenileAsync();

    /// <summary>
    /// Ribbon'daki "Yeni" düğmesine basıldığında çalışır.
    /// "virtual": Varsayılan davranış "bu modülde yeni kayıt yok"tur; isteyen modül ezer (override).
    /// </summary>
    public virtual Task YeniKayitAsync() => Task.CompletedTask;

    /// <summary>Bu modülün "Yeni" düğmesi var mı?</summary>
    public virtual bool YeniKayitDestekler => false;

    /// <summary>
    /// Bir işlemi bekleme göstergesiyle ve hata yakalamayla çalıştırır.
    /// Modüllerdeki her düğme bunu kullanır; böylece her yere ayrı try/catch yazmaya gerek kalmaz.
    /// </summary>
    protected async Task GuvenliCalistirAsync(Func<Task> islem, bool beklemeGoster = true)
    {
        var bekleme = beklemeGoster && IsHandleCreated ? SplashScreenManager.ShowOverlayForm(this) : null;
        try
        {
            await islem();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        finally
        {
            if (bekleme is not null)
                SplashScreenManager.CloseOverlayForm(bekleme);
        }
    }
}
