using OtoServis.Entities.Abstract;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Entities.Concrete;

/// <summary>Stokta tutulan yedek parça.</summary>
public class Parca : BaseEntity
{
    private string _stokKodu = string.Empty;
    private string _ad = string.Empty;
    private decimal _alisFiyati;
    private decimal _satisFiyati;
    private int _stokMiktari;
    private int _kritikStokSeviyesi = 5;

    public string StokKodu
    {
        get => _stokKodu;
        set => _stokKodu = string.IsNullOrWhiteSpace(value)
            ? throw new IsKuraliException("Stok kodu boş bırakılamaz.")
            : value.Trim().ToUpperInvariant();
    }

    public string Ad
    {
        get => _ad;
        set => _ad = string.IsNullOrWhiteSpace(value)
            ? throw new IsKuraliException("Parça adı boş bırakılamaz.")
            : value.Trim();
    }

    public string? Marka { get; set; }

    public decimal AlisFiyati
    {
        get => _alisFiyati;
        set => _alisFiyati = value < 0 ? throw new IsKuraliException("Alış fiyatı negatif olamaz.") : value;
    }

    public decimal SatisFiyati
    {
        get => _satisFiyati;
        set => _satisFiyati = value < 0 ? throw new IsKuraliException("Satış fiyatı negatif olamaz.") : value;
    }

    /// <summary>
    /// Stok miktarı dışarıdan doğrudan değiştirilemez ("private set").
    /// Yalnızca StokEkle / StokDus metotlarıyla, kurallara uyarak değişir.
    /// </summary>
    public int StokMiktari
    {
        get => _stokMiktari;
        private set => _stokMiktari = value;
    }

    public int KritikStokSeviyesi
    {
        get => _kritikStokSeviyesi;
        set => _kritikStokSeviyesi = value < 0 ? throw new IsKuraliException("Kritik stok seviyesi negatif olamaz.") : value;
    }

    // ---- İlişkiler ----
    public int KategoriId { get; set; }
    public ParcaKategori Kategori { get; set; } = null!;

    /// <summary>Stok kritik seviyeye düştü mü? (Arayüzde kırmızı uyarı için kullanılır.)</summary>
    public bool KritikStoktaMi => StokMiktari <= KritikStokSeviyesi;

    /// <summary>Birim başına kâr.</summary>
    public decimal BirimKar => SatisFiyati - AlisFiyati;

    public void StokEkle(int miktar)
    {
        if (miktar <= 0)
            throw new IsKuraliException("Eklenecek miktar sıfırdan büyük olmalıdır.");
        StokMiktari += miktar;
    }

    public void StokDus(int miktar)
    {
        if (miktar <= 0)
            throw new IsKuraliException("Düşülecek miktar sıfırdan büyük olmalıdır.");
        if (miktar > StokMiktari)
            throw new IsKuraliException($"Yetersiz stok! '{Ad}' için mevcut stok: {StokMiktari}, istenen: {miktar}.");
        StokMiktari -= miktar;
    }

    public override string ToString() => $"{StokKodu} - {Ad}";
}
