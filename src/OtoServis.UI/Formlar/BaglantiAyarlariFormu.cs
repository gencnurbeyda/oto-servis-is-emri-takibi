using System.Data.Common;
using DevExpress.XtraEditors;
using OtoServis.Business.Kurulum;
using OtoServis.DataAccess.Ayarlar;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// PostgreSQL bağlantı bilgilerinin girildiği pencere.
///
/// Neden gerekli? Program setup.exe ile başka bir bilgisayara kurulduğunda ayar dosyası
/// (appsettings.Local.json) yoktur; çünkü içinde şifre olduğu için kurulum paketine KONULMAZ.
/// Kullanıcı bilgileri burada girer, "Bağlantıyı Test Et" ile dener ve kaydeder.
/// Kayıt %APPDATA%\OtoServis\appsettings.Local.json dosyasına yapılır (bkz. UygulamaAyarlari).
///
/// DbConnectionStringBuilder: "Host=...;Port=...;" biçimindeki metni anahtar-değer olarak
/// okuyup yazmamızı sağlar; elle metin birleştirirken yapılabilecek hatalardan (ör. şifrede ';') korur.
/// </summary>
public sealed class BaglantiAyarlariFormu : XtraForm
{
    private readonly TextEdit _txtSunucu = new() { Width = 300 };
    private readonly SpinEdit _spnPort = new() { Width = 300 };
    private readonly TextEdit _txtVeritabani = new() { Width = 300 };
    private readonly TextEdit _txtKullanici = new() { Width = 300 };
    private readonly TextEdit _txtSifre = new() { Width = 300 };
    private readonly LabelControl _lblSonuc = new()
    {
        AutoSizeMode = LabelAutoSizeMode.Vertical,
        Width = 300
    };
    private readonly SimpleButton _btnTest = new() { Text = "Bağlantıyı Test Et", Size = new Size(140, 32) };
    private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet", Size = new Size(90, 32) };
    private readonly SimpleButton _btnIptal = new() { Text = "Vazgeç", Size = new Size(70, 32), DialogResult = DialogResult.Cancel };

    public BaglantiAyarlariFormu()
    {
        Text = "Veritabanı Bağlantı Ayarları";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(344, 446);
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Veritabani);

        _spnPort.Properties.MinValue = 1;
        _spnPort.Properties.MaxValue = 65535;
        _spnPort.Properties.IsFloatValue = false;
        _spnPort.Properties.EditMask = "d";
        _spnPort.Properties.UseMaskAsDisplayFormat = true;
        _txtSifre.Properties.UseSystemPasswordChar = true;

        var y = 16;
        foreach (var (etiket, kutu) in new (string, Control)[]
                 {
                     ("Sunucu (bilgisayar adı veya IP)", _txtSunucu),
                     ("Port", _spnPort),
                     ("Veritabanı adı", _txtVeritabani),
                     ("Kullanıcı adı", _txtKullanici),
                     ("Şifre", _txtSifre)
                 })
        {
            Controls.Add(new LabelControl { Text = etiket, Location = new Point(22, y) });
            kutu.Location = new Point(20, y + 19);
            Controls.Add(kutu);
            y += 56;
        }

        Controls.Add(new LabelControl
        {
            Text = "Veritabanı yoksa ilk açılışta otomatik oluşturulur.",
            Location = new Point(22, y),
            Appearance = { ForeColor = Color.Gray }
        });
        _lblSonuc.Location = new Point(22, y + 26);
        Controls.Add(_lblSonuc);

        _btnTest.Location = new Point(20, 394);
        _btnIptal.Location = new Point(166, 394);
        _btnKaydet.Location = new Point(240, 394);
        _btnTest.Click += async (_, _) => await TestEtAsync();
        _btnKaydet.Click += async (_, _) => await KaydetAsync();
        Controls.AddRange([_btnTest, _btnIptal, _btnKaydet]);

        AcceptButton = _btnKaydet;
        CancelButton = _btnIptal;

        MevcutAyarlariGoster();
    }

    /// <summary>Kayıtlı bağlantı varsa kutuları onunla, yoksa yaygın varsayılanlarla doldurur.</summary>
    private void MevcutAyarlariGoster()
    {
        var b = new DbConnectionStringBuilder();
        try
        {
            b.ConnectionString = UygulamaAyarlari.KayitliBaglanti ?? string.Empty;
        }
        catch (ArgumentException)
        {
            // Dosyadaki metin bozuksa varsayılanlarla devam edilir.
        }

        string Deger(string anahtar, string varsayilan) =>
            b.TryGetValue(anahtar, out var d) && d?.ToString() is { Length: > 0 } s ? s : varsayilan;

        _txtSunucu.Text = Deger("Host", "localhost");
        _spnPort.Value = int.TryParse(Deger("Port", "5432"), out var port) ? port : 5432;
        _txtVeritabani.Text = Deger("Database", "oto_servis");
        _txtKullanici.Text = Deger("Username", "postgres");
        _txtSifre.Text = Deger("Password", string.Empty);
    }

    /// <summary>Kutulardaki bilgilerden bağlantı dizesi üretir; eksik alan varsa uyarır.</summary>
    private string? BaglantiDizesiOlustur()
    {
        if (string.IsNullOrWhiteSpace(_txtSunucu.Text) || string.IsNullOrWhiteSpace(_txtVeritabani.Text) ||
            string.IsNullOrWhiteSpace(_txtKullanici.Text))
        {
            SonucGoster(false, "Sunucu, veritabanı adı ve kullanıcı adı boş bırakılamaz.");
            return null;
        }

        var b = new DbConnectionStringBuilder
        {
            ["Host"] = _txtSunucu.Text.Trim(),
            ["Port"] = (int)_spnPort.Value,
            ["Database"] = _txtVeritabani.Text.Trim(),
            ["Username"] = _txtKullanici.Text.Trim(),
            ["Password"] = _txtSifre.Text
        };
        return b.ConnectionString;
    }

    private async Task<bool> TestEtAsync()
    {
        var baglanti = BaglantiDizesiOlustur();
        if (baglanti is null) return false;

        Mesgul(true);
        try
        {
            await VeritabaniHazirlayici.BaglantiyiDeneAsync(baglanti);
            SonucGoster(true, "✓ Sunucuya bağlanıldı.");
            return true;
        }
        catch (Exception ex)
        {
            SonucGoster(false, "✗ Bağlanılamadı: " + ex.Message);
            return false;
        }
        finally
        {
            Mesgul(false);
        }
    }

    private async Task KaydetAsync()
    {
        // Yanlış bilgiyi kaydetmemek için önce dener; yine de kaydetmek isteyene izin verir.
        if (!await TestEtAsync() &&
            !Mesaj.Onay("Bu bilgilerle sunucuya bağlanılamadı. Yine de kaydedilsin mi?"))
            return;

        var baglanti = BaglantiDizesiOlustur();
        if (baglanti is null) return;

        try
        {
            UygulamaAyarlari.BaglantiyiKaydet(baglanti);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
    }

    private void SonucGoster(bool basarili, string metin)
    {
        _lblSonuc.Appearance.ForeColor = basarili ? Color.SeaGreen : Color.Firebrick;
        _lblSonuc.Text = metin;
    }

    private void Mesgul(bool mesgul)
    {
        _btnTest.Enabled = _btnKaydet.Enabled = !mesgul;
        UseWaitCursor = mesgul;
        if (mesgul) SonucGoster(true, "Bağlanılıyor...");
    }
}
