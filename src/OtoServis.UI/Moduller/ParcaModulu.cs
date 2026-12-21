using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using OtoServis.Business.Guvenlik;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.UI.Altyapi;
using OtoServis.UI.Formlar;

namespace OtoServis.UI.Moduller;

/// <summary>
/// Parça ve Stok ekranı.
///  - Herkes listeyi görebilir (usta hangi parçanın stokta olduğunu bilmeli).
///  - Yönetici ve servis danışmanı parça ekler/düzenler, stok girişi yapar, kategorileri yönetir.
///  - Yalnızca yönetici parça silebilir.
/// Kritik stoktaki parçalar "⚠ Kritik" yazısı ve kırmızı renkle işaretlenir (renk tek başına bilgi taşımaz).
/// </summary>
public sealed class ParcaModulu : KayitListesiModulu<Parca>
{
    private const string DurumAlani = "StokDurumu";
    private List<ParcaKategori> _kategoriler = [];

    public override string Baslik => "Parça ve Stok";

    protected override bool DegisiklikYapabilir =>
        Oturum.AktifKullanici?.Rol is PersonelRolu.Yonetici or PersonelRolu.ServisDanismani;

    protected override bool SilebilirMi => Oturum.YoneticiMi;

    public ParcaModulu()
    {
        Gorunum.Sutun(nameof(Parca.StokKodu), "Stok Kodu", genislik: 90);
        Gorunum.Sutun(nameof(Parca.Ad), "Parça Adı");
        Gorunum.Sutun(nameof(Parca.Marka), "Marka", genislik: 80);
        Gorunum.Sutun("Kategori.Ad", "Kategori", genislik: 90);
        Gorunum.Sutun(nameof(Parca.AlisFiyati), "Alış", "c2", 80, HorzAlignment.Far);
        Gorunum.Sutun(nameof(Parca.SatisFiyati), "Satış", "c2", 80, HorzAlignment.Far);
        Gorunum.Sutun(nameof(Parca.StokMiktari), "Stok", "N0", 55, HorzAlignment.Far);
        Gorunum.Sutun(nameof(Parca.KritikStokSeviyesi), "Kritik Sev.", "N0", 70, HorzAlignment.Far);

        // Hesaplanan durum sütunu: ikon/yazı + renk birlikte (renk körü kullanıcılar için).
        var durum = Gorunum.Sutun(DurumAlani, "Durum", genislik: 90);
        durum.UnboundDataType = typeof(string);
        Gorunum.CustomUnboundColumnData += (_, e) =>
        {
            if (e.Column.FieldName == DurumAlani && e.IsGetData && e.Row is Parca p)
                e.Value = p.KritikStoktaMi ? "⚠ Kritik" : "✓ Yeterli";
        };
        Gorunum.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName is not (DurumAlani or nameof(Parca.StokMiktari))) return;
            if (Gorunum.GetRow(e.RowHandle) is Parca { KritikStoktaMi: true })
            {
                e.Appearance.ForeColor = Color.FromArgb(0xC6, 0x28, 0x28);
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
        };

        Gorunum.Columns[nameof(Parca.Ad)].SortOrder = ColumnSortOrder.Ascending;

        if (DegisiklikYapabilir)
        {
            AracCubugunaDugmeEkle("Stok Girişi", Ikonlar.StokGiris, StokGirisiAsync);
            AracCubugunaDugmeEkle("Kategoriler", Ikonlar.Kategori, KategorileriYonetAsync);
        }
    }

    protected override async Task<List<Parca>> VerileriGetirAsync()
    {
        _kategoriler = await Servisler.Parca.KategorilerAsync();
        return await Servisler.Parca.ListeleAsync();
    }

    protected override bool DuzenlemeFormunuAc(Parca? kayit)
    {
        if (_kategoriler.Count == 0)
        {
            Mesaj.Uyari("Parça eklemeden önce en az bir kategori tanımlamalısınız (\"Kategoriler\" düğmesi).");
            return false;
        }

        using var form = new ParcaDuzenleFormu(kayit, _kategoriler);
        return form.ShowDialog(FindForm()) == DialogResult.OK;
    }

    protected override Task KaydiSilAsync(Parca kayit) => Servisler.Parca.SilAsync(kayit.Id);

    protected override string KayitTanimi(Parca kayit) => $"\"{kayit.StokKodu} - {kayit.Ad}\" parçası";

    /// <summary>Seçili parçanın stoğuna ekleme yapar (tedarikçiden mal geldiğinde).</summary>
    private async Task StokGirisiAsync()
    {
        if (SeciliKayit is not { } parca)
        {
            Mesaj.Uyari("Önce listeden bir parça seçin.");
            return;
        }

        var miktarKutusu = new SpinEdit();
        miktarKutusu.Properties.MinValue = 1;
        miktarKutusu.Properties.MaxValue = 100_000;
        miktarKutusu.Properties.IsFloatValue = false;

        var ayarlar = new XtraInputBoxArgs
        {
            Caption = "Stok Girişi",
            Prompt = $"{parca.StokKodu} - {parca.Ad}\nMevcut stok: {parca.StokMiktari}\n\nEklenecek miktar:",
            Editor = miktarKutusu,
            DefaultResponse = 1m
        };

        if (XtraInputBox.Show(ayarlar) is not decimal miktar) return; // Vazgeç

        await GuvenliCalistirAsync(() => Servisler.Parca.StokGirisiAsync(parca.Id, (int)miktar));
        await YenileAsync();
    }

    private async Task KategorileriYonetAsync()
    {
        using var form = new KategoriYonetimFormu();
        form.ShowDialog(FindForm());
        await YenileAsync(); // Kategori adı değiştiyse listede de güncellensin.
    }
}
