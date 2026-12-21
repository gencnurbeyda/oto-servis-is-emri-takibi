using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using OtoServis.Business.Guvenlik;
using OtoServis.Entities.Concrete;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Parça kategorilerini (Fren, Motor, Filtre...) yöneten küçük pencere.
/// Ekleme/düzenleme için ayrı form yerine DevExpress'in hazır XtraInputBox'ı kullanılır
/// (tek alanlı kayıt için ayrı pencere tasarlamak gereksiz olurdu).
/// </summary>
public sealed class KategoriYonetimFormu : XtraForm
{
    private readonly GridView _gorunum;

    public KategoriYonetimFormu()
    {
        Text = "Parça Kategorileri";
        Size = new Size(460, 440);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = ShowInTaskbar = false;
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kategori);

        var (izgara, gorunum) = Izgara.Olustur();
        _gorunum = gorunum;
        _gorunum.Sutun(nameof(ParcaKategori.Ad), "Kategori");
        _gorunum.Sutun(nameof(ParcaKategori.Aciklama), "Açıklama");
        _gorunum.DoubleClick += async (_, _) => await DuzenleAsync();

        var cubuk = new PanelControl { Dock = DockStyle.Top, Height = 46, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        cubuk.Controls.Add(Dugme("Ekle", Ikonlar.Ekle, 8, EkleAsync));
        cubuk.Controls.Add(Dugme("Düzenle", Ikonlar.Duzenle, 116, DuzenleAsync));
        if (Oturum.YoneticiMi)
            cubuk.Controls.Add(Dugme("Sil", Ikonlar.Sil, 224, SilAsync));

        Controls.Add(izgara);
        Controls.Add(cubuk);
        Shown += async (_, _) => await YenileAsync();
    }

    private ParcaKategori? Secili => _gorunum.GetFocusedRow() as ParcaKategori;

    private async Task YenileAsync()
    {
        try { _gorunum.GridControl.DataSource = await Servisler.Parca.KategorilerAsync(); }
        catch (Exception ex) { Mesaj.Hata(ex); }
    }

    private Task EkleAsync() => KaydetAsync(new ParcaKategori());

    private Task DuzenleAsync() => Secili is { } k ? KaydetAsync(k) : Task.CompletedTask;

    private async Task KaydetAsync(ParcaKategori kategori)
    {
        var ad = XtraInputBox.Show("Kategori adı:", kategori.Id == 0 ? "Yeni Kategori" : "Kategori Düzenle",
                                   kategori.Id == 0 ? string.Empty : kategori.Ad);
        if (string.IsNullOrWhiteSpace(ad)) return; // Vazgeç ya da boş

        try
        {
            // Formdaki nesneyi bozmamak için yeni nesne gönderilir.
            await Servisler.Parca.KategoriKaydetAsync(new ParcaKategori
            {
                Id = kategori.Id,
                OlusturmaTarihi = kategori.Id == 0 ? DateTime.Now : kategori.OlusturmaTarihi,
                Ad = ad,
                Aciklama = kategori.Aciklama
            });
        }
        catch (Exception ex) { Mesaj.Hata(ex); }
        await YenileAsync();
    }

    private async Task SilAsync()
    {
        if (Secili is not { } kategori) return;
        if (!Mesaj.Onay($"\"{kategori.Ad}\" kategorisi silinsin mi?", "Silme Onayı")) return;

        try { await Servisler.Parca.KategoriSilAsync(kategori.Id); }
        catch (Exception ex) { Mesaj.Hata(ex); }
        await YenileAsync();
    }

    private static SimpleButton Dugme(string metin, string ikon, int x, Func<Task> islem)
    {
        var dugme = new SimpleButton { Text = metin, Location = new Point(x, 8), Size = new Size(100, 30) };
        dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
        dugme.ImageOptions.SvgImageSize = new Size(16, 16);
        dugme.Click += async (_, _) => await islem();
        return dugme;
    }
}
