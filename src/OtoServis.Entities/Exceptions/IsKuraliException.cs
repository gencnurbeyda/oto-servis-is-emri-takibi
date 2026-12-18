namespace OtoServis.Entities.Exceptions;

/// <summary>
/// Bir iş kuralı ihlal edildiğinde fırlatılan özel istisna sınıfı.
/// Örn: "Plaka boş olamaz", "Teslim edilmiş iş emrine kalem eklenemez".
/// Arayüz bu istisnayı yakalayıp kullanıcıya anlamlı bir uyarı gösterir.
/// </summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj) : base(mesaj) { }

    public IsKuraliException(string mesaj, Exception icIstisna) : base(mesaj, icIstisna) { }
}
