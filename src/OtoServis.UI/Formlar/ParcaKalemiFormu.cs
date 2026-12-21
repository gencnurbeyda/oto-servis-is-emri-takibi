using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Exceptions;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// İş emrine parça ekleme penceresi.
/// Parça seçilince stok ve fiyat görünür; kaydedilince stok OTOMATİK düşer (iş kuralı serviste).
/// Stoktan fazla miktar istenirse servis "Yetersiz stok" hatası verir ve hiçbir şey kaydedilmez.
/// </summary>
public sealed class ParcaKalemiFormu : DuzenlemeFormuTabani
{
    private readonly int _isEmriId;
    private readonly LookUpEdit _lkpParca = new();
    private readonly SpinEdit _spnMiktar = Sayi(1, 1000);
    private readonly LabelControl _lblBilgi = new();
    private List<Parca> _parcalar = [];

    public ParcaKalemiFormu(int isEmriId) : base("Parça Ekle", 560)
    {
        _isEmriId = isEmriId;
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Parca);

        _lkpParca.Properties.ValueMember = nameof(Parca.Id);
        _lkpParca.Properties.DisplayMember = nameof(Parca.Ad);
        _lkpParca.Properties.Columns.Add(new LookUpColumnInfo(nameof(Parca.StokKodu), "Stok Kodu", 70));
        _lkpParca.Properties.Columns.Add(new LookUpColumnInfo(nameof(Parca.Ad), "Parça", 150));
        _lkpParca.Properties.Columns.Add(new LookUpColumnInfo(nameof(Parca.StokMiktari), "Stok", 40));
        _lkpParca.Properties.Columns.Add(new LookUpColumnInfo(nameof(Parca.SatisFiyati), "Fiyat", 70) { FormatType = DevExpress.Utils.FormatType.Numeric, FormatString = "c2" });
        _lkpParca.Properties.NullText = "Parça adı veya stok kodu yazın...";
        _lkpParca.Properties.SearchMode = SearchMode.AutoFilter;
        _lkpParca.Properties.AutoSearchColumnIndex = 1;
        _lkpParca.Properties.PopupWidth = 420;
        _lkpParca.Properties.DropDownRows = 12;
        _spnMiktar.Value = 1;

        _lkpParca.EditValueChanged += (_, _) => BilgiGuncelle();
        _spnMiktar.EditValueChanged += (_, _) => BilgiGuncelle();

        Alan("Parça", _lkpParca, zorunlu: true);
        Alan("Miktar", _spnMiktar, zorunlu: true);
        Alan(" ", _lblBilgi);
        YerlesimiTamamla();

        Shown += async (_, _) =>
        {
            try
            {
                _parcalar = await Servisler.Parca.ListeleAsync();
                _lkpParca.Properties.DataSource = _parcalar;
                _lkpParca.Focus();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        };
    }

    private Parca? SeciliParca => _parcalar.FirstOrDefault(p => Equals(p.Id, _lkpParca.EditValue));

    private void BilgiGuncelle()
    {
        if (SeciliParca is not { } p)
        {
            _lblBilgi.Text = string.Empty;
            return;
        }

        var miktar = (int)_spnMiktar.Value;
        var tutar = p.SatisFiyati * miktar;
        _lblBilgi.Text = miktar > p.StokMiktari
            ? $"⚠ Stokta yalnızca {p.StokMiktari} adet var."
            : $"Stok: {p.StokMiktari} adet  ·  Tutar: {tutar:c2} (KDV hariç)";
        _lblBilgi.Appearance.ForeColor = miktar > p.StokMiktari ? Color.FromArgb(0xC6, 0x28, 0x28) : Color.Empty;
    }

    protected override Task KaydetAsync()
    {
        if (_lkpParca.EditValue is not int parcaId)
            throw new IsKuraliException("Lütfen bir parça seçin.");
        return Servisler.IsEmri.ParcaEkleAsync(_isEmriId, parcaId, (int)_spnMiktar.Value);
    }
}
