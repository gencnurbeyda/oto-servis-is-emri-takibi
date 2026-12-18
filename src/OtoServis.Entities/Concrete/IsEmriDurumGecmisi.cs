using OtoServis.Entities.Abstract;
using OtoServis.Entities.Enums;

namespace OtoServis.Entities.Concrete;

/// <summary>
/// İş emrinin her durum değişikliğinin kaydı (kim, ne zaman, hangi durumdan hangisine).
/// Böylece bir aracın servisteki tüm yolculuğu zaman çizelgesi olarak gösterilebilir.
/// </summary>
public class IsEmriDurumGecmisi : BaseEntity
{
    public int IsEmriId { get; set; }
    public IsEmri IsEmri { get; set; } = null!;

    /// <summary>İlk kayıtta önceki durum yoktur, bu yüzden boş olabilir (nullable).</summary>
    public IsEmriDurumu? EskiDurum { get; set; }

    public IsEmriDurumu YeniDurum { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;

    public int? PersonelId { get; set; }
    public Personel? Personel { get; set; }

    public string? Not { get; set; }
}
