using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;

namespace OtoServis.Business.Guvenlik;

/// <summary>
/// Uygulamaya o an giriş yapmış kullanıcıyı tutar.
/// Masaüstü uygulamasında aynı anda tek kullanıcı çalıştığı için "static" yeterlidir:
/// Hangi formdan erişilirse erişilsin aynı bilgi görülür.
///
/// "private set": Kullanıcı bilgisi dışarıdan doğrudan değiştirilemez,
/// yalnızca Baslat() / Bitir() metotlarıyla değişir (kapsülleme).
/// </summary>
public static class Oturum
{
    public static Personel? AktifKullanici { get; private set; }

    public static DateTime? GirisZamani { get; private set; }

    public static bool AcikMi => AktifKullanici is not null;

    /// <summary>Giriş yapmış kullanıcıyı verir; yoksa hata fırlatır.</summary>
    public static Personel Kullanici =>
        AktifKullanici ?? throw new YetkiException("Bu işlem için önce giriş yapmalısınız.");

    public static bool YoneticiMi => AktifKullanici?.Rol == PersonelRolu.Yonetici;

    internal static void Baslat(Personel personel)
    {
        AktifKullanici = personel;
        GirisZamani = DateTime.Now;
    }

    public static void Bitir()
    {
        AktifKullanici = null;
        GirisZamani = null;
    }

    /// <summary>
    /// Kullanıcının rolü izin verilen rollerden biri değilse YetkiException fırlatır.
    /// "params": Metot istenen sayıda rol ile çağrılabilir: YetkiKontrol(Yonetici, ServisDanismani)
    /// </summary>
    public static void YetkiKontrol(params PersonelRolu[] izinliRoller)
    {
        var kullanici = Kullanici;
        if (!izinliRoller.Contains(kullanici.Rol))
            throw new YetkiException($"'{kullanici.KisiTuru}' rolü bu işlemi yapmaya yetkili değil.");
    }
}
