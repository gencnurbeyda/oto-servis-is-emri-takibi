using OtoServis.Business.Guvenlik;
using OtoServis.Business.Servisler.Abstract;
using OtoServis.DataAccess;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Business.Servisler.Concrete;

/// <summary>Giriş, çıkış, ilk kurulum ve şifre işlemleri.</summary>
public class KimlikServisi(Func<IUnitOfWork>? uowFabrikasi = null) : ServisTabani(uowFabrikasi), IKimlikServisi
{
    // Güvenlik: "Kullanıcı bulunamadı" ile "şifre yanlış" ayrımı YAPILMAZ.
    // Ayrı mesajlar, saldırgana hangi kullanıcı adlarının var olduğunu söylerdi.
    private const string HataliGirisMesaji = "Kullanıcı adı veya şifre hatalı.";

    public async Task<bool> IlkKurulumGerekliMiAsync()
    {
        await using var uow = YeniUow();
        return await uow.Personeller.SayAsync() == 0;
    }

    public async Task<Personel> IlkYoneticiyiOlusturAsync(Personel yonetici, string sifre)
    {
        await using var uow = YeniUow();
        if (await uow.Personeller.SayAsync() > 0)
            throw new IsKuraliException("İlk kurulum zaten yapılmış. Yeni personeli yönetici ekleyebilir.");

        yonetici.Rol = PersonelRolu.Yonetici;
        yonetici.AktifMi = true;
        yonetici.SifreHash = SifreHasher.Hashle(sifre);

        await uow.Personeller.EkleAsync(yonetici);
        await uow.KaydetAsync();
        return yonetici;
    }

    public async Task<Personel> GirisYapAsync(string kullaniciAdi, string sifre)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrEmpty(sifre))
            throw new IsKuraliException("Kullanıcı adı ve şifre giriniz.");

        await using var uow = YeniUow();
        var personel = await uow.Personeller.KullaniciAdiIleGetirAsync(kullaniciAdi);

        if (personel is null || !SifreHasher.Dogrula(sifre, personel.SifreHash))
            throw new IsKuraliException(HataliGirisMesaji);

        // Pasif hesap kontrolü şifre doğrulandıktan SONRA yapılır (yine bilgi sızdırmamak için).
        if (!personel.AktifMi)
            throw new IsKuraliException("Hesabınız pasif durumdadır. Lütfen yöneticinize başvurun.");

        Oturum.Baslat(personel);
        return personel;
    }

    public void CikisYap() => Oturum.Bitir();

    public async Task SifreDegistirAsync(string eskiSifre, string yeniSifre)
    {
        var aktif = Oturum.Kullanici;

        await using var uow = YeniUow();
        var personel = await uow.Personeller.GetirAsync(aktif.Id)
                       ?? throw new IsKuraliException("Kullanıcı bulunamadı.");

        if (!SifreHasher.Dogrula(eskiSifre, personel.SifreHash))
            throw new IsKuraliException("Mevcut şifrenizi yanlış girdiniz.");
        if (eskiSifre == yeniSifre)
            throw new IsKuraliException("Yeni şifre eskisiyle aynı olamaz.");

        personel.SifreHash = SifreHasher.Hashle(yeniSifre);
        await uow.KaydetAsync();

        aktif.SifreHash = personel.SifreHash; // Oturumdaki nesne de güncel kalsın.
    }
}
