using System.Globalization;
using DevExpress.XtraEditors;
using OtoServis.UI.Altyapi;
using OtoServis.UI.Formlar;

namespace OtoServis.UI;

/// <summary>
/// Uygulamanın giriş noktası (Main metodu). Program buradan başlar.
/// </summary>
internal static class Program
{
    /// <summary>
    /// [STAThread]: Windows Forms'un çalışması için gereken "tek iş parçacıklı" (Single Thread Apartment) mod.
    /// Pano (clipboard), sürükle-bırak gibi Windows özellikleri bunu gerektirir.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        // 1) Türkçe kültür: Tarihler "21.12.2026", paralar "1.250,00 ₺" biçiminde görünür.
        var turkce = new CultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = turkce;
        CultureInfo.DefaultThreadCurrentUICulture = turkce;
        Thread.CurrentThread.CurrentCulture = turkce;
        Thread.CurrentThread.CurrentUICulture = turkce;

        // 2) WinForms temel ayarları (yüksek DPI, görsel stiller) — .csproj'daki ayarlardan üretilir.
        ApplicationConfiguration.Initialize();

        // 3) DevExpress görünümü: Pencere çerçeveleri de temaya uysun, son seçilen tema yüklensin.
        WindowsFormsSettings.EnableFormSkins();
        WindowsFormsSettings.AllowDefaultSvgImages = DevExpress.Utils.DefaultBoolean.True;
        TemaAyari.Yukle();
        // Izgara düğmeleri ("Find" → "Bul" vb.) Türkçe olsun.
        DevExpress.XtraGrid.Localization.GridLocalizer.Active = new TurkceIzgaraMetinleri();

        // 4) Hiçbir yerde yakalanmamış hatalar için son güvenlik ağı: Program çökmek yerine mesaj gösterir.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Mesaj.Hata(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex) HataGunlugu.Yaz(ex);
        };

        // 5) Giriş -> Ana form döngüsü.
        //    "Oturumu Kapat" denirse döngü başa döner ve giriş ekranı tekrar açılır;
        //    giriş ekranı veya ana pencere kapatılırsa uygulama sona erer.
        while (true)
        {
            using (var giris = new GirisFormu())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;
            }

            using var anaForm = new AnaForm();
            Application.Run(anaForm);

            if (!anaForm.OturumKapatildi)
                return;
        }
    }
}
