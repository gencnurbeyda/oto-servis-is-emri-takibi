using System.Text.Json;

namespace OtoServis.DataAccess.Ayarlar;

/// <summary>
/// Gizli ayarları (veritabanı bağlantı dizesi, yapay zeka API anahtarı) okuyan sınıf.
///
/// Ayarlar "appsettings.Local.json" dosyasından okunur. Bu dosya .gitignore'da olduğu için GitHub'a GİTMEZ.
/// Repoda yalnızca şablonu (appsettings.example.json) bulunur.
///
/// Dosya şu sırayla aranır: önce programın çalıştığı klasör, sonra üst klasörler
/// (geliştirme sırasında çözüm kök klasöründeki dosya bulunur).
/// </summary>
public static class UygulamaAyarlari
{
    public const string DosyaAdi = "appsettings.Local.json";

    // Lazy<T>: Dosya yalnızca İLK ihtiyaç duyulduğunda bir kez okunur, sonra bellekten kullanılır.
    private static readonly Lazy<JsonDocument?> Belge = new(DosyayiOku);

    public static string VeritabaniBaglantisi =>
        Environment.GetEnvironmentVariable("OTOSERVIS_DB")
        ?? Oku("ConnectionStrings", "OtoServisDb")
        ?? throw new InvalidOperationException(
            $"Veritabanı bağlantı dizesi bulunamadı. '{DosyaAdi}' dosyasını oluşturun " +
            "(şablon: appsettings.example.json).");

    public static string? YapayZekaApiAnahtari =>
        Environment.GetEnvironmentVariable("OTOSERVIS_AI_KEY") ?? Oku("YapayZeka", "ApiAnahtari");

    public static string YapayZekaModeli => Oku("YapayZeka", "Model") ?? "claude-sonnet-5-5";

    /// <summary>Bulunan ayar dosyasının tam yolu (hata ayıklama için).</summary>
    public static string? AyarDosyasiYolu { get; private set; }

    private static string? Oku(string bolum, string anahtar)
    {
        var kok = Belge.Value?.RootElement;
        if (kok is null) return null;

        if (kok.Value.TryGetProperty(bolum, out var bolumElemani) &&
            bolumElemani.TryGetProperty(anahtar, out var deger) &&
            deger.ValueKind == JsonValueKind.String)
        {
            var metin = deger.GetString();
            return string.IsNullOrWhiteSpace(metin) ? null : metin;
        }
        return null;
    }

    private static JsonDocument? DosyayiOku()
    {
        var klasor = new DirectoryInfo(AppContext.BaseDirectory);
        while (klasor is not null)
        {
            var yol = Path.Combine(klasor.FullName, DosyaAdi);
            if (File.Exists(yol))
            {
                AyarDosyasiYolu = yol;
                return JsonDocument.Parse(File.ReadAllText(yol));
            }
            klasor = klasor.Parent;
        }
        return null;
    }
}
