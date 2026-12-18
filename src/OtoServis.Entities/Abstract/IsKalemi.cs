using OtoServis.Entities.Concrete;
using OtoServis.Entities.Exceptions;
using OtoServis.Entities.Interfaces;

namespace OtoServis.Entities.Abstract;

/// <summary>
/// Bir iş emrine eklenen ücretli kalem. İki türü vardır:
///   - ParcaKalemi   : takılan yedek parça (miktar × birim fiyat)
///   - IscilikKalemi : ustanın harcadığı emek (saat × saatlik ücret)
/// Tutar hesabı her türde FARKLIDIR; bu yüzden ToplamTutar() soyut bırakılır ve
/// her alt sınıf kendi hesabını "override" ile yazar. Bu, çok biçimliliğin (polymorphism) ta kendisidir.
/// </summary>
public abstract class IsKalemi : BaseEntity, ITutarHesaplanabilir
{
    private string _aciklama = string.Empty;

    public int IsEmriId { get; set; }
    public IsEmri IsEmri { get; set; } = null!;

    public string Aciklama
    {
        get => _aciklama;
        set => _aciklama = string.IsNullOrWhiteSpace(value)
            ? throw new IsKuraliException("Kalem açıklaması boş bırakılamaz.")
            : value.Trim();
    }

    /// <summary>Arayüzde gösterilecek tür adı ("Parça" / "İşçilik").</summary>
    public abstract string KalemTuru { get; }

    /// <summary>Her alt sınıf kendi tutar hesabını yapar.</summary>
    public abstract decimal ToplamTutar();
}
