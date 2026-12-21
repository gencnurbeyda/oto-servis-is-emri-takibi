using DevExpress.XtraGrid.Localization;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// DevExpress ızgarasının (GridControl) kendi yazıları varsayılan olarak İngilizcedir ("Find", "Clear"...).
/// GridLocalizer'dan türeyip yalnızca ekranda görünen metinleri Türkçeye çeviriyoruz.
/// Program.cs'te "GridLocalizer.Active = new TurkceIzgaraMetinleri();" ile devreye girer.
/// (Kalıtım + override örneği: atanın metodu, istediğimiz kimlikler için ezilir; geri kalanı atadan gelir.)
/// </summary>
public sealed class TurkceIzgaraMetinleri : GridLocalizer
{
    public override string GetLocalizedString(GridStringId id) => id switch
    {
        GridStringId.FindControlFindButton => "Bul",
        GridStringId.FindControlClearButton => "Temizle",
        GridStringId.FindNullPrompt => "Aramak için yazın...",
        GridStringId.GridNewRowText => "Yeni satır eklemek için tıklayın",
        GridStringId.MenuColumnSortAscending => "Artan sırala",
        GridStringId.MenuColumnSortDescending => "Azalan sırala",
        GridStringId.MenuColumnClearSorting => "Sıralamayı kaldır",
        GridStringId.MenuColumnGroup => "Bu sütuna göre grupla",
        GridStringId.MenuColumnUnGroup => "Gruplamayı kaldır",
        GridStringId.MenuColumnColumnCustomization => "Sütun seçici",
        GridStringId.MenuColumnBestFit => "En uygun genişlik",
        GridStringId.MenuColumnBestFitAllColumns => "Tüm sütunlara en uygun genişlik",
        GridStringId.MenuColumnFilterEditor => "Filtre düzenleyici",
        GridStringId.MenuColumnFindFilterShow => "Arama kutusunu göster",
        GridStringId.MenuColumnFindFilterHide => "Arama kutusunu gizle",
        GridStringId.MenuColumnShowColumn => "Sütunu göster",
        GridStringId.MenuColumnRemoveColumn => "Sütunu gizle",
        GridStringId.MenuColumnAutoFilterRowShow => "Otomatik filtre satırını göster",
        GridStringId.MenuColumnAutoFilterRowHide => "Otomatik filtre satırını gizle",
        GridStringId.MenuGroupPanelShow => "Gruplama panelini göster",
        GridStringId.MenuGroupPanelHide => "Gruplama panelini gizle",
        GridStringId.MenuColumnFilterMode => "Filtre modu",
        _ => base.GetLocalizedString(id)
    };
}
