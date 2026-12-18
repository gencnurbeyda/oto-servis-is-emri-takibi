using OtoServis.Entities.Abstract;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Entities.Concrete;

/// <summary>Yedek parça kategorisi (Fren, Motor, Elektrik, Filtre...).</summary>
public class ParcaKategori : BaseEntity
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = string.IsNullOrWhiteSpace(value)
            ? throw new IsKuraliException("Kategori adı boş bırakılamaz.")
            : value.Trim();
    }

    public string? Aciklama { get; set; }

    public ICollection<Parca> Parcalar { get; set; } = new List<Parca>();

    public override string ToString() => Ad;
}
