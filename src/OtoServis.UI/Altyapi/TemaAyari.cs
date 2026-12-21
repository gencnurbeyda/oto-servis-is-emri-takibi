using DevExpress.LookAndFeel;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Kullanıcının Ribbon'daki "Tema" galerisinden seçtiği DevExpress temasını (skin) ve renk paletini
/// hatırlar; program bir sonraki açılışında aynı görünümle başlar.
///
/// Ayar, kullanıcının kendi klasörüne düz metin olarak yazılır:
///   %LocalAppData%\OtoServis\tema.txt   (1. satır: tema adı, 2. satır: palet adı)
/// </summary>
public static class TemaAyari
{
    private const string VarsayilanTema = "WXI"; // Windows 11 görünümlü modern DevExpress teması.

    private static readonly string DosyaYolu = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OtoServis", "tema.txt");

    public static void Yukle()
    {
        try
        {
            if (File.Exists(DosyaYolu))
            {
                var satirlar = File.ReadAllLines(DosyaYolu);
                if (satirlar.Length >= 1 && !string.IsNullOrWhiteSpace(satirlar[0]))
                {
                    var palet = satirlar.Length >= 2 ? satirlar[1] : string.Empty;
                    UserLookAndFeel.Default.SetSkinStyle(satirlar[0], palet);
                    return;
                }
            }
        }
        catch
        {
            // Bozuk ayar dosyası programın açılmasını engellememeli; varsayılan temaya düşülür.
        }

        UserLookAndFeel.Default.SetSkinStyle(VarsayilanTema);
    }

    public static void Kaydet()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
            File.WriteAllLines(DosyaYolu,
            [
                UserLookAndFeel.Default.SkinName,
                UserLookAndFeel.Default.ActiveSvgPaletteName ?? string.Empty
            ]);
        }
        catch
        {
            // Tema kaydedilemezse önemli değil; bir sonraki açılışta varsayılan tema kullanılır.
        }
    }
}
