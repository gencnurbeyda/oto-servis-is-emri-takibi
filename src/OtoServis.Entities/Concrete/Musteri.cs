using OtoServis.Entities.Abstract;
using OtoServis.Entities.Enums;

namespace OtoServis.Entities.Concrete;

/// <summary>Servise aracını getiren müşteri. Kisi sınıfından kalıtım alır.</summary>
public class Musteri : Kisi
{
    public MusteriTipi Tip { get; set; } = MusteriTipi.Bireysel;

    /// <summary>Yalnızca kurumsal müşterilerde dolu olur.</summary>
    public string? FirmaAdi { get; set; }

    public string? VergiNo { get; set; }

    public string? Adres { get; set; }

    /// <summary>Bir müşterinin birden fazla aracı olabilir (1'e çok ilişki).</summary>
    public ICollection<Arac> Araclar { get; set; } = new List<Arac>();

    public override string KisiTuru => Tip == MusteriTipi.Kurumsal ? "Kurumsal Müşteri" : "Bireysel Müşteri";

    /// <summary>Listelerde gösterilecek ad: kurumsal ise firma adı öne çıkar.</summary>
    public string GorunenAd => Tip == MusteriTipi.Kurumsal && !string.IsNullOrWhiteSpace(FirmaAdi)
        ? $"{FirmaAdi} ({AdSoyad})"
        : AdSoyad;

    public override string ToString() => GorunenAd;
}
