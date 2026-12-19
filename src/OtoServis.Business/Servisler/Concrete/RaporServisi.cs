using System.Globalization;
using OtoServis.Business.Modeller;
using OtoServis.Business.Servisler.Abstract;
using OtoServis.Business.Yardimcilar;
using OtoServis.DataAccess;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;

namespace OtoServis.Business.Servisler.Concrete;

/// <summary>
/// Gösterge paneli (dashboard) için özet istatistikleri hesaplar.
/// Hesaplamalar LINQ ile bellekte yapılır: GroupBy (gruplama), Sum (toplama), Count (sayma)...
/// </summary>
public class RaporServisi(Func<IUnitOfWork>? uowFabrikasi = null) : ServisTabani(uowFabrikasi), IRaporServisi
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public async Task<PanoOzeti> PanoOzetiGetirAsync()
    {
        await using var uow = YeniUow();

        var isEmirleri = await uow.IsEmirleri.DetayliListeleAsync();
        var musteriSayisi = await uow.Musteriler.SayAsync();
        var aracSayisi = await uow.Araclar.SayAsync();
        var kritikStok = await uow.Parcalar.SayAsync(p => p.StokMiktari <= p.KritikStokSeviyesi);

        var bugun = DateTime.Today;
        var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);

        var teslimEdilenler = isEmirleri.Where(i => i.Durum == IsEmriDurumu.TeslimEdildi && i.TeslimTarihi.HasValue).ToList();
        var buAyTeslim = teslimEdilenler.Where(i => i.TeslimTarihi >= ayBasi).ToList();

        // Durumlara göre dağılım (pasta grafik için). Enum sırasını korumak için Enum.GetValues kullanılır.
        var dagilim = Enum.GetValues<IsEmriDurumu>()
            .Select(d => new DurumDagilimi(d.GorunenAd(), isEmirleri.Count(i => i.Durum == d)))
            .Where(d => d.Sayi > 0)
            .ToList();

        // Son 6 ayın cirosu (sütun grafik için). Ciro = teslim edilen işlerin KDV hariç tutarı.
        var aylik = Enumerable.Range(0, 6)
            .Select(geri => ayBasi.AddMonths(-5 + geri))
            .Select(ay =>
            {
                var oAy = teslimEdilenler.Where(i => i.TeslimTarihi >= ay && i.TeslimTarihi < ay.AddMonths(1)).ToList();
                return new AylikCiro(ay.ToString("MMM yyyy", Tr),
                                     oAy.Sum(i => i.ParcaToplami),
                                     oAy.Sum(i => i.IscilikToplami));
            })
            .ToList();

        // Ustaların tamamladığı işler.
        var ustalar = teslimEdilenler
            .Where(i => i.Usta is not null)
            .GroupBy(i => i.Usta!.AdSoyad)
            .Select(g => new UstaPerformansi(
                g.Key,
                g.Count(),
                g.SelectMany(i => i.Kalemler).OfType<IscilikKalemi>().Sum(k => k.Saat),
                g.Sum(i => i.IscilikToplami)))
            .OrderByDescending(u => u.TamamlananIs)
            .ToList();

        return new PanoOzeti(
            AcikIsEmriSayisi: isEmirleri.Count(i => i.DuzenlenebilirMi),
            BugunAcilanSayisi: isEmirleri.Count(i => i.AcilisTarihi.Date == bugun),
            TeslimeHazirSayisi: isEmirleri.Count(i => i.Durum == IsEmriDurumu.Hazir),
            BuAyTeslimEdilenSayisi: buAyTeslim.Count,
            BuAyCiro: buAyTeslim.Sum(i => i.GenelToplam),
            MusteriSayisi: musteriSayisi,
            AracSayisi: aracSayisi,
            KritikStokSayisi: kritikStok,
            DurumDagilimi: dagilim,
            AylikCirolar: aylik,
            UstaPerformanslari: ustalar);
    }
}
