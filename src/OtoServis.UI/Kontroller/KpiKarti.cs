using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace OtoServis.UI.Kontroller;

/// <summary>
/// Gösterge panelindeki "özet kartı" (KPI = Key Performance Indicator, temel performans göstergesi).
/// Bir başlık, büyük bir sayı ve altında kısa bir açıklamadan oluşur.
///
/// Kendi kontrolümüzü yazmak: DevExpress'in PanelControl sınıfından KALITIM alıp içine
/// etiketler ekledik. Böylece 6 kart için 6 kez aynı kodu yazmak yerine
///     new KpiKarti("Açık İş Emri")
/// demek yeterli. Bu, kalıtımın ve kapsüllemenin arayüzdeki somut bir örneği.
/// </summary>
public sealed class KpiKarti : PanelControl
{
    private readonly Panel _serit;          // Soldaki ince renkli şerit (kartın vurgusu).
    private readonly LabelControl _baslik;
    private readonly LabelControl _deger;
    private readonly LabelControl _aciklama;

    public static readonly Color NormalVurgu = Color.FromArgb(0x25, 0x7d, 0xe0);  // mavi
    public static readonly Color KritikVurgu = Color.FromArgb(0xd0, 0x36, 0x37);  // kırmızı (durum rengi)
    public static readonly Color IyiVurgu = Color.FromArgb(0x00, 0x8a, 0x17);     // yeşil (durum rengi)

    public KpiKarti(string baslik)
    {
        Dock = DockStyle.Fill;
        Margin = new Padding(6);
        Padding = new Padding(0);

        _serit = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = NormalVurgu };

        _baslik = new LabelControl { Text = baslik, Location = new Point(18, 10) };
        _baslik.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

        _deger = new LabelControl { Text = "–", Location = new Point(16, 28) };
        _deger.Appearance.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);

        _aciklama = new LabelControl
        {
            Location = new Point(18, 70),
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(200, 16),
            Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right
        };
        _aciklama.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;

        Controls.AddRange([_aciklama, _deger, _baslik, _serit]);
        Resize += (_, _) => _aciklama.Width = Math.Max(50, Width - 26);
    }

    /// <summary>Kartın değerini ve açıklamasını günceller. Vurgu verilmezse mavi kullanılır.</summary>
    public void Guncelle(string deger, string aciklama, Color? vurgu = null)
    {
        _deger.Text = deger;
        _aciklama.Text = aciklama;
        _serit.BackColor = vurgu ?? NormalVurgu;
    }
}
