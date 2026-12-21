using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraTab;
using OtoServis.Business.Guvenlik;
using OtoServis.Business.Modeller;
using OtoServis.Business.Yardimcilar;
using OtoServis.Entities.Abstract;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.UI.Altyapi;
using OtoServis.UI.Raporlar;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Bir iş emrinin tüm ayrıntıları tek pencerede:
///
///   ┌ Başlık: IE-2026-0012 · 23ABC123 · müşteri · [DURUM] ────────────────────┐
///   │ Durumu değiştir: [→ Onarımda] [→ Parça Bekleniyor] [→ İptal]            │
///   ├────────────────────────────────────────────┬────────────────────────────┤
///   │ Sekmeler: Kalemler | Durum Geçmişi         │ İş bilgileri (usta, şikayet│
///   │  [Parça Ekle] [İşçilik Ekle] [Kalemi Sil]  │  arıza, teslim, iskonto…)  │
///   │  ızgara                                    │ Tutar özeti                │
///   └────────────────────────────────────────────┴────────────────────────────┘
///
/// Her işlemden sonra iş emri veritabanından YENİDEN okunur; ekranda her zaman güncel hâli görünür.
/// Kurallar (geçerli durum geçişleri, stok, yetki) pencerede değil, entity ve serviste uygulanır;
/// pencere yalnızca izin verilen düğmeleri gösterir ve hataları kullanıcıya iletir.
/// </summary>
public sealed class IsEmriDetayFormu : XtraForm
{
    private readonly int _isEmriId;
    private IsEmri? _isEmri;
    private List<Personel> _ustalar = [];

    // ---- Başlık ----
    private readonly PanelControl _pnlBaslik = new() { Dock = DockStyle.Top, Height = 74 };
    private readonly LabelControl _lblBaslik = new() { Location = new Point(16, 10) };
    private readonly LabelControl _lblAltBaslik = new() { Location = new Point(16, 42) };
    private readonly LabelControl _lblDurum = new();
    private readonly SimpleButton _btnOnizle = new() { Text = "Önizle / Yazdır", Size = new Size(140, 34) };
    private readonly SimpleButton _btnPdf = new() { Text = "PDF Kaydet", Size = new Size(120, 34) };

    // ---- Durum düğmeleri ----
    private readonly PanelControl _pnlDurum = new() { Dock = DockStyle.Top, Height = 46, BorderStyle = BorderStyles.NoBorder };
    private readonly FlowLayoutPanel _akisDurum = new() { Dock = DockStyle.Fill, Padding = new Padding(8, 6, 8, 0), BackColor = Color.Transparent };

    // ---- Kalemler ----
    private readonly GridView _gvKalemler;
    private readonly SimpleButton _btnParcaEkle = new() { Text = "Parça Ekle", Size = new Size(120, 30) };
    private readonly SimpleButton _btnIscilikEkle = new() { Text = "İşçilik Ekle", Size = new Size(120, 30) };
    private readonly SimpleButton _btnKalemSil = new() { Text = "Kalemi Sil", Size = new Size(110, 30) };

    // ---- Durum geçmişi ----
    private readonly GridView _gvGecmis;

    // ---- Yapay zekâ önerisi ----
    private readonly MemoEdit _memYapayZeka = new() { Dock = DockStyle.Fill };
    private readonly SimpleButton _btnYapayZeka = new() { Text = "Yapay Zekâdan Teşhis Önerisi Al", Size = new Size(250, 30), Location = new Point(6, 7) };
    private readonly SimpleButton _btnOneriyiAktar = new() { Text = "Özeti Arıza Tespitine Ekle", Size = new Size(200, 30), Location = new Point(264, 7) };
    private readonly LabelControl _lblYapayZekaDurum = new() { Location = new Point(476, 15) };

    // ---- İş bilgileri (sağ panel) ----
    private readonly LookUpEdit _lkpUsta = new();
    private readonly MemoEdit _memSikayet = new();
    private readonly MemoEdit _memAriza = new();
    private readonly DateEdit _dtTahmini = new();
    private readonly SpinEdit _spnIskonto = new();
    private readonly SpinEdit _spnKdv = new();
    private readonly SimpleButton _btnBilgiKaydet = new() { Text = "Bilgileri Kaydet", Height = 30 };

    // ---- Tutar özeti ----
    private readonly LabelControl _lblParca = Tutar();
    private readonly LabelControl _lblIscilik = Tutar();
    private readonly LabelControl _lblAraToplam = Tutar();
    private readonly LabelControl _lblIskonto = Tutar();
    private readonly LabelControl _lblKdv = Tutar();
    private readonly LabelControl _lblGenelToplam = Tutar(buyuk: true);

    public IsEmriDetayFormu(int isEmriId)
    {
        _isEmriId = isEmriId;
        Text = "İş Emri";
        Size = new Size(1180, 760);
        MinimumSize = new Size(1000, 640);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.IsEmri);

        // ---------- Başlık ----------
        _lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 15f);
        _lblAltBaslik.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        _lblDurum.AutoSizeMode = LabelAutoSizeMode.None;
        _lblDurum.Size = new Size(170, 34);
        _lblDurum.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        _lblDurum.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        _lblDurum.Appearance.Font = new Font("Segoe UI Semibold", 11f);
        _lblDurum.Appearance.ForeColor = Color.White;
        _lblDurum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _btnOnizle.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Yazdir);
        _btnOnizle.ImageOptions.SvgImageSize = new Size(16, 16);
        _btnOnizle.Click += (_, _) => RaporuOnizle();
        _btnPdf.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Pdf);
        _btnPdf.ImageOptions.SvgImageSize = new Size(16, 16);
        _btnPdf.Click += (_, _) => PdfKaydet();
        _pnlBaslik.Controls.AddRange([_lblBaslik, _lblAltBaslik, _lblDurum, _btnOnizle, _btnPdf]);
        _pnlBaslik.Resize += (_, _) =>
        {
            _lblDurum.Location = new Point(_pnlBaslik.Width - _lblDurum.Width - 16, 20);
            _btnPdf.Location = new Point(_lblDurum.Left - _btnPdf.Width - 24, 20);
            _btnOnizle.Location = new Point(_btnPdf.Left - _btnOnizle.Width - 8, 20);
        };

        // ---------- Durum düğmeleri ----------
        _pnlDurum.Controls.Add(_akisDurum);

        // ---------- Kalemler sekmesi ----------
        var (gcKalemler, gvKalemler) = Izgara.Olustur();
        _gvKalemler = gvKalemler;
        KalemSutunlariniOlustur();

        var kalemCubugu = new PanelControl { Dock = DockStyle.Top, Height = 44, BorderStyle = BorderStyles.NoBorder };
        DugmeHazirla(_btnParcaEkle, Ikonlar.Parca, new Point(6, 7), ParcaEkleAsync);
        DugmeHazirla(_btnIscilikEkle, Ikonlar.Personel, new Point(132, 7), IscilikEkleAsync);
        DugmeHazirla(_btnKalemSil, Ikonlar.Sil, new Point(258, 7), KalemSilAsync);
        kalemCubugu.Controls.AddRange([_btnParcaEkle, _btnIscilikEkle, _btnKalemSil]);

        var sekmeler = new XtraTabControl { Dock = DockStyle.Fill };
        var sayfaKalemler = new XtraTabPage { Text = "Kalemler (Parça ve İşçilik)" };
        sayfaKalemler.Controls.Add(gcKalemler);
        sayfaKalemler.Controls.Add(kalemCubugu);

        // ---------- Durum geçmişi sekmesi ----------
        var (gcGecmis, gvGecmis) = Izgara.Olustur();
        _gvGecmis = gvGecmis;
        _gvGecmis.Sutun(nameof(IsEmriDurumGecmisi.Tarih), "Tarih", "dd.MM.yyyy HH:mm", 120);
        _gvGecmis.Sutun(nameof(IsEmriDurumGecmisi.EskiDurum), "Önceki Durum", genislik: 120);
        _gvGecmis.Sutun(nameof(IsEmriDurumGecmisi.YeniDurum), "Yeni Durum", genislik: 120);
        _gvGecmis.Sutun("Personel.AdSoyad", "İşlemi Yapan", genislik: 130);
        _gvGecmis.Sutun(nameof(IsEmriDurumGecmisi.Not), "Not");
        var sayfaGecmis = new XtraTabPage { Text = "Durum Geçmişi" };
        sayfaGecmis.Controls.Add(gcGecmis);

        // ---------- Yapay zekâ sekmesi ----------
        var sayfaYapayZeka = new XtraTabPage { Text = "✦ Yapay Zekâ Önerisi" };
        var yzCubugu = new PanelControl { Dock = DockStyle.Top, Height = 44, BorderStyle = BorderStyles.NoBorder };
        _btnYapayZeka.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.YapayZeka);
        _btnYapayZeka.ImageOptions.SvgImageSize = new Size(16, 16);
        _btnYapayZeka.Click += async (_, _) => await YapayZekaOnerisiAlAsync();
        _btnOneriyiAktar.Click += (_, _) => OneriyiArizaTespitineAktar();
        _lblYapayZekaDurum.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        yzCubugu.Controls.AddRange([_btnYapayZeka, _btnOneriyiAktar, _lblYapayZekaDurum]);
        _memYapayZeka.Properties.ReadOnly = true;
        _memYapayZeka.Properties.ScrollBars = ScrollBars.Vertical;
        _memYapayZeka.Properties.Appearance.Font = new Font("Segoe UI", 10f);
        _memYapayZeka.Properties.NullValuePrompt =
            "Henüz öneri alınmadı.\r\n\r\nYapay zekâ; müşterinin şikayetine, araç bilgilerine ve aracın servis geçmişine bakarak " +
            "olası nedenleri, ustanın yapacağı kontrolleri ve muhtemel parçaları önerir. Öneri iş emrine kaydedilir; kararı usta verir.";
        sayfaYapayZeka.Controls.Add(_memYapayZeka);
        sayfaYapayZeka.Controls.Add(yzCubugu);

        sekmeler.TabPages.AddRange([sayfaKalemler, sayfaGecmis, sayfaYapayZeka]);

        // ---------- Sağ panel: iş bilgileri + tutar özeti ----------
        var sagPanel = new PanelControl { Dock = DockStyle.Right, Width = 400, BorderStyle = BorderStyles.NoBorder };
        sagPanel.Controls.Add(SagPaneliOlustur());

        // Yerleşim sırası: Fill olan en önce eklenir, kenara yaslananlar sonra (WinForms dock kuralı).
        Controls.Add(sekmeler);
        Controls.Add(sagPanel);
        Controls.Add(_pnlDurum);
        Controls.Add(_pnlBaslik);

        Shown += async (_, _) => await YukleAsync();
        KeyPreview = true;
        KeyDown += async (_, e) => { if (e.KeyCode == Keys.F5) await YukleAsync(); };
    }

    // =====================================================================
    //  Arayüzün kurulması
    // =====================================================================

    private void KalemSutunlariniOlustur()
    {
        _gvKalemler.Sutun(nameof(IsKalemi.KalemTuru), "Tür", genislik: 70);
        _gvKalemler.Sutun(nameof(IsKalemi.Aciklama), "Açıklama", genislik: 260);

        // Bu üç sütunun değeri kalemin TÜRÜNE göre farklı hesaplanır (çok biçimlilik):
        //   Parça   → Miktar (adet),  Birim Fiyat
        //   İşçilik → Saat,           Saatlik Ücret
        //   Tutar   → her kalemin kendi ToplamTutar() metodu
        var miktar = _gvKalemler.Sutun("Miktar", "Miktar / Saat", genislik: 90, hizalama: HorzAlignment.Far);
        miktar.UnboundDataType = typeof(string);
        var birim = _gvKalemler.Sutun("Birim", "Birim Fiyat", "c2", 100, HorzAlignment.Far);
        birim.UnboundDataType = typeof(decimal);
        var tutar = _gvKalemler.Sutun("Tutar", "Tutar", "c2", 110, HorzAlignment.Far);
        tutar.UnboundDataType = typeof(decimal);
        var usta = _gvKalemler.Sutun("Usta", "Usta", genislik: 110);
        usta.UnboundDataType = typeof(string);

        _gvKalemler.CustomUnboundColumnData += (_, e) =>
        {
            if (!e.IsGetData || e.Row is not IsKalemi kalem) return;
            e.Value = e.Column.FieldName switch
            {
                // "switch" + tür deseni: kalem hangi alt sınıftansa o kola girer.
                "Miktar" => kalem switch
                {
                    ParcaKalemi p => $"{p.Miktar} adet",
                    IscilikKalemi i => $"{i.Saat:0.##} saat",
                    _ => null
                },
                "Birim" => kalem switch
                {
                    ParcaKalemi p => p.BirimFiyat,
                    IscilikKalemi i => i.SaatlikUcret,
                    _ => null
                },
                "Tutar" => kalem.ToplamTutar(),
                "Usta" => kalem is IscilikKalemi { UstaId: { } id }
                    ? _ustalar.FirstOrDefault(u => u.Id == id)?.AdSoyad
                    : null,
                _ => e.Value
            };
        };

        // Alt bilgi satırında kalemlerin toplamı.
        _gvKalemler.OptionsView.ShowFooter = true;
        tutar.Summary.Add(DevExpress.Data.SummaryItemType.Sum, "Tutar", "Ara toplam: {0:c2}");
    }

    private Control SagPaneliOlustur()
    {
        var yerlesim = new LayoutControl { Dock = DockStyle.Fill };

        _lkpUsta.Properties.ValueMember = nameof(Personel.Id);
        _lkpUsta.Properties.DisplayMember = nameof(Personel.AdSoyad);
        _lkpUsta.Properties.Columns.Add(new LookUpColumnInfo(nameof(Personel.AdSoyad), "Usta"));
        _lkpUsta.Properties.Columns.Add(new LookUpColumnInfo(nameof(Personel.UzmanlikAlani), "Uzmanlık"));
        _lkpUsta.Properties.NullText = "Atanmadı";
        _lkpUsta.Properties.AllowNullInput = DefaultBoolean.True;

        _memSikayet.Properties.MaxLength = 1000;
        _memAriza.Properties.MaxLength = 2000;
        _memAriza.Properties.NullValuePrompt = "Ustanın teknik tespiti";
        _dtTahmini.Properties.NullText = "Belirtilmedi";

        foreach (var oran in new[] { _spnIskonto, _spnKdv })
        {
            oran.Properties.MinValue = 0;
            oran.Properties.MaxValue = 100;
            oran.Properties.IsFloatValue = true;
            oran.Properties.EditMask = "n2";
            oran.Properties.UseMaskAsDisplayFormat = true;
        }

        _btnBilgiKaydet.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kaydet);
        _btnBilgiKaydet.ImageOptions.SvgImageSize = new Size(16, 16);
        _btnBilgiKaydet.Click += async (_, _) => await BilgileriKaydetAsync();

        var grupBilgi = yerlesim.Root.AddGroup("İş Bilgileri");
        grupBilgi.AddItem("Usta", _lkpUsta);
        Yukseklik(grupBilgi.AddItem("Şikayet", _memSikayet), 64);
        Yukseklik(grupBilgi.AddItem("Arıza tespiti", _memAriza), 64);
        grupBilgi.AddItem("Tahmini teslim", _dtTahmini);
        grupBilgi.AddItem("İskonto (%)", _spnIskonto);
        grupBilgi.AddItem("KDV (%)", _spnKdv);
        grupBilgi.AddItem(" ", _btnBilgiKaydet).TextVisible = false;

        var grupTutar = yerlesim.Root.AddGroup("Tutar Özeti");
        // LayoutControl, LabelControl içeren öğelerin başlığını varsayılan olarak gizler; açıkça gösteriyoruz.
        foreach (var (baslik, etiket) in new[]
                 {
                     ("Parça toplamı", _lblParca), ("İşçilik toplamı", _lblIscilik), ("Ara toplam", _lblAraToplam),
                     ("İskonto", _lblIskonto), ("KDV", _lblKdv), ("GENEL TOPLAM", _lblGenelToplam)
                 })
        {
            var oge = grupTutar.AddItem(baslik, etiket);
            oge.TextVisible = true;
            if (etiket == _lblGenelToplam) oge.AppearanceItemCaption.FontStyleDelta = FontStyle.Bold;
        }

        yerlesim.Root.AddItem(new EmptySpaceItem());
        return yerlesim;

        static void Yukseklik(LayoutControlItem oge, int y)
        {
            oge.SizeConstraintsType = SizeConstraintsType.Custom;
            oge.MinSize = new Size(100, y);
            oge.MaxSize = new Size(0, y);
        }
    }

    private static LabelControl Tutar(bool buyuk = false)
    {
        var etiket = new LabelControl { AutoSizeMode = LabelAutoSizeMode.None, Height = buyuk ? 30 : 20 };
        etiket.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
        if (buyuk) etiket.Appearance.Font = new Font("Segoe UI Semibold", 14f);
        return etiket;
    }

    private static void DugmeHazirla(SimpleButton dugme, string ikon, Point konum, Func<Task> islem)
    {
        dugme.Location = konum;
        dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
        dugme.ImageOptions.SvgImageSize = new Size(16, 16);
        dugme.Click += async (_, _) => await islem();
    }

    // =====================================================================
    //  Veriyi yükleme ve ekrana yansıtma
    // =====================================================================

    private async Task YukleAsync()
    {
        UseWaitCursor = true;
        try
        {
            if (_ustalar.Count == 0)
            {
                _ustalar = await Servisler.Personel.UstalarAsync();
                _lkpUsta.Properties.DataSource = _ustalar;
            }

            _isEmri = await Servisler.IsEmri.DetayGetirAsync(_isEmriId);
            if (_isEmri is null)
            {
                Mesaj.Uyari("İş emri bulunamadı.");
                Close();
                return;
            }
            Doldur(_isEmri);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        finally
        {
            if (!IsDisposed) UseWaitCursor = false;
        }
    }

    private void Doldur(IsEmri i)
    {
        var arac = i.Arac;
        var musteri = arac.Musteri;

        Text = $"İş Emri {i.IsEmriNo} — {arac.Plaka}";
        _lblBaslik.Text = $"{i.IsEmriNo}   ·   {arac.Plaka}   ·   {arac.Marka} {arac.Model} ({arac.ModelYili})";
        _lblAltBaslik.Text =
            $"Müşteri: {musteri.GorunenAd}  ({Izgara.TelefonBicimle(musteri.Telefon)})     " +
            $"Açılış: {i.AcilisTarihi:dd.MM.yyyy HH:mm}     Giriş km: {i.GirisKilometresi:N0}     " +
            $"Danışman: {i.Danisman.AdSoyad}" +
            (i.TeslimTarihi is { } teslim ? $"     Teslim: {teslim:dd.MM.yyyy HH:mm}" : string.Empty);

        _lblDurum.Text = DurumGorunumu.Ad(i.Durum) + (DurumGorunumu.GecikmisMi(i) ? "  ⚠" : string.Empty);
        _lblDurum.Appearance.BackColor = DurumGorunumu.Renk(i.Durum);
        _lblDurum.ToolTip = DurumGorunumu.GecikmisMi(i) ? "Tahmini teslim tarihi geçti." : null;

        DurumDugmeleriniOlustur(i);

        // Kalemler (IReadOnlyCollection → ızgara için listeye çevrilir)
        _gvKalemler.GridControl.DataSource = i.Kalemler.OrderBy(k => k.OlusturmaTarihi).ToList();
        _gvGecmis.GridControl.DataSource = i.DurumGecmisi.OrderByDescending(g => g.Tarih).ToList();

        // Bilgiler
        _lkpUsta.EditValue = i.UstaId;
        _memSikayet.Text = i.Sikayet;
        _memAriza.Text = i.ArizaTespiti;
        _dtTahmini.EditValue = i.TahminiTeslimTarihi;
        _spnIskonto.Value = i.IskontoOrani;
        _spnKdv.Value = i.KdvOrani;
        _memYapayZeka.Text = i.YapayZekaOnerisi;

        // Tutarlar — hepsi IsEmri sınıfının hesaplanan özelliklerinden gelir.
        _lblParca.Text = i.ParcaToplami.ToString("c2");
        _lblIscilik.Text = i.IscilikToplami.ToString("c2");
        _lblAraToplam.Text = i.AraToplam.ToString("c2");
        _lblIskonto.Text = i.IskontoTutari > 0 ? $"− {i.IskontoTutari:c2}  (%{i.IskontoOrani:0.##})" : "—";
        _lblKdv.Text = $"{i.KdvTutari:c2}  (%{i.KdvOrani:0.##})";
        _lblGenelToplam.Text = i.GenelToplam.ToString("c2");

        YetkileriUygula(i);
    }

    /// <summary>Teslim/iptal edilmiş iş salt okunurdur; usta fiyat alanlarını değiştiremez.</summary>
    private void YetkileriUygula(IsEmri i)
    {
        var acik = i.DuzenlenebilirMi;
        var onBuro = Oturum.AktifKullanici?.Rol is PersonelRolu.Yonetici or PersonelRolu.ServisDanismani;

        _btnParcaEkle.Enabled = _btnIscilikEkle.Enabled = acik;
        _btnKalemSil.Enabled = acik && i.Kalemler.Count > 0;
        _btnBilgiKaydet.Enabled = acik;
        _lkpUsta.ReadOnly = _memSikayet.ReadOnly = _memAriza.ReadOnly = _dtTahmini.ReadOnly = !acik;
        _spnIskonto.ReadOnly = _spnKdv.ReadOnly = !acik || !onBuro;

        var yz = Servisler.YapayZeka;
        _btnYapayZeka.Enabled = acik && yz.HazirMi;
        _btnYapayZeka.Text = string.IsNullOrWhiteSpace(i.YapayZekaOnerisi) ? "Yapay Zekâdan Teşhis Önerisi Al" : "Öneriyi Yenile";
        _btnOneriyiAktar.Enabled = acik && !string.IsNullOrWhiteSpace(i.YapayZekaOnerisi);
        _lblYapayZekaDurum.Text = yz.HazirMi
            ? $"Model: {yz.Model}"
            : "⚠ API anahtarı tanımlı değil";
        _lblYapayZekaDurum.ToolTip = yz.HazirMi
            ? null
            : "appsettings.Local.json dosyasında \"YapayZeka\" → \"ApiAnahtari\" alanına Anthropic API anahtarını yazın.";
    }

    /// <summary>
    /// Yalnızca mevcut durumdan GEÇİLEBİLECEK durumlar için düğme oluşturulur
    /// (IsEmri.GecilebilecekDurumlar — kural tablosu entity'de). Böylece kullanıcı
    /// geçersiz bir geçişi deneyemez bile.
    /// </summary>
    private void DurumDugmeleriniOlustur(IsEmri i)
    {
        _akisDurum.SuspendLayout();
        foreach (Control eski in _akisDurum.Controls) eski.Dispose();
        _akisDurum.Controls.Clear();

        var onBuro = Oturum.AktifKullanici?.Rol is PersonelRolu.Yonetici or PersonelRolu.ServisDanismani;
        var gecisler = i.GecilebilecekDurumlar()
            .Where(d => onBuro || d is not (IsEmriDurumu.TeslimEdildi or IsEmriDurumu.IptalEdildi))
            .ToList();

        var etiket = new LabelControl
        {
            Text = gecisler.Count > 0 ? "Durumu değiştir:" : "Bu iş emri kapandı; durum değiştirilemez.",
            Margin = new Padding(4, 9, 8, 0)
        };
        _akisDurum.Controls.Add(etiket);

        foreach (var durum in gecisler)
        {
            var dugme = new SimpleButton
            {
                Text = $"→ {DurumGorunumu.Ad(durum)}",
                Size = new Size(150, 30),
                Margin = new Padding(0, 2, 8, 0)
            };
            dugme.Appearance.ForeColor = DurumGorunumu.Renk(durum);
            dugme.Appearance.FontStyleDelta = FontStyle.Bold;
            dugme.Click += async (_, _) => await DurumDegistirAsync(durum);
            _akisDurum.Controls.Add(dugme);
        }
        _akisDurum.ResumeLayout();
    }

    // =====================================================================
    //  İşlemler
    // =====================================================================

    /// <summary>Servis çağrısını yapar, hatayı gösterir, sonra iş emrini yeniden yükler.</summary>
    private async Task IslemYapAsync(Func<Task> islem)
    {
        try
        {
            UseWaitCursor = true;
            await islem();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        finally
        {
            if (!IsDisposed) UseWaitCursor = false;
        }
        await YukleAsync();
    }

    private async Task DurumDegistirAsync(IsEmriDurumu yeniDurum)
    {
        if (_isEmri is null) return;

        var ad = DurumGorunumu.Ad(yeniDurum);
        if (yeniDurum == IsEmriDurumu.TeslimEdildi &&
            !Mesaj.Onay($"Araç müşteriye teslim edilsin mi?\n\nGenel toplam: {_isEmri.GenelToplam:c2}\n\nTeslimden sonra iş emri değiştirilemez.", "Teslim"))
            return;
        if (yeniDurum == IsEmriDurumu.IptalEdildi &&
            !Mesaj.Onay("İş emri iptal edilsin mi?\n\nKullanılan parçalar stoğa geri eklenir. Bu işlem geri alınamaz.", "İptal"))
            return;

        // İsteğe bağlı açıklama (durum geçmişine yazılır). Vazgeç → işlem yapılmaz.
        var not = XtraInputBox.Show($"\"{ad}\" durumuna geçiş için not (isteğe bağlı):", "Durum Değiştir", string.Empty);
        if (not is null) return;

        await IslemYapAsync(() => Servisler.IsEmri.DurumDegistirAsync(_isEmriId, yeniDurum, not));
    }

    private async Task ParcaEkleAsync()
    {
        using var form = new ParcaKalemiFormu(_isEmriId);
        if (form.ShowDialog(this) == DialogResult.OK)
            await YukleAsync();
    }

    private async Task IscilikEkleAsync()
    {
        using var form = new IscilikKalemiFormu(_isEmriId, _isEmri?.UstaId);
        if (form.ShowDialog(this) == DialogResult.OK)
            await YukleAsync();
    }

    private async Task KalemSilAsync()
    {
        if (_gvKalemler.GetFocusedRow() is not IsKalemi kalem) return;

        var ek = kalem is ParcaKalemi p ? $"\n\n{p.Miktar} adet parça stoğa geri eklenecek." : string.Empty;
        if (!Mesaj.Onay($"\"{kalem.Aciklama}\" kalemi silinsin mi?{ek}", "Kalem Sil")) return;

        await IslemYapAsync(() => Servisler.IsEmri.KalemSilAsync(_isEmriId, kalem.Id));
    }

    // =====================================================================
    //  Rapor (XtraReports): önizleme / yazdırma ve PDF
    // =====================================================================

    /// <summary>DevExpress'in hazır önizleme penceresi: yazdırma, yakınlaştırma, PDF/Excel dışa aktarma içerir.</summary>
    private void RaporuOnizle()
    {
        if (_isEmri is null) return;
        try
        {
            using var rapor = new IsEmriRaporu(_isEmri, _ustalar);
            using var arac = new DevExpress.XtraReports.UI.ReportPrintTool(rapor);
            // Pencere gösterildiği anda tam ekran yapılır (öncesinde verilen boyut önizleme tarafından eziliyor).
            arac.PreviewRibbonForm.Shown += (_, _) => arac.PreviewRibbonForm.WindowState = FormWindowState.Maximized;
            arac.ShowRibbonPreviewDialog();
        }
        catch (Exception ex) { Mesaj.Hata(ex); }
    }

    private void PdfKaydet()
    {
        if (_isEmri is null) return;
        using var pencere = new SaveFileDialog
        {
            Title = "PDF olarak kaydet",
            Filter = "PDF belgesi (*.pdf)|*.pdf",
            FileName = $"{_isEmri.IsEmriNo}_{_isEmri.Arac.Plaka}.pdf",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (pencere.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            using var rapor = new IsEmriRaporu(_isEmri, _ustalar);
            rapor.ExportToPdf(pencere.FileName);
            if (Mesaj.Onay($"PDF kaydedildi:\n{pencere.FileName}\n\nŞimdi açılsın mı?", "PDF"))
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
        }
        catch (Exception ex) { Mesaj.Hata(ex); }
    }

    /// <summary>
    /// Claude'dan teşhis önerisi ister. Cevap birkaç saniye ile yarım dakika sürebilir;
    /// bu sırada pencere donmasın diye "async/await" kullanılır ve bir bekleme göstergesi açılır.
    /// </summary>
    private async Task YapayZekaOnerisiAlAsync()
    {
        _btnYapayZeka.Enabled = false;
        _lblYapayZekaDurum.Text = "Yapay zekâ şikayeti inceliyor, lütfen bekleyin...";
        var bekleme = DevExpress.XtraSplashScreen.SplashScreenManager.ShowOverlayForm(_memYapayZeka);
        try
        {
            var teshis = await Servisler.YapayZeka.TeshisOnerAsync(_isEmriId);
            if (!string.IsNullOrWhiteSpace(teshis.GuvenlikUyarisi))
                Mesaj.Uyari(teshis.GuvenlikUyarisi, "Yapay Zekâ — Güvenlik Uyarısı");
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        finally
        {
            DevExpress.XtraSplashScreen.SplashScreenManager.CloseOverlayForm(bekleme);
        }
        await YukleAsync();
    }

    /// <summary>Önerinin "ÖZET" satırını arıza tespiti kutusuna ekler (kaydetmek kullanıcıya kalır).</summary>
    private void OneriyiArizaTespitineAktar()
    {
        var ozet = (_memYapayZeka.Text ?? string.Empty)
            .Split('\n')
            .FirstOrDefault(s => s.StartsWith("ÖZET:"))?["ÖZET:".Length..].Trim();
        if (string.IsNullOrWhiteSpace(ozet)) return;

        _memAriza.Text = string.IsNullOrWhiteSpace(_memAriza.Text)
            ? $"[YZ önerisi] {ozet}"
            : $"{_memAriza.Text.TrimEnd()}\r\n[YZ önerisi] {ozet}";
        _memAriza.Focus();
        Mesaj.Bilgi("Özet arıza tespiti kutusuna eklendi. Kalıcı olması için \"Bilgileri Kaydet\" düğmesine basın.");
    }

    private async Task BilgileriKaydetAsync()
    {
        var bilgiler = new IsEmriBilgileri(
            UstaId: _lkpUsta.EditValue as int?,
            Sikayet: _memSikayet.Text,
            ArizaTespiti: _memAriza.Text,
            TahminiTeslimTarihi: _dtTahmini.EditValue as DateTime?,
            IskontoOrani: _spnIskonto.Value,
            KdvOrani: _spnKdv.Value);

        await IslemYapAsync(async () =>
        {
            await Servisler.IsEmri.BilgileriGuncelleAsync(_isEmriId, bilgiler);
            Mesaj.Bilgi("İş emri bilgileri kaydedildi.");
        });
    }
}
