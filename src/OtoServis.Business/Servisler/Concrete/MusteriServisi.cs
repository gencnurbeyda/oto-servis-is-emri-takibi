using OtoServis.Business.Guvenlik;
using OtoServis.Business.Servisler.Abstract;
using OtoServis.DataAccess;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Business.Servisler.Concrete;

public class MusteriServisi(Func<IUnitOfWork>? uowFabrikasi = null) : ServisTabani(uowFabrikasi), IMusteriServisi
{
    public async Task<List<Musteri>> ListeleAsync()
    {
        await using var uow = YeniUow();
        return await uow.Musteriler.AraclariylaListeleAsync();
    }

    public async Task<Musteri?> GetirAsync(int id)
    {
        await using var uow = YeniUow();
        return await uow.Musteriler.GetirAsync(id);
    }

    /// <summary>Id = 0 ise yeni kayıt, değilse güncelleme yapılır.</summary>
    public async Task KaydetAsync(Musteri musteri)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici, PersonelRolu.ServisDanismani);
        Dogrula(musteri);

        await using var uow = YeniUow();

        if (await uow.Musteriler.VarMiAsync(m => m.Telefon == musteri.Telefon && m.Id != musteri.Id))
            throw new IsKuraliException("Bu telefon numarasıyla kayıtlı başka bir müşteri var.");

        if (musteri.Id == 0)
            await uow.Musteriler.EkleAsync(musteri);
        else
            uow.Musteriler.Guncelle(musteri);

        await uow.KaydetAsync();
    }

    public async Task SilAsync(int id)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici, PersonelRolu.ServisDanismani);

        await using var uow = YeniUow();
        var musteri = await uow.Musteriler.GetirAsync(id)
                      ?? throw new IsKuraliException("Müşteri bulunamadı.");

        if (await uow.Araclar.VarMiAsync(a => a.MusteriId == id))
            throw new IsKuraliException("Bu müşteriye kayıtlı araçlar var. Önce araçları silin veya başka müşteriye aktarın.");

        uow.Musteriler.Sil(musteri);
        await uow.KaydetAsync();
    }

    /// <summary>Tek bir alanla değil, alanların BİRBİRİYLE ilişkisiyle ilgili kurallar burada (iş kuralı).</summary>
    private static void Dogrula(Musteri musteri)
    {
        if (musteri.Tip == MusteriTipi.Kurumsal && string.IsNullOrWhiteSpace(musteri.FirmaAdi))
            throw new IsKuraliException("Kurumsal müşteriler için firma adı zorunludur.");

        if (!string.IsNullOrWhiteSpace(musteri.VergiNo))
        {
            var no = musteri.VergiNo.Trim();
            // Vergi no 10 hane, TC kimlik no 11 hane olur.
            if (!no.All(char.IsDigit) || no.Length is not (10 or 11))
                throw new IsKuraliException("Vergi / TC kimlik numarası 10 veya 11 haneli olmalı ve yalnızca rakam içermelidir.");
            musteri.VergiNo = no;
        }

        if (musteri.Tip == MusteriTipi.Bireysel)
            musteri.FirmaAdi = null;
    }
}
