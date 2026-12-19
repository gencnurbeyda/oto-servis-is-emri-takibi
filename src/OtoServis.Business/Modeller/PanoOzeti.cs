namespace OtoServis.Business.Modeller;

// Ana sayfadaki gösterge paneli (dashboard) için hazırlanan özet veriler.
// Bunlar veritabanı tablosu DEĞİLDİR; hesaplanıp arayüze taşınan "DTO"lardır (Data Transfer Object).
// "record": Yalnızca veri taşıyan, değiştirilemez (immutable) ve kısa yazılan sınıf türü.

public record PanoOzeti(
    int AcikIsEmriSayisi,
    int BugunAcilanSayisi,
    int TeslimeHazirSayisi,
    int BuAyTeslimEdilenSayisi,
    decimal BuAyCiro,
    int MusteriSayisi,
    int AracSayisi,
    int KritikStokSayisi,
    IReadOnlyList<DurumDagilimi> DurumDagilimi,
    IReadOnlyList<AylikCiro> AylikCirolar,
    IReadOnlyList<UstaPerformansi> UstaPerformanslari);

public record DurumDagilimi(string Durum, int Sayi);

public record AylikCiro(string Ay, decimal ParcaCirosu, decimal IscilikCirosu)
{
    public decimal Toplam => ParcaCirosu + IscilikCirosu;
}

public record UstaPerformansi(string Usta, int TamamlananIs, decimal IscilikSaati, decimal IscilikTutari);
