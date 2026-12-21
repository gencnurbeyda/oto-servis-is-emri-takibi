using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OtoServis.Entities.Concrete;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// İş emrine işçilik ekleme penceresi: yapılan iş, süre (saat) ve ücret.
/// Usta seçilince ustanın kayıtlı saatlik ücreti otomatik gelir; istenirse değiştirilebilir.
/// Tutar = Saat × Saatlik Ücret (IscilikKalemi.ToplamTutar()).
/// </summary>
public sealed class IscilikKalemiFormu : DuzenlemeFormuTabani
{
    private readonly int _isEmriId;
    private readonly TextEdit _txtAciklama = Metin(200, "ör. Ön fren balatası değişimi");
    private readonly LookUpEdit _lkpUsta = new();
    private readonly SpinEdit _spnSaat = Sayi(0.25m, 200, ondalik: true);
    private readonly SpinEdit _spnUcret = Sayi(0, 100_000, ondalik: true);
    private readonly LabelControl _lblTutar = new();
    private List<Personel> _ustalar = [];

    public IscilikKalemiFormu(int isEmriId, int? varsayilanUstaId) : base("İşçilik Ekle", 520)
    {
        _isEmriId = isEmriId;
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Personel);

        _lkpUsta.Properties.ValueMember = nameof(Personel.Id);
        _lkpUsta.Properties.DisplayMember = nameof(Personel.AdSoyad);
        _lkpUsta.Properties.Columns.Add(new LookUpColumnInfo(nameof(Personel.AdSoyad), "Usta"));
        _lkpUsta.Properties.Columns.Add(new LookUpColumnInfo(nameof(Personel.UzmanlikAlani), "Uzmanlık"));
        _lkpUsta.Properties.Columns.Add(new LookUpColumnInfo(nameof(Personel.SaatlikUcret), "Ücret") { FormatType = DevExpress.Utils.FormatType.Numeric, FormatString = "c2" });
        _lkpUsta.Properties.NullText = "Usta seçin...";

        _spnSaat.Properties.Increment = 0.5m;
        _spnSaat.Value = 1;
        _spnUcret.Properties.EditMask = "c2";

        _lkpUsta.EditValueChanged += (_, _) =>
        {
            // Ustanın kayıtlı ücreti önerilir.
            if (_ustalar.FirstOrDefault(u => Equals(u.Id, _lkpUsta.EditValue)) is { } usta)
                _spnUcret.Value = usta.SaatlikUcret;
        };
        _spnSaat.EditValueChanged += (_, _) => TutariGoster();
        _spnUcret.EditValueChanged += (_, _) => TutariGoster();

        Alan("Yapılan iş", _txtAciklama, zorunlu: true);
        Alan("Usta", _lkpUsta);
        Alan("Süre (saat)", _spnSaat, zorunlu: true);
        Alan("Saatlik ücret", _spnUcret, zorunlu: true);
        Alan("Tutar", _lblTutar);
        YerlesimiTamamla();
        TutariGoster();

        Shown += async (_, _) =>
        {
            try
            {
                _ustalar = await Servisler.Personel.UstalarAsync();
                _lkpUsta.Properties.DataSource = _ustalar;
                _lkpUsta.EditValue = varsayilanUstaId; // İş emrinin ustası varsayılan seçilir.
                _txtAciklama.Focus();
            }
            catch (Exception ex) { Mesaj.Hata(ex); }
        };
    }

    private void TutariGoster() =>
        _lblTutar.Text = $"{_spnSaat.Value * _spnUcret.Value:c2} (KDV hariç)";

    protected override Task KaydetAsync() =>
        Servisler.IsEmri.IscilikEkleAsync(
            _isEmriId,
            _txtAciklama.Text,
            _spnSaat.Value,
            _lkpUsta.EditValue as int?,
            _spnUcret.Value);
}
