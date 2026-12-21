using System.Data.Common;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using OtoServis.Business.Guvenlik;
using OtoServis.DataAccess.Ayarlar;
using OtoServis.Entities.Enums;
using OtoServis.UI.Altyapi;
using OtoServis.UI.Moduller;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Giriş yapıldıktan sonra açılan ana pencere.
///
/// Yapı:
///   - Üstte Ribbon menü (Office programlarındaki gibi sekmeli menü).
///   - Ortada "modül" alanı: Hangi düğmeye basıldıysa o ekran (UserControl) gösterilir.
///   - Altta durum çubuğu: Giriş yapan kullanıcı, rolü, veritabanı ve saat.
///
/// Neden her ekran ayrı bir form değil de modül?
/// Kullanıcı tek pencerede kalır, ekranlar arasında hızlı geçer; açık pencereler birbirinin
/// arkasında kaybolmaz. Bir modül ilk açıldığında oluşturulur, sonra bellekte tutulur.
/// </summary>
public partial class AnaForm : RibbonForm
{
    /// <summary>Bir modülün nasıl oluşturulacağı ve hangi rollerin görebileceği.</summary>
    private sealed record ModulKaydi(Func<ModulTabani> Olustur, PersonelRolu[] IzinliRoller);

    private static readonly PersonelRolu[] TumRoller =
        [PersonelRolu.Yonetici, PersonelRolu.ServisDanismani, PersonelRolu.Usta];
    private static readonly PersonelRolu[] OnBuro =
        [PersonelRolu.Yonetici, PersonelRolu.ServisDanismani];

    private readonly Dictionary<BarCheckItem, ModulKaydi> _modulKayitlari;
    private readonly Dictionary<BarCheckItem, ModulTabani> _olusturulanModuller = new();
    private ModulTabani? _aktifModul;

    /// <summary>
    /// "Oturumu Kapat" ile mi kapandı? Program.cs buna bakar:
    /// true ise giriş ekranına döner, false ise (pencere X ile kapatıldıysa) uygulama biter.
    /// </summary>
    public bool OturumKapatildi { get; private set; }

    public AnaForm()
    {
        InitializeComponent();

        // Ribbon düğmesi -> modül eşleşmesi. Yeni bir modül eklemek için buraya bir satır eklemek yeterli.
        // (Henüz yazılmamış modüller geçici "HazirlaniyorModulu" ile gösterilir.)
        _modulKayitlari = new()
        {
            [bciPano] = new(() => new HazirlaniyorModulu("Gösterge Paneli"), TumRoller),
            [bciIsEmirleri] = new(() => new HazirlaniyorModulu("İş Emirleri"), TumRoller),
            [bciMusteriler] = new(() => new HazirlaniyorModulu("Müşteriler"), OnBuro),
            [bciAraclar] = new(() => new HazirlaniyorModulu("Araçlar"), OnBuro),
            [bciParcalar] = new(() => new HazirlaniyorModulu("Parça ve Stok"), TumRoller),
            [bciPersonel] = new(() => new HazirlaniyorModulu("Personel"), [PersonelRolu.Yonetici]),
        };

        foreach (var dugme in _modulKayitlari.Keys)
            dugme.ItemClick += ModulDugmesi_ItemClick;

        IkonlariAyarla();
        OturumBilgileriniGoster();
        YetkileriUygula();
        tmrSaat.Start();
        tmrSaat_Tick(null, EventArgs.Empty);
    }

    private void IkonlariAyarla()
    {
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Arac);
        bciPano.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Pano);
        bciIsEmirleri.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.IsEmri);
        bciMusteriler.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Musteri);
        bciAraclar.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Arac);
        bciParcalar.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Parca);
        bciPersonel.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Personel);
        bbiYeni.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Ekle);
        bbiYenile.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Yenile);
        bbiSifreDegistir.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Anahtar);
        bbiCikis.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Cikis);
        bbiHakkinda.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Hakkinda);
        siKullanici.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kullanici);
        siVeritabani.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Veritabani);
        siSaat.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Saat);
    }

    private void OturumBilgileriniGoster()
    {
        var kullanici = Oturum.Kullanici;
        siKullanici.Caption = $"{kullanici.AdSoyad} ({kullanici.KullaniciAdi})";
        siRol.Caption = $"Rol: {kullanici.KisiTuru}";
        siVeritabani.Caption = VeritabaniOzeti();
    }

    /// <summary>
    /// Durum çubuğunda hangi sunucu ve veritabanına bağlı olunduğunu gösterir.
    /// Bağlantı dizesi parçalarına ayrılır ve ŞİFRE KISMI GÖSTERİLMEZ.
    /// </summary>
    private static string VeritabaniOzeti()
    {
        try
        {
            var parcalar = new DbConnectionStringBuilder { ConnectionString = UygulamaAyarlari.VeritabaniBaglantisi };
            parcalar.TryGetValue("Host", out var sunucu);
            parcalar.TryGetValue("Database", out var veritabani);
            return $"PostgreSQL: {veritabani} @ {sunucu}";
        }
        catch
        {
            return "PostgreSQL";
        }
    }

    /// <summary>
    /// Rol tabanlı yetkilendirme (arayüz tarafı): Kullanıcının rolünün göremeyeceği modül düğmeleri gizlenir.
    /// Asıl güvenlik yine Business katmanındadır (Oturum.YetkiKontrol); burası yalnızca
    /// kullanıcıyı yapamayacağı işlemlerle karşılaştırmamak içindir.
    /// </summary>
    private void YetkileriUygula()
    {
        var rol = Oturum.Kullanici.Rol;
        foreach (var (dugme, kayit) in _modulKayitlari)
            dugme.Visibility = kayit.IzinliRoller.Contains(rol) ? BarItemVisibility.Always : BarItemVisibility.Never;
    }

    private async void AnaForm_Shown(object? sender, EventArgs e) => await ModulAcAsync(bciPano);

    private async void ModulDugmesi_ItemClick(object? sender, ItemClickEventArgs e)
    {
        if (e.Item is BarCheckItem dugme)
            await ModulAcAsync(dugme);
    }

    /// <summary>
    /// Seçilen modülü ortadaki alanda gösterir.
    /// İlk açılışta modül oluşturulur ve sözlüğe eklenir; sonraki açılışlarda aynı nesne kullanılır.
    /// </summary>
    private async Task ModulAcAsync(BarCheckItem dugme)
    {
        dugme.Checked = true; // Grup içinde (GroupIndex) yalnızca biri seçili kalır.

        if (!_olusturulanModuller.TryGetValue(dugme, out var modul))
        {
            modul = _modulKayitlari[dugme].Olustur();
            _olusturulanModuller[dugme] = modul;
            pnlIcerik.Controls.Add(modul);
        }

        if (ReferenceEquals(modul, _aktifModul))
            return;

        modul.Visible = true;
        modul.BringToFront();
        if (_aktifModul is not null)
            _aktifModul.Visible = false;
        _aktifModul = modul;

        Text = $"{modul.Baslik} — Oto Servis İş Emri Takibi";
        bbiYeni.Enabled = modul.YeniKayitDestekler;

        await AktifModuluYenileAsync();
    }

    private async Task AktifModuluYenileAsync()
    {
        if (_aktifModul is null) return;
        try
        {
            await _aktifModul.YenileAsync();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private async void bbiYenile_ItemClick(object? sender, ItemClickEventArgs e) => await AktifModuluYenileAsync();

    private async void bbiYeni_ItemClick(object? sender, ItemClickEventArgs e)
    {
        if (_aktifModul is not { YeniKayitDestekler: true }) return;
        try
        {
            await _aktifModul.YeniKayitAsync();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void bbiSifreDegistir_ItemClick(object? sender, ItemClickEventArgs e)
    {
        using var form = new SifreDegistirFormu();
        form.ShowDialog(this);
    }

    private void bbiCikis_ItemClick(object? sender, ItemClickEventArgs e)
    {
        if (!Mesaj.Onay("Oturumu kapatmak istediğinize emin misiniz?", "Oturumu Kapat"))
            return;

        OturumKapatildi = true;
        Close();
    }

    private void bbiHakkinda_ItemClick(object? sender, ItemClickEventArgs e) =>
        Mesaj.Bilgi(
            "Oto Servis İş Emri Takibi  —  Sürüm 1.0\n\n" +
            "Fırat Üniversitesi · YMH219 Nesne Tabanlı Programlama dönem projesi\n" +
            "Geliştiren: Nur Beyda GENÇ\n\n" +
            "Teknolojiler: C# / .NET 10 · Windows Forms · DevExpress 26.2 · " +
            "Entity Framework Core · PostgreSQL",
            "Hakkında");

    private void tmrSaat_Tick(object? sender, EventArgs e) =>
        siSaat.Caption = DateTime.Now.ToString("dd MMMM yyyy dddd  HH:mm");

    /// <summary>
    /// Pencere kapanırken: "Oturumu Kapat" ile değil de X ile kapatılıyorsa uygulamadan çıkış onayı istenir.
    /// Her iki durumda da oturum sonlandırılır ve seçilen tema kaydedilir.
    /// </summary>
    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!OturumKapatildi && e.CloseReason == CloseReason.UserClosing &&
            !Mesaj.Onay("Uygulamadan çıkmak istediğinize emin misiniz?", "Çıkış"))
        {
            e.Cancel = true;
            return;
        }

        tmrSaat.Stop();
        TemaAyari.Kaydet();
        Servisler.Kimlik.CikisYap();
    }
}
