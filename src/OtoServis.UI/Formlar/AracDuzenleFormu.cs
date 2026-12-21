using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Araç ekleme / düzenleme penceresi.
/// Aracın sahibi bir açılır listeden (LookUpEdit) seçilir; listede ad ve telefona göre arama yapılabilir.
/// </summary>
public sealed class AracDuzenleFormu : DuzenlemeFormuTabani
{
    private readonly Arac? _mevcut;

    private readonly LookUpEdit _lkpMusteri = new();
    private readonly TextEdit _txtPlaka = Metin(12, "34 ABC 123");
    private readonly TextEdit _txtMarka = Metin(50);
    private readonly TextEdit _txtModel = Metin(50);
    private readonly SpinEdit _spnYil = Sayi(1950, DateTime.Now.Year + 1);
    private readonly ComboBoxEdit _cmbYakit;
    private readonly TextEdit _txtRenk = Metin(30);
    private readonly SpinEdit _spnKm = Sayi(0, 3_000_000);
    private readonly TextEdit _txtSasi = Metin(17, "17 karakter (isteğe bağlı)");

    public AracDuzenleFormu(Arac? mevcut, IReadOnlyList<Musteri> musteriler, int? varsayilanMusteriId = null)
        : base(mevcut is null ? "Yeni Araç" : $"Araç Düzenle — {mevcut.Plaka}")
    {
        _mevcut = mevcut;
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Arac);

        // LookUpEdit: Ekranda müşterinin adı görünür (DisplayMember), arka planda Id'si tutulur (ValueMember).
        _lkpMusteri.Properties.DataSource = musteriler;
        _lkpMusteri.Properties.ValueMember = nameof(Musteri.Id);
        _lkpMusteri.Properties.DisplayMember = nameof(Musteri.GorunenAd);
        _lkpMusteri.Properties.Columns.Add(new LookUpColumnInfo(nameof(Musteri.GorunenAd), "Müşteri"));
        _lkpMusteri.Properties.Columns.Add(new LookUpColumnInfo(nameof(Musteri.Telefon), "Telefon"));
        _lkpMusteri.Properties.NullText = "Müşteri seçin...";
        _lkpMusteri.Properties.SearchMode = SearchMode.AutoFilter;
        _lkpMusteri.Properties.ShowHeader = true;
        _lkpMusteri.Properties.DropDownRows = 10;

        _cmbYakit = EnumListesi(mevcut?.YakitTipi ?? YakitTipi.Benzin);
        _spnYil.Properties.EditMask = "d"; // Yıl "2.026" değil "2026" görünsün (binlik ayırıcı yok).
        _spnYil.Value = mevcut?.ModelYili ?? DateTime.Now.Year;

        Alan("Araç sahibi", _lkpMusteri, zorunlu: true);
        Alan("Plaka", _txtPlaka, zorunlu: true);
        Alan("Marka", _txtMarka, zorunlu: true);
        Alan("Model", _txtModel, zorunlu: true);
        Alan("Model yılı", _spnYil, zorunlu: true);
        Alan("Yakıt tipi", _cmbYakit, zorunlu: true);
        Alan("Renk", _txtRenk);
        Alan("Kilometre", _spnKm, zorunlu: true);
        Alan("Şasi no (VIN)", _txtSasi);
        YerlesimiTamamla();

        _lkpMusteri.EditValue = mevcut?.MusteriId ?? varsayilanMusteriId;
        if (mevcut is not null)
        {
            _txtPlaka.Text = mevcut.Plaka;
            _txtMarka.Text = mevcut.Marka;
            _txtModel.Text = mevcut.Model;
            _txtRenk.Text = mevcut.Renk;
            _spnKm.Value = mevcut.Kilometre;
            _txtSasi.Text = mevcut.SasiNo;
        }
    }

    protected override async Task KaydetAsync()
    {
        var arac = new Arac
        {
            Id = _mevcut?.Id ?? 0,
            OlusturmaTarihi = _mevcut?.OlusturmaTarihi ?? DateTime.Now,
            MusteriId = _lkpMusteri.EditValue is int musteriId ? musteriId : 0,
            Plaka = _txtPlaka.Text,
            Marka = _txtMarka.Text,
            Model = _txtModel.Text,
            ModelYili = (int)_spnYil.Value,
            YakitTipi = SeciliEnum<YakitTipi>(_cmbYakit),
            Renk = string.IsNullOrWhiteSpace(_txtRenk.Text) ? null : _txtRenk.Text.Trim(),
            Kilometre = (int)_spnKm.Value,
            SasiNo = _txtSasi.Text
        };

        await Servisler.Arac.KaydetAsync(arac);
    }
}
