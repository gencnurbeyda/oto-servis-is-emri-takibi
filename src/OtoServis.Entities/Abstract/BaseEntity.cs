namespace OtoServis.Entities.Abstract;

/// <summary>
/// Tüm varlıkların ortak atası. Her tabloda bulunan alanlar (Id, tarih bilgileri)
/// burada BİR KEZ tanımlanır ve kalıtımla tüm sınıflara aktarılır.
/// "abstract" olduğu için tek başına nesnesi oluşturulamaz.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public DateTime? GuncellemeTarihi { get; set; }
}
