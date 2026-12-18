using OtoServis.Entities.Abstract;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Entities.Concrete;

/// <summary>
/// Servis çalışanı (Yönetici, Servis Danışmanı veya Usta). Sisteme giriş yapan kişidir.
/// Kisi sınıfından kalıtım alır.
/// </summary>
public class Personel : Kisi
{
    private string _kullaniciAdi = string.Empty;
    private decimal _saatlikUcret;

    public string KullaniciAdi
    {
        get => _kullaniciAdi;
        set => _kullaniciAdi = MetinDogrula(value, "Kullanıcı adı", 30).ToLowerInvariant();
    }

    /// <summary>
    /// Şifrenin kendisi DEĞİL, özetlenmiş (hash) hâli saklanır.
    /// Hash üretimi Business katmanındaki şifreleme servisinde yapılır.
    /// </summary>
    public string SifreHash { get; set; } = string.Empty;

    public PersonelRolu Rol { get; set; } = PersonelRolu.Usta;

    /// <summary>Ustalar için uzmanlık alanı (Motor, Elektrik, Kaporta...).</summary>
    public string? UzmanlikAlani { get; set; }

    /// <summary>İşçilik ücreti hesabında kullanılır. Negatif olamaz.</summary>
    public decimal SaatlikUcret
    {
        get => _saatlikUcret;
        set => _saatlikUcret = value < 0
            ? throw new IsKuraliException("Saatlik ücret negatif olamaz.")
            : value;
    }

    /// <summary>İşten ayrılan personel silinmez, pasife alınır (geçmiş kayıtlar bozulmasın diye).</summary>
    public bool AktifMi { get; set; } = true;

    /// <summary>Çok biçimlilik: aynı property, nesnenin rolüne göre farklı sonuç verir.</summary>
    public override string KisiTuru => Rol switch
    {
        PersonelRolu.Yonetici => "Yönetici",
        PersonelRolu.ServisDanismani => "Servis Danışmanı",
        _ => "Usta"
    };
}
