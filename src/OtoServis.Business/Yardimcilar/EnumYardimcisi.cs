using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace OtoServis.Business.Yardimcilar;

/// <summary>
/// Enum değerlerini kullanıcıya Türkçe ve okunaklı göstermek için yardımcı metotlar.
/// Örn: IsEmriDurumu.ParcaBekleniyor → "Parça Bekleniyor"
///
/// "Extension method" (genişletme metodu): İlk parametredeki "this" sayesinde
/// sanki Enum'un kendi metoduymuş gibi çağrılır:  durum.GorunenAd()
/// </summary>
public static class EnumYardimcisi
{
    /// <summary>[Display(Name = "...")] etiketindeki adı okur (Reflection ile). Etiket yoksa kod adını döner.</summary>
    public static string GorunenAd(this Enum deger)
    {
        var alan = deger.GetType().GetField(deger.ToString());
        return alan?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? deger.ToString();
    }

    /// <summary>
    /// Bir enum'un tüm değerlerini (Değer, Ad) çiftleri olarak verir; açılır listeleri doldurmak için.
    /// "where T : struct, Enum": Generic kısıt — yalnızca enum türleriyle çağrılabilir.
    /// </summary>
    public static IReadOnlyList<EnumSecenek<T>> Secenekler<T>() where T : struct, Enum =>
        Enum.GetValues<T>().Select(d => new EnumSecenek<T>(d, d.GorunenAd())).ToList();
}

/// <summary>Açılır listede bir seçenek. "record": Değer eşitliğine sahip, kısa yazılan veri sınıfı.</summary>
public record EnumSecenek<T>(T Deger, string Ad) where T : struct, Enum
{
    public override string ToString() => Ad;
}
