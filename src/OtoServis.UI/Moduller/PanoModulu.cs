using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using OtoServis.Business.Guvenlik;
using OtoServis.Business.Modeller;
using OtoServis.Entities.Concrete;
using OtoServis.UI.Altyapi;
using OtoServis.UI.Kontroller;

namespace OtoServis.UI.Moduller;

/// <summary>
/// Gösterge Paneli (Dashboard): Servisin anlık durumunu tek bakışta gösterir.
///
///  ┌──────────────────────── başlık ────────────────────────┐
///  │ [Açık] [Bugün] [Hazır] [Bu ay teslim] [Bu ay ciro] [Kritik stok] │  ← KPI kartları
///  │ İş emri durumları (yatay çubuk)  │  Son 6 ay ciro (yığılmış sütun)  │  ← grafikler
///  │ Usta performansı (tablo)          │  Kritik stoktaki parçalar (tablo) │  ← listeler
///  └────────────────────────────────────────────────────────┘
///
/// Veriler Business katmanındaki RaporServisi'nden hazır özet (PanoOzeti) olarak gelir;
/// bu sınıf yalnızca GÖSTERİR, hesaplama yapmaz (katmanlı mimari).
/// </summary>
public sealed class PanoModulu : ModulTabani
{
    // Doğrulanmış (renk körlüğü testinden geçmiş) kategorik palet: 1. mavi, 2. turuncu.
    private static readonly Color Seri1 = Color.FromArgb(0x25, 0x7d, 0xe0);
    private static readonly Color Seri2 = Color.FromArgb(0xf4, 0x72, 0x30);

    private readonly LabelControl _lblBaslik = new();
    private readonly LabelControl _lblAltBaslik = new();

    private readonly KpiKarti _kartAcik = new("Açık İş Emri");
    private readonly KpiKarti _kartBugun = new("Bugün Açılan");
    private readonly KpiKarti _kartHazir = new("Teslime Hazır");
    private readonly KpiKarti _kartTeslim = new("Bu Ay Teslim Edilen");
    private readonly KpiKarti _kartCiro = new("Bu Ay Ciro (KDV dahil)");
    private readonly KpiKarti _kartKritik = new("Kritik Stok");

    private readonly ChartControl _grafikDurum = new() { Dock = DockStyle.Fill };
    private readonly ChartControl _grafikCiro = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunumUsta;
    private readonly GridView _gorunumKritik;

    public override string Baslik => "Gösterge Paneli";

    public PanoModulu()
    {
        // ---------- Başlık ----------
        _lblBaslik.Text = "Gösterge Paneli";
        _lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
        _lblAltBaslik.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        var baslikPaneli = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.TopDown,
            BackColor = Color.Transparent, Margin = new Padding(6, 0, 6, 6), WrapContents = false
        };
        baslikPaneli.Controls.AddRange([_lblBaslik, _lblAltBaslik]);

        // ---------- KPI kartları (6 eşit sütun) ----------
        var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 6, RowCount = 1, BackColor = Color.Transparent, Margin = new Padding(0) };
        foreach (var kart in new[] { _kartAcik, _kartBugun, _kartHazir, _kartTeslim, _kartCiro, _kartKritik })
        {
            kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 6));
            kartlar.Controls.Add(kart);
        }

        // ---------- Grafikler ----------
        DurumGrafiginiHazirla();
        CiroGrafiginiHazirla();

        // ---------- Tablolar ----------
        var (izgaraUsta, gorunumUsta) = Izgara.Olustur();
        _gorunumUsta = gorunumUsta;
        _gorunumUsta.Sutun(nameof(UstaPerformansi.Usta), "Usta");
        _gorunumUsta.Sutun(nameof(UstaPerformansi.TamamlananIs), "Teslim Edilen İş", "N0", 90, HorzAlignment.Far);
        _gorunumUsta.Sutun(nameof(UstaPerformansi.IscilikSaati), "İşçilik Saati", "N1", 90, HorzAlignment.Far);
        _gorunumUsta.Sutun(nameof(UstaPerformansi.IscilikTutari), "İşçilik Tutarı", "c2", 110, HorzAlignment.Far);

        var (izgaraKritik, gorunumKritik) = Izgara.Olustur();
        _gorunumKritik = gorunumKritik;
        _gorunumKritik.Sutun(nameof(KritikParcaSatiri.StokKodu), "Stok Kodu", genislik: 80);
        _gorunumKritik.Sutun(nameof(KritikParcaSatiri.Ad), "Parça");
        _gorunumKritik.Sutun(nameof(KritikParcaSatiri.Kategori), "Kategori", genislik: 100);
        _gorunumKritik.Sutun(nameof(KritikParcaSatiri.Stok), "Stok", "N0", 60, HorzAlignment.Far);
        _gorunumKritik.Sutun(nameof(KritikParcaSatiri.KritikSeviye), "Kritik Seviye", "N0", 80, HorzAlignment.Far);

        // ---------- Ana yerleşim: 2 sütun, 4 satır ----------
        var yerlesim = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 4, BackColor = Color.Transparent };
        yerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        yerlesim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        yerlesim.RowStyles.Add(new RowStyle(SizeType.Percent, 42));

        yerlesim.Controls.Add(baslikPaneli, 0, 0);
        yerlesim.SetColumnSpan(baslikPaneli, 2);
        yerlesim.Controls.Add(kartlar, 0, 1);
        yerlesim.SetColumnSpan(kartlar, 2);
        yerlesim.Controls.Add(Kutu("İş Emirlerinin Durumlara Göre Dağılımı", _grafikDurum), 0, 2);
        yerlesim.Controls.Add(Kutu("Son 6 Ayın Cirosu (KDV hariç)", _grafikCiro), 1, 2);
        yerlesim.Controls.Add(Kutu("Usta Performansı (teslim edilen işler)", izgaraUsta), 0, 3);
        yerlesim.Controls.Add(Kutu("Kritik Stoktaki Parçalar", izgaraKritik), 1, 3);

        Controls.Add(yerlesim);
    }

    /// <summary>Bir kontrolü başlıklı bir çerçeveye (GroupControl) koyar.</summary>
    private static GroupControl Kutu(string baslik, Control icerik)
    {
        var kutu = new GroupControl { Text = baslik, Dock = DockStyle.Fill, Margin = new Padding(6) };
        kutu.Controls.Add(icerik);
        return kutu;
    }

    /// <summary>Durum dağılımı: Tek seri, yatay çubuk, her çubuğun yanında sayısı yazar.</summary>
    private void DurumGrafiginiHazirla()
    {
        var seri = new Series("İş Emri Sayısı", ViewType.Bar)
        {
            ArgumentDataMember = nameof(DurumDagilimi.Durum),
            LabelsVisibility = DefaultBoolean.True,
            ToolTipPointPattern = "{A}: {V:N0} iş emri"
        };
        seri.ValueDataMembers.AddRange(nameof(DurumDagilimi.Sayi));
        seri.Label.TextPattern = "{V:N0}";
        seri.Label.Border.Visibility = DefaultBoolean.False;
        seri.Label.FillStyle.FillMode = FillMode.Empty;   // Sayının arkasında kutu olmasın.
        seri.ArgumentScaleType = ScaleType.Qualitative;  // Argümanlar metin (durum adı), sayı/tarih değil.
        var gorunum = (SideBySideBarSeriesView)seri.View;
        gorunum.Color = Seri1;
        gorunum.FillStyle.FillMode = FillMode.Solid;
        gorunum.BarWidth = 0.6;

        _grafikDurum.Series.Add(seri);
        _grafikDurum.Legend.Visibility = DefaultBoolean.False; // Tek seri: lejant gereksiz.
        _grafikDurum.ToolTipEnabled = DefaultBoolean.True;
        _grafikDurum.CrosshairEnabled = DefaultBoolean.False;
        _grafikDurum.BorderOptions.Visibility = DefaultBoolean.False;
        _grafikDurum.AutoLayout = false; // Küçük ekranda eksen yazılarını otomatik GİZLEMESİN.

        var diyagram = (XYDiagram)_grafikDurum.Diagram;
        diyagram.Rotated = true;          // Yatay çubuk: Uzun durum adları rahat okunur.
        diyagram.AxisX.Reverse = true;    // İlk durum (Kabul) en üstte görünsün.
        diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false; // Küçük ekranda da tüm durumlar yazsın.
        diyagram.AxisY.GridLines.Visible = false;
        diyagram.AxisY.Label.Visible = false;
    }

    /// <summary>Aylık ciro: Parça ve işçilik iki seri olarak üst üste (yığılmış) sütun.</summary>
    private void CiroGrafiginiHazirla()
    {
        foreach (var (ad, alan, renk) in new[]
                 {
                     ("Parça", nameof(AylikCiro.ParcaCirosu), Seri1),
                     ("İşçilik", nameof(AylikCiro.IscilikCirosu), Seri2)
                 })
        {
            var seri = new Series(ad, ViewType.StackedBar)
            {
                ArgumentDataMember = nameof(AylikCiro.Ay),
                ToolTipPointPattern = "{S} — {A}: {V:c0}"
            };
            seri.ValueDataMembers.AddRange(alan);
            seri.ArgumentScaleType = ScaleType.Qualitative; // "Ara 2026" gibi ay adları metin olarak ele alınır.
            var gorunum = (StackedBarSeriesView)seri.View;
            gorunum.Color = renk;
            gorunum.FillStyle.FillMode = FillMode.Solid;
            gorunum.BarWidth = 0.55;
            _grafikCiro.Series.Add(seri);
        }

        _grafikCiro.ToolTipEnabled = DefaultBoolean.True;
        _grafikCiro.CrosshairEnabled = DefaultBoolean.False;
        _grafikCiro.BorderOptions.Visibility = DefaultBoolean.False;
        _grafikCiro.AutoLayout = false;
        _grafikCiro.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right;
        _grafikCiro.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside;
        _grafikCiro.Legend.Visibility = DefaultBoolean.True; // İki seri var: lejant her zaman görünsün.
        _grafikCiro.Legend.Direction = LegendDirection.LeftToRight;
        _grafikCiro.Legend.Border.Visibility = DefaultBoolean.False;

        var diyagram = (XYDiagram)_grafikCiro.Diagram;
        diyagram.AxisY.Label.TextPattern = "{V:#,0} ₺";
        diyagram.AxisY.GridLines.Color = Color.FromArgb(40, Color.Gray);
        diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
    }

    public override Task YenileAsync() => GuvenliCalistirAsync(async () =>
    {
        var ozet = await Servisler.Rapor.PanoOzetiGetirAsync();
        var kritikParcalar = await Servisler.Parca.KritikStoklarAsync();
        Doldur(ozet, kritikParcalar);
    });

    private void Doldur(PanoOzeti ozet, List<Parca> kritikParcalar)
    {
        _lblAltBaslik.Text =
            $"Hoş geldiniz, {Oturum.Kullanici.AdSoyad}  ·  {ozet.MusteriSayisi} müşteri, {ozet.AracSayisi} araç kayıtlı  ·  " +
            $"Son güncelleme: {DateTime.Now:HH:mm}";

        _kartAcik.Guncelle(ozet.AcikIsEmriSayisi.ToString("N0"), "Teslim edilmemiş işler");
        _kartBugun.Guncelle(ozet.BugunAcilanSayisi.ToString("N0"), $"{DateTime.Today:dd MMMM} tarihinde açılan");
        _kartHazir.Guncelle(ozet.TeslimeHazirSayisi.ToString("N0"),
            ozet.TeslimeHazirSayisi > 0 ? "Müşteriye haber verilmeli" : "Bekleyen teslim yok");
        _kartTeslim.Guncelle(ozet.BuAyTeslimEdilenSayisi.ToString("N0"), $"{DateTime.Today:MMMM yyyy}");
        _kartCiro.Guncelle(ozet.BuAyCiro.ToString("c0"), "Teslim edilen işlerden");

        // Durum renkleri (kırmızı/yeşil) yalnız başına kullanılmaz; yanında açıklayıcı metin de vardır.
        if (ozet.KritikStokSayisi > 0)
            _kartKritik.Guncelle(ozet.KritikStokSayisi.ToString("N0"), "⚠ Sipariş verilmeli", KpiKarti.KritikVurgu);
        else
            _kartKritik.Guncelle("0", "✓ Stok seviyeleri normal", KpiKarti.IyiVurgu);

        _grafikDurum.DataSource = ozet.DurumDagilimi;
        _grafikCiro.DataSource = ozet.AylikCirolar;

        _gorunumUsta.GridControl.DataSource = ozet.UstaPerformanslari;
        _gorunumKritik.GridControl.DataSource = kritikParcalar
            .Select(p => new KritikParcaSatiri(p.StokKodu, p.Ad, p.Kategori?.Ad ?? "-", p.StokMiktari, p.KritikStokSeviyesi))
            .ToList();
    }

    /// <summary>Kritik stok tablosunda gösterilecek satır (yalnızca gereken alanlar).</summary>
    public sealed record KritikParcaSatiri(string StokKodu, string Ad, string Kategori, int Stok, int KritikSeviye);
}
