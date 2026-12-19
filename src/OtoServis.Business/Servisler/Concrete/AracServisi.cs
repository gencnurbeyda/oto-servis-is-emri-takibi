using OtoServis.Business.Guvenlik;
using OtoServis.Business.Servisler.Abstract;
using OtoServis.DataAccess;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Business.Servisler.Concrete;

public class AracServisi(Func<IUnitOfWork>? uowFabrikasi = null) : ServisTabani(uowFabrikasi), IAracServisi
{
    public async Task<List<Arac>> ListeleAsync()
    {
        await using var uow = YeniUow();
        return await uow.Araclar.MusteriyleListeleAsync();
    }

    public async Task<List<Arac>> MusteriAraclariAsync(int musteriId)
    {
        await using var uow = YeniUow();
        return await uow.Araclar.ListeleAsync(a => a.MusteriId == musteriId);
    }

    public async Task<Arac?> PlakaIleBulAsync(string plaka)
    {
        await using var uow = YeniUow();
        return await uow.Araclar.PlakaIleGetirAsync(plaka);
    }

    public async Task KaydetAsync(Arac arac)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici, PersonelRolu.ServisDanismani);

        await using var uow = YeniUow();

        if (!await uow.Musteriler.VarMiAsync(m => m.Id == arac.MusteriId))
            throw new IsKuraliException("Lütfen aracın sahibi olan müşteriyi seçin.");

        if (await uow.Araclar.VarMiAsync(a => a.Plaka == arac.Plaka && a.Id != arac.Id))
            throw new IsKuraliException($"{arac.Plaka} plakalı bir araç zaten kayıtlı.");

        if (arac.SasiNo is not null &&
            await uow.Araclar.VarMiAsync(a => a.SasiNo == arac.SasiNo && a.Id != arac.Id))
            throw new IsKuraliException("Bu şasi numarasıyla kayıtlı başka bir araç var.");

        if (arac.Id == 0)
        {
            // Formdan gelen nesnede müşteri nesnesi de dolu olabilir. Onu boşaltıyoruz ki
            // EF, var olan müşteriyi "yeni kayıt" sanıp tekrar eklemeye çalışmasın. MusteriId yeterli.
            arac.Musteri = null!;
            await uow.Araclar.EkleAsync(arac);
        }
        else
        {
            // Kilometre geri alınamaz kuralı, veritabanındaki son değere göre kontrol edilir.
            if (await uow.Araclar.VarMiAsync(a => a.Id == arac.Id && a.Kilometre > arac.Kilometre))
                throw new IsKuraliException("Aracın kilometresi kayıtlı değerden düşük olamaz.");
            uow.Araclar.Guncelle(arac);
        }

        await uow.KaydetAsync();
    }

    public async Task SilAsync(int id)
    {
        Oturum.YetkiKontrol(PersonelRolu.Yonetici, PersonelRolu.ServisDanismani);

        await using var uow = YeniUow();
        var arac = await uow.Araclar.GetirAsync(id)
                   ?? throw new IsKuraliException("Araç bulunamadı.");

        if (await uow.IsEmirleri.VarMiAsync(i => i.AracId == id))
            throw new IsKuraliException("Bu aracın servis geçmişi (iş emirleri) var; geçmiş kayıtlar korunmak için silinemez.");

        uow.Araclar.Sil(arac);
        await uow.KaydetAsync();
    }
}
