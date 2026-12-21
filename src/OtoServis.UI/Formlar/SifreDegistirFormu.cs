using DevExpress.XtraEditors;
using OtoServis.Business.Guvenlik;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Giriş yapmış kullanıcının kendi şifresini değiştirdiği küçük pencere.
///
/// Bu form tasarımcı (Designer) yerine doğrudan kodla oluşturuldu: Yalnızca birkaç kontrol içeriyor
/// ve kodla kurmak, nasıl çalıştığını görmeyi kolaylaştırıyor. İki yöntem de aynı sonucu verir;
/// Designer da arka planda tam olarak bu tür kod üretir (bkz. GirisFormu.Designer.cs).
/// </summary>
public sealed class SifreDegistirFormu : XtraForm
{
    private readonly TextEdit _txtEski = SifreKutusu();
    private readonly TextEdit _txtYeni = SifreKutusu();
    private readonly TextEdit _txtTekrar = SifreKutusu();
    private readonly SimpleButton _btnKaydet = new() { Text = "Şifreyi Değiştir", Size = new Size(140, 32) };
    private readonly SimpleButton _btnIptal = new() { Text = "Vazgeç", Size = new Size(90, 32), DialogResult = DialogResult.Cancel };

    public SifreDegistirFormu()
    {
        Text = "Şifre Değiştir";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(360, 270);
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Anahtar);

        // Etiket + kutu çiftlerini alt alta yerleştir.
        var y = 20;
        foreach (var (etiket, kutu) in new[]
                 {
                     ("Mevcut şifre", _txtEski),
                     ("Yeni şifre", _txtYeni),
                     ("Yeni şifre (tekrar)", _txtTekrar)
                 })
        {
            Controls.Add(new LabelControl { Text = etiket, Location = new Point(22, y) });
            kutu.Location = new Point(20, y + 19);
            Controls.Add(kutu);
            y += 58;
        }

        Controls.Add(new LabelControl
        {
            Text = "En az 6 karakter; en az bir harf ve bir rakam.",
            Location = new Point(22, y - 4),
            Appearance = { ForeColor = Color.Gray }
        });

        _btnIptal.Location = new Point(110, 220);
        _btnKaydet.Location = new Point(200, 220);
        _btnKaydet.Click += BtnKaydet_Click;
        Controls.AddRange([_btnIptal, _btnKaydet]);

        AcceptButton = _btnKaydet;
        CancelButton = _btnIptal;
    }

    private static TextEdit SifreKutusu() => new()
    {
        Size = new Size(320, 22),
        Properties = { UseSystemPasswordChar = true, MaxLength = 100 }
    };

    private async void BtnKaydet_Click(object? sender, EventArgs e)
    {
        if (_txtYeni.Text != _txtTekrar.Text)
        {
            Mesaj.Uyari("Yeni şifre ile tekrarı birbiriyle aynı değil.");
            _txtTekrar.Focus();
            return;
        }

        _btnKaydet.Enabled = false;
        try
        {
            SifreHasher.KuralKontrolEt(_txtYeni.Text);
            await Servisler.Kimlik.SifreDegistirAsync(_txtEski.Text, _txtYeni.Text);
            Mesaj.Bilgi("Şifreniz başarıyla değiştirildi.");
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        finally
        {
            if (!IsDisposed) _btnKaydet.Enabled = true;
        }
    }
}
