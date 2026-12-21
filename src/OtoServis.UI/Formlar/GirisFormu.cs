using DevExpress.XtraEditors;
using OtoServis.Business.Kurulum;
using OtoServis.DataAccess.Ayarlar;
using OtoServis.Entities.Exceptions;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Uygulamanın ilk ekranı.
///
/// Açılışta sırasıyla:
///   1) Veritabanına bağlanır ve tabloları hazırlar (migration).
///   2) Hiç personel yoksa "İlk Kurulum" ekranını açar (ilk yönetici hesabı).
///   3) Aksi halde kullanıcı adı/şifre ile giriş bekler.
///
/// Giriş başarılı olursa DialogResult = OK ile kapanır; Program.cs ana formu açar.
///
/// "partial": Bu sınıfın diğer yarısı GirisFormu.Designer.cs dosyasındadır
/// (kontrollerin oluşturulması ve yerleşimi). Biz burada yalnızca davranışı yazarız.
/// </summary>
public partial class GirisFormu : XtraForm
{
    // Kaba kuvvet (brute force) denemelerini yavaşlatmak için:
    // Art arda bu kadar hatalı girişten sonra düğme bir süre kilitlenir.
    private const int AzamiHataliDeneme = 5;
    private const int KilitSuresiSaniye = 30;
    private int _hataliDeneme;

    private bool _veritabaniHazir;

    public GirisFormu()
    {
        InitializeComponent();

        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Arac);
        picLogo.SvgImage = Ikonlar.Getir(Ikonlar.Arac);
        btnGiris.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kilit);
        btnGiris.ImageOptions.SvgImageSize = new Size(18, 18);
        btnGiris.Enabled = false; // Veritabanı hazır olana kadar giriş yapılamaz.
    }

    /// <summary>
    /// Form ekranda göründükten SONRA çalışır (Load'dan farkı: kullanıcı boş bir ekran beklemez,
    /// form görünür ve "bağlanılıyor" yazısını görür).
    /// "async void" yalnızca olay (event) metotlarında kullanılır.
    /// </summary>
    private async void GirisFormu_Shown(object? sender, EventArgs e) => await VeritabaniniHazirlaAsync();

    private async Task VeritabaniniHazirlaAsync()
    {
        lnkTekrar.Visible = false;

        // Program yeni kurulduysa bağlantı bilgisi yoktur: Bu bir hata değil, ilk adımdır.
        // Hata kutusu göstermek yerine doğrudan ayar penceresi açılır.
        if (!UygulamaAyarlari.BaglantiTanimliMi)
        {
            MesgulModu(false, "Veritabanı bağlantı ayarları girilmemiş.");
            lnkTekrar.Visible = true;
            using var ayarlar = new BaglantiAyarlariFormu();
            if (ayarlar.ShowDialog(this) != DialogResult.OK)
                return;
        }

        MesgulModu(true, "Veritabanına bağlanılıyor...");
        try
        {
            await VeritabaniHazirlayici.HazirlaAsync();
            _veritabaniHazir = true;

            if (await Servisler.Kimlik.IlkKurulumGerekliMiAsync())
            {
                // Sistemde hiç personel yok: İlk yönetici hesabı oluşturulmalı.
                using var kurulum = new IlkKurulumFormu();
                DialogResult = kurulum.ShowDialog(this) == DialogResult.OK
                    ? DialogResult.OK      // Kurulum formu yöneticiyle giriş de yaptı.
                    : DialogResult.Cancel; // Kullanıcı kurulumdan vazgeçti, uygulama kapanır.
                return;
            }

            MesgulModu(false, "Veritabanı bağlantısı hazır.");
            txtKullanici.Focus();
        }
        catch (Exception ex)
        {
            _veritabaniHazir = false;
            MesgulModu(false, "Veritabanına bağlanılamadı.");
            lnkTekrar.Visible = true;
            Mesaj.Hata(ex);
        }
    }

    private async void btnGiris_Click(object? sender, EventArgs e)
    {
        lblHata.Text = string.Empty;
        MesgulModu(true, "Giriş yapılıyor...");
        try
        {
            await Servisler.Kimlik.GirisYapAsync(txtKullanici.Text, txtSifre.Text);
            DialogResult = DialogResult.OK; // Form kapanır, Program.cs ana formu açar.
        }
        catch (IsKuraliException ex)
        {
            // Beklenen hata (yanlış şifre, pasif hesap...): Mesaj kutusu yerine form üzerinde gösterilir.
            MesgulModu(false, "Veritabanı bağlantısı hazır.");
            lblHata.Text = ex.Message;
            txtSifre.Text = string.Empty;
            txtSifre.Focus();
            await HataliDenemeyiIsleAsync();
        }
        catch (Exception ex)
        {
            MesgulModu(false, "Giriş yapılamadı.");
            Mesaj.Hata(ex);
        }
    }

    /// <summary>
    /// Art arda 5 hatalı girişten sonra düğmeyi 30 saniye kilitler ve geri sayım gösterir.
    /// Task.Delay arayüzü dondurmaz (Thread.Sleep'in aksine): Form bu sırada hareket ettirilebilir.
    /// </summary>
    private async Task HataliDenemeyiIsleAsync()
    {
        _hataliDeneme++;
        if (_hataliDeneme < AzamiHataliDeneme)
            return;

        btnGiris.Enabled = false;
        for (var kalan = KilitSuresiSaniye; kalan > 0 && !IsDisposed; kalan--)
        {
            lblHata.Text = $"Çok fazla hatalı deneme. {kalan} saniye sonra tekrar deneyebilirsiniz.";
            await Task.Delay(1000);
        }
        if (IsDisposed) return;

        _hataliDeneme = 0;
        lblHata.Text = string.Empty;
        btnGiris.Enabled = _veritabaniHazir;
    }

    /// <summary>İşlem sürerken düğmeyi pasifleştirir ve ilerleme çubuğunu gösterir.</summary>
    private void MesgulModu(bool mesgul, string durum)
    {
        prgBekleme.Visible = mesgul;
        btnGiris.Enabled = !mesgul && _veritabaniHazir && _hataliDeneme < AzamiHataliDeneme;
        txtKullanici.Enabled = txtSifre.Enabled = !mesgul;
        lblDurum.Text = durum;
        UseWaitCursor = mesgul;
    }

    private async void lnkTekrar_HyperlinkClick(object? sender, DevExpress.Utils.HyperlinkClickEventArgs e) =>
        await VeritabaniniHazirlaAsync();

    /// <summary>
    /// Bağlantı ayarları penceresini açar. Kaydedilirse veritabanı hazırlığı yeni ayarlarla tekrarlanır.
    /// Özellikle program yeni bir bilgisayara kurulduğunda (ayar dosyası yokken) ilk adım budur.
    /// </summary>
    private async void lnkAyarlar_HyperlinkClick(object? sender, DevExpress.Utils.HyperlinkClickEventArgs e)
    {
        using var form = new BaglantiAyarlariFormu();
        if (form.ShowDialog(this) == DialogResult.OK)
            await VeritabaniniHazirlaAsync();
    }

    private void chkSifreGoster_CheckedChanged(object? sender, EventArgs e) =>
        txtSifre.Properties.UseSystemPasswordChar = !chkSifreGoster.Checked;

    /// <summary>Şifre yazılırken Caps Lock açıksa uyarı gösterir (yanlış şifrenin en sık sebebi).</summary>
    private void txtSifre_KeyUp(object? sender, KeyEventArgs e) =>
        lblCapsLock.Visible = Control.IsKeyLocked(Keys.CapsLock);
}
