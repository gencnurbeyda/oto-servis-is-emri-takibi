using OtoServis.Entities.Exceptions;

namespace OtoServis.Entities.Abstract;

/// <summary>
/// Müşteri ve Personel'in ortak özelliklerini (ad, soyad, telefon, e-posta) taşıyan soyut sınıf.
/// Özellikler "kapsülleme" ile korunur: geçersiz bir değer atanmaya çalışılırsa istisna fırlatılır.
/// </summary>
public abstract class Kisi : BaseEntity
{
    // Arka alanlar (backing field). Veri doğrudan bu alanlarda tutulur;
    // dışarıdan yalnızca doğrulama yapan property'ler üzerinden erişilir.
    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string _telefon = string.Empty;
    private string? _eposta;

    public string Ad
    {
        get => _ad;
        set => _ad = MetinDogrula(value, "Ad", 50);
    }

    public string Soyad
    {
        get => _soyad;
        set => _soyad = MetinDogrula(value, "Soyad", 50);
    }

    /// <summary>Yalnızca rakamlar saklanır, 0 ile başlayan 11 haneli formata çevrilir (05xx...).</summary>
    public string Telefon
    {
        get => _telefon;
        set
        {
            var rakamlar = new string((value ?? string.Empty).Where(char.IsDigit).ToArray());
            if (rakamlar.Length == 10 && rakamlar.StartsWith('5'))
                rakamlar = "0" + rakamlar;

            if (rakamlar.Length != 11 || !rakamlar.StartsWith('0'))
                throw new IsKuraliException("Telefon numarası 05XX XXX XX XX formatında olmalıdır.");

            _telefon = rakamlar;
        }
    }

    /// <summary>İsteğe bağlı alan; girilirse geçerli bir e-posta olmalıdır.</summary>
    public string? Eposta
    {
        get => _eposta;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _eposta = null;
                return;
            }

            var temiz = value.Trim();
            var atIndex = temiz.IndexOf('@');
            if (atIndex <= 0 || temiz.LastIndexOf('.') < atIndex)
                throw new IsKuraliException("Geçerli bir e-posta adresi giriniz.");

            _eposta = temiz.ToLowerInvariant();
        }
    }

    /// <summary>Hesaplanan (veritabanında tutulmayan) özellik.</summary>
    public string AdSoyad => $"{Ad} {Soyad}";

    /// <summary>
    /// Her alt sınıf kendi türünü kendisi söyler (çok biçimlilik / polymorphism).
    /// Müşteri "Müşteri", personel ise rolüne göre "Usta", "Yönetici" vb. döndürür.
    /// </summary>
    public abstract string KisiTuru { get; }

    public override string ToString() => AdSoyad;

    /// <summary>Ortak metin doğrulama metodu. "protected": yalnızca bu sınıf ve alt sınıflar kullanabilir.</summary>
    protected static string MetinDogrula(string? deger, string alanAdi, int maksimumUzunluk)
    {
        if (string.IsNullOrWhiteSpace(deger))
            throw new IsKuraliException($"{alanAdi} boş bırakılamaz.");

        var temiz = deger.Trim();
        if (temiz.Length > maksimumUzunluk)
            throw new IsKuraliException($"{alanAdi} en fazla {maksimumUzunluk} karakter olabilir.");

        return temiz;
    }
}
