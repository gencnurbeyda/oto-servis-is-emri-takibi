using OtoServis.Business.Guvenlik;
using OtoServis.Business.Servisler.Abstract;
using OtoServis.DataAccess;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Business.Servisler.Concrete;

/// <summary>Personel yönetimi. Listeleme dışındaki tüm işlemler yalnızca YÖNETİCİ tarafından yapılabilir.</summary>
public class PersonelServisi(Func<IUnitOfWork>? uowFabrikasi = null) : ServisTabani(uowFabrikasi), IPersonelServisi
{
    public async Task<List<Personel>> ListeleAsync(bool sadeceAktifler = false)
    {
        await using var uow = YeniUow();
        var liste = sadeceAktifler
            ? await uow.Personeller.ListeleAsync(p => p.AktifMi)
            : await uow.Personeller.ListeleAsync();
        return liste.OrderBy(p => p.Rol).ThenBy(p => p.Ad).ToList();
    }

    public async Task<List<Personel>> UstalarAsync()
    {
        await using var uow = YeniUow();
        return await uow.Personeller.RoleGoreListeleAsync(PersonelRolu.Usta);
    }

    /// <summary>Aracı kabul edebilecek kişiler: servis danışmanları ve yöneticiler.</summary>
    public async Task<List<Personel>> DanismanlarAsync()
    {
        await using var uow = YeniUow();
        var liste = await uow.Personeller.ListeleAsync(p =>
            p.AktifMi && (p.Rol == PersonelRolu.ServisDanismani || p.Rol == PersonelRolu.Yonetici));
        return liste.OrderBy(p => p.Ad).ToList();
    }

    public async Task EkleAsync(Personel personel, string sifre)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici);

        await using var uow = YeniUow();
        await KullaniciAdiBenzersizMi(uow, personel);

        personel.SifreHash = SifreHasher.Hashle(sifre);
        personel.AktifMi = true;
        await uow.Personeller.EkleAsync(personel);
        await uow.KaydetAsync();
    }

    /// <summary>
    /// Burada formdan gelen nesne doğrudan kaydedilmez: veritabanındaki kayıt okunur ve yalnızca
    /// düzenlenebilir alanlar kopyalanır. Böylece şifre hash'i formdan yanlışlıkla ezilemez.
    /// </summary>
    public async Task GuncelleAsync(Personel personel)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici);

        if (personel.Id == Oturum.Kullanici.Id && personel.Rol != PersonelRolu.Yonetici)
            throw new IsKuraliException("Kendi yönetici yetkinizi kaldıramazsınız.");

        await using var uow = YeniUow();
        await KullaniciAdiBenzersizMi(uow, personel);

        var kayit = await uow.Personeller.GetirAsync(personel.Id)
                    ?? throw new IsKuraliException("Personel bulunamadı.");

        kayit.Ad = personel.Ad;
        kayit.Soyad = personel.Soyad;
        kayit.Telefon = personel.Telefon;
        kayit.Eposta = personel.Eposta;
        kayit.KullaniciAdi = personel.KullaniciAdi;
        kayit.Rol = personel.Rol;
        kayit.UzmanlikAlani = personel.UzmanlikAlani;
        kayit.SaatlikUcret = personel.SaatlikUcret;

        await uow.KaydetAsync();
    }

    public async Task SifreSifirlaAsync(int personelId, string yeniSifre)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici);

        await using var uow = YeniUow();
        var kayit = await uow.Personeller.GetirAsync(personelId)
                    ?? throw new IsKuraliException("Personel bulunamadı.");

        kayit.SifreHash = SifreHasher.Hashle(yeniSifre);
        await uow.KaydetAsync();
    }

    /// <summary>Personel silinmez; pasife alınır. Böylece geçmiş iş emirlerindeki adı kaybolmaz.</summary>
    public async Task AktiflikDegistirAsync(int personelId, bool aktif)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici);

        if (!aktif && personelId == Oturum.Kullanici.Id)
            throw new IsKuraliException("Kendi hesabınızı pasife alamazsınız.");

        await using var uow = YeniUow();
        var kayit = await uow.Personeller.GetirAsync(personelId)
                    ?? throw new IsKuraliException("Personel bulunamadı.");

        kayit.AktifMi = aktif;
        await uow.KaydetAsync();
    }

    private static async Task KullaniciAdiBenzersizMi(IUnitOfWork uow, Personel personel)
    {
        if (await uow.Personeller.VarMiAsync(p => p.KullaniciAdi == personel.KullaniciAdi && p.Id != personel.Id))
            throw new IsKuraliException($"'{personel.KullaniciAdi}' kullanıcı adı başka bir personel tarafından kullanılıyor.");
    }
}
