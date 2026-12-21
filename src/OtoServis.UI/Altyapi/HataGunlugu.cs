using System.Text;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Beklenmeyen hataların ayrıntısını (stack trace) bir metin dosyasına yazar.
/// Kullanıcıya teknik ayrıntı gösterilmez ama sorun sonradan bu dosyadan incelenebilir.
///
/// Dosya: %LocalAppData%\OtoServis\hata_gunlugu.txt
/// (Her Windows kullanıcısının kendi klasörü; programın kurulu olduğu klasöre yazma izni gerekmez.)
/// </summary>
public static class HataGunlugu
{
    public static string DosyaYolu { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OtoServis", "hata_gunlugu.txt");

    // Aynı anda iki hata yazılmaya çalışılırsa dosya bozulmasın diye kilit nesnesi.
    private static readonly Lock Kilit = new();

    public static void Yaz(Exception ex)
    {
        try
        {
            var metin = new StringBuilder()
                .AppendLine(new string('=', 70))
                .AppendLine($"{DateTime.Now:dd.MM.yyyy HH:mm:ss}  {ex.GetType().FullName}")
                .AppendLine(ex.ToString())
                .AppendLine();

            lock (Kilit)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
                File.AppendAllText(DosyaYolu, metin.ToString());
            }
        }
        catch
        {
            // Günlük yazılamazsa (disk dolu vb.) uygulama yine de çalışmaya devam etmeli.
        }
    }
}
