using OtoServis.Entities.Abstract;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Entities.Concrete;

/// <summary>Müşteriye ait araç. Bir aracın zaman içinde birçok iş emri olabilir.</summary>
public class Arac : BaseEntity
{
    private string _plaka = string.Empty;
    private string _marka = string.Empty;
    private string _model = string.Empty;
    private int _modelYili;
    private int _kilometre;
    private string? _sasiNo;

    /// <summary>Boşluklar silinir ve büyük harfe çevrilir: "34 abc 123" → "34ABC123".</summary>
    public string Plaka
    {
        get => _plaka;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new IsKuraliException("Plaka boş bırakılamaz.");

            var temiz = value.Replace(" ", string.Empty).ToUpperInvariant();
            if (temiz.Length < 5 || temiz.Length > 9 || !char.IsDigit(temiz[0]))
                throw new IsKuraliException("Geçerli bir plaka giriniz (örn: 34ABC123).");

            _plaka = temiz;
        }
    }

    public string Marka
    {
        get => _marka;
        set => _marka = string.IsNullOrWhiteSpace(value)
            ? throw new IsKuraliException("Marka boş bırakılamaz.")
            : value.Trim();
    }

    public string Model
    {
        get => _model;
        set => _model = string.IsNullOrWhiteSpace(value)
            ? throw new IsKuraliException("Model boş bırakılamaz.")
            : value.Trim();
    }

    public int ModelYili
    {
        get => _modelYili;
        set
        {
            if (value < 1950 || value > DateTime.Now.Year + 1)
                throw new IsKuraliException($"Model yılı 1950 ile {DateTime.Now.Year + 1} arasında olmalıdır.");
            _modelYili = value;
        }
    }

    /// <summary>Şasi numarası (VIN) isteğe bağlıdır; girilirse 17 karakter olmalıdır.</summary>
    public string? SasiNo
    {
        get => _sasiNo;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) { _sasiNo = null; return; }
            var temiz = value.Trim().ToUpperInvariant();
            if (temiz.Length != 17)
                throw new IsKuraliException("Şasi numarası 17 karakter olmalıdır.");
            _sasiNo = temiz;
        }
    }

    public YakitTipi YakitTipi { get; set; } = YakitTipi.Benzin;

    public string? Renk { get; set; }

    public int Kilometre
    {
        get => _kilometre;
        set => _kilometre = value < 0
            ? throw new IsKuraliException("Kilometre negatif olamaz.")
            : value;
    }

    // ---- İlişkiler ----
    public int MusteriId { get; set; }
    public Musteri Musteri { get; set; } = null!;

    public ICollection<IsEmri> IsEmirleri { get; set; } = new List<IsEmri>();

    /// <summary>Kilometre yalnızca ileri gidebilir; geri sarılmış kilometre kabul edilmez.</summary>
    public void KilometreGuncelle(int yeniKilometre)
    {
        if (yeniKilometre < Kilometre)
            throw new IsKuraliException(
                $"Yeni kilometre ({yeniKilometre:N0}) mevcut kilometreden ({Kilometre:N0}) küçük olamaz.");
        Kilometre = yeniKilometre;
    }

    /// <summary>Listelerde ve açılır kutularda görünecek kısa tanım.</summary>
    public string Tanim => $"{Plaka} - {Marka} {Model} ({ModelYili})";

    public override string ToString() => Tanim;
}
