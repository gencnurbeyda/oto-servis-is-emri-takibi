using System.Security.Cryptography;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Business.Guvenlik;

/// <summary>
/// Şifreleri GÜVENLİ biçimde saklamak için özetleme (hash) sınıfı.
///
/// Neden şifrenin kendisini saklamıyoruz?
///   Veritabanı ele geçirilse bile kimse şifreleri okuyamasın diye.
///   Hash tek yönlüdür: şifreden hash üretilir, hash'ten şifre geri ÇÖZÜLEMEZ.
///
/// Kullanılan yöntem: PBKDF2 (SHA-256, 100.000 tekrar) + rastgele "tuz" (salt).
///   - Tuz: Her kullanıcıya özel rastgele bayt dizisi. Aynı şifreyi kullanan iki kişinin
///     hash'i bile farklı çıkar; hazır "hash tabloları" ile kırılamaz.
///   - 100.000 tekrar: Kaba kuvvet (deneme-yanılma) saldırısını çok yavaşlatır.
///
/// Saklanan biçim:  PBKDF2$100000$&lt;tuz-base64&gt;$&lt;hash-base64&gt;
/// "static" sınıf: Nesnesi oluşturulmaz, durumu yoktur; sadece yardımcı metotlar içerir.
/// </summary>
public static class SifreHasher
{
    private const string Onek = "PBKDF2";
    private const int TuzUzunlugu = 16;      // 128 bit
    private const int HashUzunlugu = 32;     // 256 bit
    private const int TekrarSayisi = 100_000;
    private static readonly HashAlgorithmName Algoritma = HashAlgorithmName.SHA256;

    public const int EnAzUzunluk = 6;

    /// <summary>Şifreden saklanacak hash metnini üretir.</summary>
    public static string Hashle(string sifre)
    {
        KuralKontrolEt(sifre);

        byte[] tuz = RandomNumberGenerator.GetBytes(TuzUzunlugu);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, TekrarSayisi, Algoritma, HashUzunlugu);

        return $"{Onek}${TekrarSayisi}${Convert.ToBase64String(tuz)}${Convert.ToBase64String(hash)}";
    }

    /// <summary>
    /// Girilen şifre, saklanan hash ile eşleşiyor mu?
    /// Aynı tuz ve tekrar sayısıyla yeniden hash üretilip karşılaştırılır.
    /// </summary>
    public static bool Dogrula(string sifre, string saklananHash)
    {
        if (string.IsNullOrEmpty(sifre) || string.IsNullOrEmpty(saklananHash))
            return false;

        var parcalar = saklananHash.Split('$');
        if (parcalar.Length != 4 || parcalar[0] != Onek || !int.TryParse(parcalar[1], out int tekrar))
            return false;

        try
        {
            byte[] tuz = Convert.FromBase64String(parcalar[2]);
            byte[] beklenen = Convert.FromBase64String(parcalar[3]);
            byte[] hesaplanan = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, tekrar, Algoritma, beklenen.Length);

            // FixedTimeEquals: Karşılaştırma süresi, baytların ne kadarının eştiğine göre DEĞİŞMEZ.
            // Böylece saldırgan, cevap süresini ölçerek hash hakkında ipucu toplayamaz (timing attack).
            return CryptographicOperations.FixedTimeEquals(hesaplanan, beklenen);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    /// <summary>Şifre politikası: en az 6 karakter, en az bir harf ve bir rakam.</summary>
    public static void KuralKontrolEt(string? sifre)
    {
        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < EnAzUzunluk)
            throw new IsKuraliException($"Şifre en az {EnAzUzunluk} karakter olmalıdır.");
        if (!sifre.Any(char.IsLetter) || !sifre.Any(char.IsDigit))
            throw new IsKuraliException("Şifre en az bir harf ve bir rakam içermelidir.");
    }
}
