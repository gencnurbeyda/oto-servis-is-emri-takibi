using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using OtoServis.Business.Guvenlik;
using OtoServis.Business.Yardimcilar;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.UI.Altyapi;
using OtoServis.UI.Formlar;

namespace OtoServis.UI.Moduller;

/// <summary>
/// İş Emirleri ekranı — sistemin kalbi.
///  - Durum ve tarih aralığına göre süzülebilen liste.
///  - Tahmini teslim tarihi geçmiş açık işler "⚠ Gecikti" ile işaretlenir.
///  - Usta giriş yaptıysa varsayılan olarak yalnızca kendisine atanan işleri görür.
///  - "Detay" ile iş emri penceresi açılır (kalem ekleme, durum değiştirme...).
/// İş emri SİLİNMEZ; gerekirse "İptal Edildi" durumuna alınır (kayıt izi kalsın diye).
/// </summary>
public sealed class IsEmriModulu : KayitListesiModulu<IsEmri>
{
    private const string GecikmeAlani = "Gecikme";

    // Filtre seçenekleri: null = açık işler, "Tümü" ayrı.
    private sealed record DurumFiltresi(string Ad, IsEmriDurumu? Durum, bool SadeceAcik)
    {
        public override string ToString() => Ad;
    }

    private sealed record TarihFiltresi(string Ad, int? GunSayisi)
    {
        public override string ToString() => Ad;
    }

    private readonly ComboBoxEdit _cmbDurum = new();
    private readonly ComboBoxEdit _cmbTarih = new();
    private readonly CheckEdit _chkBenim = new() { Text = "Sadece bana atananlar" };

    public override string Baslik => "İş Emirleri";

    /// <summary>Yeni iş emri açmak: yönetici ve servis danışmanı.</summary>
    protected override bool DegisiklikYapabilir =>
        Oturum.AktifKullanici?.Rol is PersonelRolu.Yonetici or PersonelRolu.ServisDanismani;

    /// <summary>Var olanı açmak: herkes (usta kalem ekler, durum günceller).</summary>
    protected override bool AcabilirMi => true;

    protected override bool SilebilirMi => false;

    protected override string DuzenleMetni => "Detay";

    public IsEmriModulu()
    {
        FiltreCubuguOlustur();

        Gorunum.Sutun(nameof(IsEmri.IsEmriNo), "İş Emri No", genislik: 100);
        Gorunum.Sutun(nameof(IsEmri.AcilisTarihi), "Açılış", "dd.MM.yyyy HH:mm", 110);
        Gorunum.Sutun("Arac.Plaka", "Plaka", genislik: 85);
        Gorunum.Sutun("Arac.Musteri.GorunenAd", "Müşteri");
        Gorunum.Sutun(nameof(IsEmri.Durum), "Durum", genislik: 115);
        Gorunum.Sutun("Usta.AdSoyad", "Usta", genislik: 110);
        Gorunum.Sutun(nameof(IsEmri.TahminiTeslimTarihi), "Tahmini Teslim", "dd.MM.yyyy", 95);

        var gecikme = Gorunum.Sutun(GecikmeAlani, "Uyarı", genislik: 80);
        gecikme.UnboundDataType = typeof(string);
        Gorunum.CustomUnboundColumnData += (_, e) =>
        {
            if (e.Column.FieldName == GecikmeAlani && e.IsGetData && e.Row is IsEmri i)
                e.Value = DurumGorunumu.GecikmisMi(i) ? "⚠ Gecikti" : string.Empty;
        };

        Gorunum.Sutun(nameof(IsEmri.GenelToplam), "Tutar (KDV dahil)", "c2", 110, HorzAlignment.Far);

        // Durum hücresi kendi rengiyle, gecikme uyarısı kırmızıyla yazılır (yazı + renk birlikte).
        Gorunum.RowCellStyle += (_, e) =>
        {
            if (Gorunum.GetRow(e.RowHandle) is not IsEmri isEmri) return;
            if (e.Column.FieldName == nameof(IsEmri.Durum))
            {
                e.Appearance.ForeColor = DurumGorunumu.Renk(isEmri.Durum);
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
            else if (e.Column.FieldName == GecikmeAlani)
            {
                e.Appearance.ForeColor = Color.FromArgb(0xC6, 0x28, 0x28);
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
        };

        Gorunum.Columns[nameof(IsEmri.AcilisTarihi)].SortOrder = ColumnSortOrder.Descending;
    }

    private void FiltreCubuguOlustur()
    {
        var cubuk = new PanelControl { Dock = DockStyle.Top, Height = 40, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };

        var lblDurum = new LabelControl { Text = "Durum:", Location = new Point(10, 12) };
        _cmbDurum.Location = new Point(60, 8);
        _cmbDurum.Width = 170;
        _cmbDurum.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbDurum.Properties.Items.Add(new DurumFiltresi("Açık işler", null, true));
        _cmbDurum.Properties.Items.Add(new DurumFiltresi("Tümü", null, false));
        foreach (var secenek in EnumYardimcisi.Secenekler<IsEmriDurumu>())
            _cmbDurum.Properties.Items.Add(new DurumFiltresi(secenek.Ad, secenek.Deger, false));
        _cmbDurum.SelectedIndex = 0;

        var lblTarih = new LabelControl { Text = "Açılış:", Location = new Point(250, 12) };
        _cmbTarih.Location = new Point(295, 8);
        _cmbTarih.Width = 140;
        _cmbTarih.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        _cmbTarih.Properties.Items.AddRange(new object[]
        {
            new TarihFiltresi("Tüm zamanlar", null),
            new TarihFiltresi("Son 7 gün", 7),
            new TarihFiltresi("Son 30 gün", 30),
            new TarihFiltresi("Son 90 gün", 90),
            new TarihFiltresi("Son 1 yıl", 365)
        });
        _cmbTarih.SelectedIndex = 0;

        _chkBenim.Location = new Point(455, 9);
        _chkBenim.Width = 190;
        // Usta ise varsayılan olarak yalnızca kendi işlerini görür; diğer roller için bu kutu gereksiz.
        var ustaMi = Oturum.AktifKullanici?.Rol == PersonelRolu.Usta;
        _chkBenim.Visible = ustaMi;
        _chkBenim.Checked = ustaMi;

        _cmbDurum.SelectedIndexChanged += async (_, _) => await YenileAsync();
        _cmbTarih.SelectedIndexChanged += async (_, _) => await YenileAsync();
        _chkBenim.CheckedChanged += async (_, _) => await YenileAsync();

        cubuk.Controls.AddRange([lblDurum, _cmbDurum, lblTarih, _cmbTarih, _chkBenim]);
        Controls.Add(cubuk); // Sonradan eklenen üste yerleşir: filtreler araç çubuğunun üstünde.
    }

    protected override async Task<List<IsEmri>> VerileriGetirAsync()
    {
        var durum = _cmbDurum.SelectedItem as DurumFiltresi;
        var tarih = _cmbTarih.SelectedItem as TarihFiltresi;
        DateTime? baslangic = tarih?.GunSayisi is { } gun ? DateTime.Today.AddDays(-gun) : null;

        var liste = await Servisler.IsEmri.ListeleAsync(durum?.Durum, baslangic);

        if (durum?.SadeceAcik == true)
            liste = liste.Where(i => i.DuzenlenebilirMi).ToList();
        if (_chkBenim.Checked && Oturum.AktifKullanici is { } ben)
            liste = liste.Where(i => i.UstaId == ben.Id).ToList();

        return liste;
    }

    protected override bool DuzenlemeFormunuAc(IsEmri? kayit)
    {
        int isEmriId;
        if (kayit is null)
        {
            using var yeni = new YeniIsEmriFormu();
            if (yeni.ShowDialog(FindForm()) != DialogResult.OK || yeni.OlusturulanId is not { } id)
                return false;
            isEmriId = id; // Yeni açılan iş emrinin detayı hemen gösterilir (kalem eklemeye devam).
        }
        else
        {
            isEmriId = kayit.Id;
        }

        using var detay = new IsEmriDetayFormu(isEmriId);
        detay.ShowDialog(FindForm());
        return true; // Detayda değişiklik olmuş olabilir: liste her durumda yenilenir.
    }

    protected override Task KaydiSilAsync(IsEmri kayit) =>
        throw new NotSupportedException("İş emri silinmez, iptal edilir.");

    protected override string KayitTanimi(IsEmri kayit) => $"{kayit.IsEmriNo} numaralı iş emri";
}
