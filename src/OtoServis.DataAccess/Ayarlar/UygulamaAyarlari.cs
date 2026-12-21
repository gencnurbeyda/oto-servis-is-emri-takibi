using System.Text.Json;
using System.Text.Json.Nodes;

namespace OtoServis.DataAccess.Ayarlar;

/// <summary>
/// Gizli ayarları (veritabanı bağlantı dizesi, yapay zeka API anahtarı) okuyan sınıf.
///
/// Ayarlar "appsettings.Local.json" dosyasından okunur. Bu dosya .gitignore'da olduğu için GitHub'a GİTMEZ.
/// Repoda yalnızca şablonu (appsettings.example.json) bulunur.
///
/// Dosya şu sırayla aranır:
///   1) Programın çalıştığı klasör ve üst klasörler (geliştirme sırasında çözüm kök klasöründeki dosya bulunur).
///   2) Kullanıcının ayar klasörü: %APPDATA%\OtoServis\appsettings.Local.json
///      Program setup.exe ile "Program Files" altına kurulduğunda oraya yazılamaz (yönetici izni gerekir);
///      bu yüzden giriş ekranındaki "Bağlantı ayarları" penceresi ayarı bu klasöre kaydeder.
/// </summary>
public static class UygulamaAyarlari
{
    public const string DosyaAdi = "appsettings.Local.json";

    /// <summary>Kurulu programın ayar dosyasını yazdığı klasör (her Windows kullanıcısına ayrı).</summary>
    public static string KullaniciAyarKlasoru =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "OtoServis");

    // Lazy<T>: Dosya yalnızca İLK ihtiyaç duyulduğunda bir kez okunur, sonra bellekten kullanılır.
    // Ayar değiştirilince Yenile() yeni bir Lazy oluşturur; böylece bir sonraki okuma dosyayı baştan okur.
    private static Lazy<JsonDocument?> Belge = new(DosyayiOku);

    /// <summary>Ayar dosyasının bir sonraki erişimde yeniden okunmasını sağlar.</summary>
    public static void Yenile() => Belge = new Lazy<JsonDocument?>(DosyayiOku);

    /// <summary>
    /// Veritabanı bağlantı dizesini kaydeder ve ayarları yeniler.
    /// Bulunmuş bir ayar dosyası varsa onu günceller (içindeki API anahtarı vb. korunur);
    /// yoksa kullanıcı ayar klasöründe yeni dosya oluşturur.
    /// JsonNode: JSON'u okunup DEĞİŞTİRİLEBİLEN bir ağaç olarak tutar (JsonDocument salt okunurdur).
    /// </summary>
    public static void BaglantiyiKaydet(string baglantiDizesi)
    {
        _ = Belge.Value; // Mevcut dosyanın yolunu (AyarDosyasiYolu) öğrenmek için.
        var yol = AyarDosyasiYolu ?? Path.Combine(KullaniciAyarKlasoru, DosyaAdi);

        JsonObject kok;
        try
        {
            kok = File.Exists(yol) ? JsonNode.Parse(File.ReadAllText(yol)) as JsonObject ?? [] : [];
        }
        catch (JsonException)
        {
            kok = []; // Bozuk dosya: baştan yazılır.
        }

        if (kok["ConnectionStrings"] is not JsonObject baglantilar)
        {
            baglantilar = [];
            kok["ConnectionStrings"] = baglantilar;
        }
        baglantilar["OtoServisDb"] = baglantiDizesi;

        Directory.CreateDirectory(Path.GetDirectoryName(yol)!);
        File.WriteAllText(yol, kok.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
        Yenile();
    }

    /// <summary>Bağlantı bilgisi (ortam değişkeni veya ayar dosyasında) tanımlı mı?</summary>
    public static bool BaglantiTanimliMi =>
        Environment.GetEnvironmentVariable("OTOSERVIS_DB") is { Length: > 0 } || KayitliBaglanti is not null;

    /// <summary>Kayıtlı bağlantı dizesi (yoksa null). Ayar penceresini doldurmak için.</summary>
    public static string? KayitliBaglanti => Oku("ConnectionStrings", "OtoServisDb");

    public static string VeritabaniBaglantisi =>
        Environment.GetEnvironmentVariable("OTOSERVIS_DB")
        ?? Oku("ConnectionStrings", "OtoServisDb")
        ?? throw new InvalidOperationException(
            "Veritabanı bağlantı bilgisi bulunamadı. Giriş ekranındaki \"Bağlantı ayarları...\" " +
            $"bağlantısından girin veya '{DosyaAdi}' dosyasını oluşturun (şablon: appsettings.example.json).");

    public static string? YapayZekaApiAnahtari =>
        Environment.GetEnvironmentVariable("OTOSERVIS_AI_KEY") ?? Oku("YapayZeka", "ApiAnahtari");

    public static string YapayZekaModeli => Oku("YapayZeka", "Model") ?? "claude-opus-5-5";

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
        AyarDosyasiYolu = null;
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

        var kullaniciDosyasi = Path.Combine(KullaniciAyarKlasoru, DosyaAdi);
        if (File.Exists(kullaniciDosyasi))
        {
            AyarDosyasiYolu = kullaniciDosyasi;
            return JsonDocument.Parse(File.ReadAllText(kullaniciDosyasi));
        }
        return null;
    }
}
