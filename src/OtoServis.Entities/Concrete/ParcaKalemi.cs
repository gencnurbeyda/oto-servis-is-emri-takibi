using OtoServis.Entities.Abstract;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Entities.Concrete;

/// <summary>İş emrinde kullanılan yedek parça. Tutar = Miktar × Birim Fiyat.</summary>
public class ParcaKalemi : IsKalemi
{
    private int _miktar = 1;
    private decimal _birimFiyat;

    public int ParcaId { get; set; }
    public Parca Parca { get; set; } = null!;

    public int Miktar
    {
        get => _miktar;
        set => _miktar = value <= 0 ? throw new IsKuraliException("Miktar en az 1 olmalıdır.") : value;
    }

    /// <summary>
    /// Fiyat, eklendiği andaki satış fiyatı olarak kopyalanır.
    /// Böylece parçanın fiyatı ileride değişse bile eski iş emirlerinin tutarı bozulmaz.
    /// </summary>
    public decimal BirimFiyat
    {
        get => _birimFiyat;
        set => _birimFiyat = value < 0 ? throw new IsKuraliException("Birim fiyat negatif olamaz.") : value;
    }

    public override string KalemTuru => "Parça";

    public override decimal ToplamTutar() => Miktar * BirimFiyat;
}
