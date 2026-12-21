using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// DevExpress'in hazır SVG ikon kütüphanesinden (DevExpress.Images) ikon getirir.
/// SVG = vektör çizim: Ekran ölçeği (%100, %150, %200) ne olursa olsun bulanıklaşmaz.
///
/// Sabitler (const) sayesinde ikon yolları tek yerde durur; yanlış yazım derleme sırasında değil
/// çalışırken fark edilir, o yüzden ikon bulunamazsa null döner ve program çökmez.
/// </summary>
public static class Ikonlar
{
    public const string Pano = "business objects/bo_dashboard";
    public const string IsEmri = "business objects/bo_task";
    public const string Musteri = "business objects/bo_customer";
    public const string Arac = "icon builder/travel_car";
    public const string Parca = "icon builder/shopping_box";
    public const string Personel = "business objects/bo_employee";
    public const string Ekle = "icon builder/actions_addcircled";
    public const string Duzenle = "icon builder/actions_edit";
    public const string Sil = "icon builder/actions_deletecircled";
    public const string Yenile = "icon builder/actions_refresh";
    public const string Anahtar = "icon builder/security_key";
    public const string Cikis = "outlook inspired/close";
    public const string Hakkinda = "outlook inspired/about";
    public const string Kullanici = "icon builder/actions_user";
    public const string Veritabani = "icon builder/actions_database";
    public const string Saat = "icon builder/actions_clock";
    public const string Yazdir = "icon builder/actions_print";
    public const string YapayZeka = "icon builder/business_idea";
    public const string Kilit = "icon builder/security_lock";
    public const string Kaydet = "outlook inspired/save";
    public const string Gecmis = "icon builder/actions_list";
    public const string StokGiris = "icon builder/shopping_delivery";
    public const string Kategori = "icon builder/actions_list";
    public const string Pdf = "export/exporttopdf";

    private static readonly Dictionary<string, SvgImage?> Onbellek = new();

    public static SvgImage? Getir(string ad)
    {
        if (Onbellek.TryGetValue(ad, out var ikon))
            return ikon;

        // Kaynak adlarında boşluklar "%20" olarak saklanır; iki yazımı da dener.
        var yol = $"svgimages/{ad}.svg";
        ikon = ImageResourceCache.Default.GetSvgImage(yol)
               ?? ImageResourceCache.Default.GetSvgImage(yol.Replace(" ", "%20"));

        Onbellek[ad] = ikon;
        return ikon;
    }
}
