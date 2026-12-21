using DevExpress.XtraEditors;
using OtoServis.Business.Guvenlik;
using OtoServis.Entities.Exceptions;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Kullanıcıya gösterilen tüm mesaj kutuları buradan geçer.
/// Böylece uygulamanın her yerinde aynı görünüm ve aynı hata davranışı olur.
///
/// XtraMessageBox: DevExpress'in MessageBox'ı. Seçilen temaya (skin) uyar.
/// </summary>
public static class Mesaj
{
    public static void Bilgi(string metin, string baslik = "Bilgi") =>
        XtraMessageBox.Show(metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(string metin, string baslik = "Uyarı") =>
        XtraMessageBox.Show(metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>Evet/Hayır sorusu sorar; Evet'e basılırsa true döner.</summary>
    public static bool Onay(string metin, string baslik = "Onay") =>
        XtraMessageBox.Show(metin, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>
    /// Bir hatayı türüne göre kullanıcıya uygun dille gösterir.
    ///
    /// - YetkiException   : Kullanıcının rolü bu işlemi yapmaya yetmiyor.
    /// - IsKuraliException: Beklenen, kullanıcının düzeltebileceği durum ("Bu plaka zaten kayıtlı").
    /// - Veritabanı hatası: Bağlantı koptu, sunucu kapalı vb.
    /// - Diğer her şey     : Beklenmeyen hata. Ayrıntısı günlük dosyasına yazılır.
    ///
    /// Sıralama önemli: YetkiException, IsKuraliException'dan türediği için önce o kontrol edilir
    /// (pattern matching'de ilk eşleşen dal çalışır).
    /// </summary>
    public static void Hata(Exception ex)
    {
        ex = AsilHata(ex);

        switch (ex)
        {
            case YetkiException:
                XtraMessageBox.Show(ex.Message, "Yetkisiz İşlem", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                break;

            case IsKuraliException:
                Uyari(ex.Message);
                break;

            case var _ when VeritabaniHatasiMi(ex):
                HataGunlugu.Yaz(ex);
                XtraMessageBox.Show(
                    "Veritabanı ile iletişim kurulamadı.\n\n" +
                    "PostgreSQL hizmetinin çalıştığından ve appsettings.Local.json dosyasındaki " +
                    "bağlantı bilgilerinin doğru olduğundan emin olun.\n\n" +
                    $"Ayrıntı: {ex.Message}",
                    "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;

            default:
                HataGunlugu.Yaz(ex);
                XtraMessageBox.Show(
                    $"Beklenmeyen bir hata oluştu:\n\n{ex.Message}\n\n" +
                    $"Ayrıntılar günlük dosyasına yazıldı:\n{HataGunlugu.DosyaYolu}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
        }
    }

    /// <summary>Async kodda hatalar bazen AggregateException içine sarılı gelir; asıl hatayı çıkarır.</summary>
    private static Exception AsilHata(Exception ex) =>
        ex is AggregateException { InnerExceptions.Count: 1 } agg ? AsilHata(agg.InnerExceptions[0]) : ex;

    /// <summary>
    /// Hata zincirinde (InnerException) PostgreSQL ya da bağlantı kaynaklı bir hata var mı?
    /// Arayüz katmanı Npgsql kütüphanesini doğrudan tanımasın diye tür adına bakılır.
    /// </summary>
    public static bool VeritabaniHatasiMi(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            var tur = e.GetType().FullName ?? string.Empty;
            if (tur.StartsWith("Npgsql") || tur.Contains("DbUpdate") || e is System.Net.Sockets.SocketException)
                return true;
        }
        return false;
    }
}
