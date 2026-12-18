using OtoServis.Entities.Abstract;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Entities.Concrete;

/// <summary>Ustanın harcadığı emek. Tutar = Saat × Saatlik Ücret.</summary>
public class IscilikKalemi : IsKalemi
{
    private decimal _saat;
    private decimal _saatlikUcret;

    /// <summary>İşi yapan usta (isteğe bağlı).</summary>
    public int? UstaId { get; set; }
    public Personel? Usta { get; set; }

    /// <summary>Ondalıklı olabilir: 1,5 saat gibi.</summary>
    public decimal Saat
    {
        get => _saat;
        set => _saat = value <= 0 ? throw new IsKuraliException("İşçilik süresi sıfırdan büyük olmalıdır.") : value;
    }

    public decimal SaatlikUcret
    {
        get => _saatlikUcret;
        set => _saatlikUcret = value < 0 ? throw new IsKuraliException("Saatlik ücret negatif olamaz.") : value;
    }

    public override string KalemTuru => "İşçilik";

    public override decimal ToplamTutar() => Saat * SaatlikUcret;
}
