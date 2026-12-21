using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using OtoServis.Business.Yardimcilar;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// DevExpress GridControl (tablo/ızgara) ayarlarını tek yerde toplayan yardımcı sınıf.
/// Tüm listeler aynı görünsün ve her modülde aynı 10 satırı tekrar yazmayalım diye vardır.
/// </summary>
public static class Izgara
{
    /// <summary>Salt okunur, sade bir ızgara oluşturur (gösterge paneli ve listeler için).</summary>
    public static (GridControl Kontrol, GridView Gorunum) Olustur(bool aramaPaneli = false)
    {
        var kontrol = new GridControl { Dock = DockStyle.Fill };
        var gorunum = new GridView(kontrol);
        kontrol.MainView = gorunum;
        kontrol.ViewCollection.Add(gorunum);

        gorunum.OptionsBehavior.Editable = false;            // Hücreler doğrudan düzenlenmez.
        gorunum.OptionsBehavior.AutoPopulateColumns = false; // Sütunları biz tanımlarız.
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.ColumnAutoWidth = true;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
        gorunum.OptionsFind.AlwaysVisible = aramaPaneli;     // Üstte "Ara..." kutusu.
        gorunum.OptionsFind.FindNullPrompt = "Aramak için yazın...";
        gorunum.OptionsView.ShowAutoFilterRow = false;
        gorunum.ViewCaption = string.Empty;
        gorunum.OptionsDetail.EnableMasterViewMode = false; // İlişkili listeleri (Araclar...) alt tablo olarak açma.
        gorunum.CustomColumnDisplayText += GorunenMetniDuzenle;

        return (kontrol, gorunum);
    }

    /// <summary>
    /// Hücrede gösterilen METNİ değiştirir (asıl değer değişmez):
    ///  - Enum değerleri: "ServisDanismani" yerine [Display] adı "Servis Danışmanı".
    ///  - Telefon sütunları: "05321112233" yerine "0532 111 22 33".
    /// </summary>
    private static void GorunenMetniDuzenle(object? sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
    {
        if (e.Value is Enum deger)
            e.DisplayText = deger.GorunenAd();
        else if (e.Column.FieldName.EndsWith("Telefon") && e.Value is string { Length: 11 } tel)
            e.DisplayText = TelefonBicimle(tel);
    }

    public static string TelefonBicimle(string tel) =>
        tel.Length == 11 ? $"{tel[..4]} {tel[4..7]} {tel[7..9]} {tel[9..]}" : tel;

    /// <summary>
    /// Izgaraya bir sütun ekler.
    /// alan: Gösterilecek nesnedeki property adı (ör. "AdSoyad").
    /// bicim: Sayı/tarih biçimi (ör. "c2" para, "N0" tam sayı, "dd.MM.yyyy" tarih).
    /// </summary>
    public static GridColumn Sutun(this GridView gorunum, string alan, string baslik,
        string? bicim = null, int genislik = 0, HorzAlignment hizalama = HorzAlignment.Default)
    {
        var sutun = gorunum.Columns.AddVisible(alan, baslik);
        if (bicim is not null)
        {
            sutun.DisplayFormat.FormatType = alan.Contains("Tarih") ? FormatType.DateTime : FormatType.Numeric;
            sutun.DisplayFormat.FormatString = bicim;
        }
        if (genislik > 0)
            sutun.Width = genislik;
        if (hizalama != HorzAlignment.Default)
            sutun.AppearanceCell.TextOptions.HAlignment = hizalama;
        return sutun;
    }
}
