using DevExpress.Data;
using DevExpress.Utils;
using OtoServis.Entities.Concrete;
using OtoServis.UI.Altyapi;
using OtoServis.UI.Formlar;

namespace OtoServis.UI.Moduller;

/// <summary>Araçlar ekranı: Plaka, marka/model, kilometre ve araç sahibi.</summary>
public sealed class AracModulu : KayitListesiModulu<Arac>
{
    // Araç formundaki "araç sahibi" listesi için müşteriler de yüklenir.
    private List<Musteri> _musteriler = [];

    public override string Baslik => "Araçlar";

    public AracModulu()
    {
        Gorunum.Sutun(nameof(Arac.Plaka), "Plaka", genislik: 90);
        Gorunum.Sutun(nameof(Arac.Marka), "Marka", genislik: 90);
        Gorunum.Sutun(nameof(Arac.Model), "Model", genislik: 90);
        Gorunum.Sutun(nameof(Arac.ModelYili), "Yıl", genislik: 50, hizalama: HorzAlignment.Center);
        Gorunum.Sutun(nameof(Arac.YakitTipi), "Yakıt", genislik: 70);
        Gorunum.Sutun(nameof(Arac.Kilometre), "Kilometre", "N0", 80, HorzAlignment.Far);
        // Noktalı alan adı: Aracın Musteri nesnesinin GorunenAd özelliği (ilişkili tablo).
        Gorunum.Sutun("Musteri.GorunenAd", "Araç Sahibi");
        Gorunum.Sutun("Musteri.Telefon", "Telefon", genislik: 110);
        Gorunum.Columns[nameof(Arac.Plaka)].SortOrder = ColumnSortOrder.Ascending;
    }

    protected override async Task<List<Arac>> VerileriGetirAsync()
    {
        _musteriler = await Servisler.Musteri.ListeleAsync();
        return await Servisler.Arac.ListeleAsync();
    }

    protected override bool DuzenlemeFormunuAc(Arac? kayit)
    {
        if (_musteriler.Count == 0)
        {
            Mesaj.Uyari("Araç eklemeden önce en az bir müşteri kaydetmelisiniz.");
            return false;
        }

        using var form = new AracDuzenleFormu(kayit, _musteriler);
        return form.ShowDialog(FindForm()) == DialogResult.OK;
    }

    protected override Task KaydiSilAsync(Arac kayit) => Servisler.Arac.SilAsync(kayit.Id);

    protected override string KayitTanimi(Arac kayit) => $"{kayit.Plaka} plakalı araç ({kayit.Marka} {kayit.Model})";
}
