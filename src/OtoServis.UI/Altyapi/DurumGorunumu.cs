using OtoServis.Business.Yardimcilar;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// İş emri durumlarının ekrandaki görünümü (renk ve yazı) TEK YERDE tanımlanır.
/// Liste, detay penceresi ve rapor aynı renkleri kullanır; değiştirmek gerekirse yalnızca burası değişir.
/// Renk hiçbir zaman tek başına bilgi taşımaz: her zaman durumun adıyla birlikte gösterilir.
/// </summary>
public static class DurumGorunumu
{
    public static Color Renk(IsEmriDurumu durum) => durum switch
    {
        IsEmriDurumu.Kabul => Color.FromArgb(0x5B, 0x6B, 0x7F),           // gri-mavi: yeni geldi
        IsEmriDurumu.ArizaTespit => Color.FromArgb(0x7B, 0x5C, 0xD6),     // mor: inceleniyor
        IsEmriDurumu.ParcaBekleniyor => Color.FromArgb(0xB7, 0x79, 0x1F), // amber: dışa bağlı bekleme
        IsEmriDurumu.Onarimda => Color.FromArgb(0x25, 0x7D, 0xE0),        // mavi: çalışılıyor
        IsEmriDurumu.Hazir => Color.FromArgb(0x2E, 0x8B, 0x57),           // yeşil: müşteri arayabilir
        IsEmriDurumu.TeslimEdildi => Color.FromArgb(0x6B, 0x72, 0x80),    // gri: kapandı
        IsEmriDurumu.IptalEdildi => Color.FromArgb(0xC6, 0x28, 0x28),     // kırmızı: iptal
        _ => Color.Gray
    };

    public static string Ad(IsEmriDurumu durum) => durum.GorunenAd();

    /// <summary>Açık iş emrinin tahmini teslim tarihi geçti mi?</summary>
    public static bool GecikmisMi(IsEmri isEmri) =>
        isEmri.DuzenlenebilirMi
        && isEmri.TahminiTeslimTarihi is { } tarih
        && tarih.Date < DateTime.Today;
}
