using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Exceptions;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Parça ekleme / düzenleme penceresi.
/// Stok miktarı burada DEĞİŞTİRİLMEZ: yeni parçada stok 0 başlar, artış "Stok Girişi" ile,
/// azalış iş emrine parça eklenince olur. Böylece stok her zaman izlenebilir kalır.
/// </summary>
public sealed class ParcaDuzenleFormu : DuzenlemeFormuTabani
{
    private readonly Parca? _mevcut;

    private readonly TextEdit _txtStokKodu = Metin(30, "ör. FRN-001");
    private readonly TextEdit _txtAd = Metin(100);
    private readonly TextEdit _txtMarka = Metin(50);
    private readonly LookUpEdit _lkpKategori = new();
    private readonly SpinEdit _spnAlis = Sayi(0, 1_000_000, ondalik: true);
    private readonly SpinEdit _spnSatis = Sayi(0, 1_000_000, ondalik: true);
    private readonly SpinEdit _spnKritik = Sayi(0, 10_000);
    private readonly LabelControl _lblKar = new();

    public ParcaDuzenleFormu(Parca? mevcut, IReadOnlyList<ParcaKategori> kategoriler)
        : base(mevcut is null ? "Yeni Parça" : $"Parça Düzenle — {mevcut.StokKodu}")
    {
        _mevcut = mevcut;
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Parca);

        _lkpKategori.Properties.DataSource = kategoriler;
        _lkpKategori.Properties.ValueMember = nameof(ParcaKategori.Id);
        _lkpKategori.Properties.DisplayMember = nameof(ParcaKategori.Ad);
        _lkpKategori.Properties.Columns.Add(new LookUpColumnInfo(nameof(ParcaKategori.Ad), "Kategori"));
        _lkpKategori.Properties.ShowHeader = false;
        _lkpKategori.Properties.NullText = "Kategori seçin...";

        _spnAlis.Properties.EditMask = _spnSatis.Properties.EditMask = "c2";

        // Kâr oranı canlı olarak gösterilir: kullanıcı fiyat yazarken sonucu görür.
        _spnAlis.EditValueChanged += (_, _) => KariGoster();
        _spnSatis.EditValueChanged += (_, _) => KariGoster();

        Alan("Stok kodu", _txtStokKodu, zorunlu: true);
        Alan("Parça adı", _txtAd, zorunlu: true);
        Alan("Marka", _txtMarka);
        Alan("Kategori", _lkpKategori, zorunlu: true);
        Alan("Alış fiyatı", _spnAlis, zorunlu: true);
        Alan("Satış fiyatı", _spnSatis, zorunlu: true);
        Alan("Birim kâr", _lblKar);
        Alan("Kritik stok seviyesi", _spnKritik, zorunlu: true);
        if (mevcut is not null)
            Alan("Mevcut stok", new LabelControl { Text = $"{mevcut.StokMiktari} adet (stok girişi ile değişir)" });
        YerlesimiTamamla();

        _lkpKategori.EditValue = mevcut?.KategoriId;
        _spnKritik.Value = mevcut?.KritikStokSeviyesi ?? 5;
        if (mevcut is not null)
        {
            _txtStokKodu.Text = mevcut.StokKodu;
            _txtAd.Text = mevcut.Ad;
            _txtMarka.Text = mevcut.Marka;
            _spnAlis.Value = mevcut.AlisFiyati;
            _spnSatis.Value = mevcut.SatisFiyati;
        }
        KariGoster();
    }

    private void KariGoster()
    {
        var kar = _spnSatis.Value - _spnAlis.Value;
        var oran = _spnAlis.Value > 0 ? kar / _spnAlis.Value : 0;
        _lblKar.Text = kar < 0
            ? "⚠ Satış fiyatı alış fiyatından düşük"
            : $"{kar:c2}  (%{oran * 100:0})";
    }

    protected override async Task KaydetAsync()
    {
        if (_lkpKategori.EditValue is not int kategoriId)
            throw new IsKuraliException("Lütfen bir kategori seçin.");

        var parca = new Parca
        {
            Id = _mevcut?.Id ?? 0,
            OlusturmaTarihi = _mevcut?.OlusturmaTarihi ?? DateTime.Now,
            StokKodu = _txtStokKodu.Text,
            Ad = _txtAd.Text,
            Marka = string.IsNullOrWhiteSpace(_txtMarka.Text) ? null : _txtMarka.Text.Trim(),
            KategoriId = kategoriId,
            AlisFiyati = _spnAlis.Value,
            SatisFiyati = _spnSatis.Value,
            KritikStokSeviyesi = (int)_spnKritik.Value
        };

        await Servisler.Parca.KaydetAsync(parca);
    }
}
