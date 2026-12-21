using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace OtoServis.UI.Moduller;

/// <summary>
/// Henüz yazılmamış modüller için geçici ekran.
/// Her modül tamamlandıkça ana formdaki kayıtta bu sınıfın yerine gerçek modül yazılır.
/// </summary>
public sealed class HazirlaniyorModulu : ModulTabani
{
    private readonly string _baslik;

    public HazirlaniyorModulu(string baslik)
    {
        _baslik = baslik;

        var etiket = new LabelControl
        {
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None,
            Text = $"{baslik}\n\nBu ekran geliştirme aşamasındadır.",
        };
        etiket.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        etiket.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        etiket.Appearance.FontSizeDelta = 4;
        etiket.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        Controls.Add(etiket);
    }

    public override string Baslik => _baslik;

    public override Task YenileAsync() => Task.CompletedTask;
}
