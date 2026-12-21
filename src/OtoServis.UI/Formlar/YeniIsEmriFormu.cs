using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Exceptions;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Yeni iş emri açma penceresi: araç seçilir, müşterinin şikayeti ve giriş kilometresi yazılır.
/// İsteğe bağlı olarak usta ve tahmini teslim tarihi verilir.
/// Kaydedilince iş emrinin detay penceresi otomatik açılır.
/// </summary>
public sealed class YeniIsEmriFormu : DuzenlemeFormuTabani
{
    /// <summary>
    /// Açılır listede göstermek için aracın düzleştirilmiş hâli.
    /// (LookUpEdit iç içe özellikleri — Arac.Musteri.GorunenAd — sütun olarak gösteremediği için.)
    /// "record": yalnızca veri taşıyan, değiştirilemez küçük sınıf.
    /// </summary>
    private sealed record AracSecenegi(int Id, string Plaka, string Arac, string Musteri, int Kilometre);

    private readonly LookUpEdit _lkpArac = new();
    private readonly MemoEdit _memSikayet = CokSatirliMetin(1000);
    private readonly SpinEdit _spnKm = Sayi(0, 3_000_000);
    private readonly LookUpEdit _lkpUsta = new();
    private readonly DateEdit _dtTahmini = new();
    private readonly LabelControl _lblKmBilgi = new();
    private List<AracSecenegi> _araclar = [];

    /// <summary>Kaydedilen iş emrinin Id'si (modül detay penceresini açmak için kullanır).</summary>
    public int? OlusturulanId { get; private set; }

    public YeniIsEmriFormu() : base("Yeni İş Emri", 560)
    {
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.IsEmri);

        _lkpArac.Properties.ValueMember = nameof(AracSecenegi.Id);
        _lkpArac.Properties.DisplayMember = nameof(AracSecenegi.Plaka);
        _lkpArac.Properties.Columns.Add(new LookUpColumnInfo(nameof(AracSecenegi.Plaka), "Plaka", 70));
        _lkpArac.Properties.Columns.Add(new LookUpColumnInfo(nameof(AracSecenegi.Arac), "Araç", 120));
        _lkpArac.Properties.Columns.Add(new LookUpColumnInfo(nameof(AracSecenegi.Musteri), "Müşteri", 150));
        _lkpArac.Properties.NullText = "Plaka veya müşteri adı yazın...";
        _lkpArac.Properties.SearchMode = SearchMode.AutoFilter;
        _lkpArac.Properties.AutoSearchColumnIndex = 0;
        _lkpArac.Properties.PopupWidth = 420;
        _lkpArac.Properties.DropDownRows = 10;
        _lkpArac.EditValueChanged += (_, _) => AracSecildi();

        _lkpUsta.Properties.ValueMember = nameof(Personel.Id);
        _lkpUsta.Properties.DisplayMember = nameof(Personel.AdSoyad);
        _lkpUsta.Properties.Columns.Add(new LookUpColumnInfo(nameof(Personel.AdSoyad), "Usta"));
        _lkpUsta.Properties.Columns.Add(new LookUpColumnInfo(nameof(Personel.UzmanlikAlani), "Uzmanlık"));
        _lkpUsta.Properties.NullText = "Daha sonra atanacak";
        _lkpUsta.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;

        _dtTahmini.Properties.MinValue = DateTime.Today;
        _dtTahmini.Properties.NullText = "Belirtilmedi";
        _dtTahmini.EditValue = null;

        _memSikayet.Properties.NullValuePrompt = "Müşterinin kendi ifadesiyle: ör. \"Frenlerden ses geliyor, direksiyon titriyor\"";
        _lblKmBilgi.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;

        Alan("Araç", _lkpArac, zorunlu: true);
        Alan("Müşteri şikayeti", _memSikayet, zorunlu: true, yukseklik: 90);
        Alan("Giriş kilometresi", _spnKm, zorunlu: true);
        Alan(" ", _lblKmBilgi);
        Alan("Usta", _lkpUsta);
        Alan("Tahmini teslim", _dtTahmini);
        YerlesimiTamamla();

        Shown += async (_, _) => await ListeleriYukleAsync();
    }

    private async Task ListeleriYukleAsync()
    {
        try
        {
            var araclar = await Servisler.Arac.ListeleAsync();
            _araclar = araclar
                .Select(a => new AracSecenegi(a.Id, a.Plaka, $"{a.Marka} {a.Model}", a.Musteri.GorunenAd, a.Kilometre))
                .ToList();
            _lkpArac.Properties.DataSource = _araclar;
            _lkpUsta.Properties.DataSource = await Servisler.Personel.UstalarAsync();
            _lkpArac.Focus();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    /// <summary>Araç seçilince kilometre kutusu aracın son kilometresiyle doldurulur.</summary>
    private void AracSecildi()
    {
        var secili = _araclar.FirstOrDefault(a => Equals(a.Id, _lkpArac.EditValue));
        if (secili is null) return;
        _spnKm.Value = secili.Kilometre;
        _lblKmBilgi.Text = $"Kayıtlı son kilometre: {secili.Kilometre:N0} (daha düşük girilemez)";
    }

    protected override async Task KaydetAsync()
    {
        if (_lkpArac.EditValue is not int aracId)
            throw new IsKuraliException("Lütfen bir araç seçin.");

        var isEmri = await Servisler.IsEmri.OlusturAsync(
            aracId,
            _memSikayet.Text,
            (int)_spnKm.Value,
            _lkpUsta.EditValue as int?,
            _dtTahmini.EditValue as DateTime?);

        OlusturulanId = isEmri.Id;
    }
}
