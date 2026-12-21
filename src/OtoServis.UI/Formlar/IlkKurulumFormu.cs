using DevExpress.XtraEditors;
using OtoServis.Business.Guvenlik;
using OtoServis.Business.VeriTohumlama;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Exceptions;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Program ilk kez çalıştığında (veritabanında hiç personel yokken) açılır.
///
/// Neden kodun içine sabit bir "admin / 123456" hesabı koymadık?
/// Çünkü kaynak kodu (GitHub) gören herkes o şifreyi bilirdi. Bunun yerine ilk yönetici
/// hesabını programı kuran kişi kendi şifresiyle oluşturur.
///
/// İsteğe bağlı olarak demo veriler (8 müşteri, 10 araç, 15 parça, 16 iş emri) de yüklenir;
/// sunumda boş ekranlar yerine gerçekçi veriler görünür.
/// </summary>
public partial class IlkKurulumFormu : XtraForm
{
    public IlkKurulumFormu()
    {
        InitializeComponent();
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Arac);
    }

    private async void btnTamamla_Click(object? sender, EventArgs e)
    {
        // 1) Arayüzde yapılabilen basit kontroller (veritabanına gitmeden).
        if (txtSifre.Text != txtSifreTekrar.Text)
        {
            Mesaj.Uyari("Girdiğiniz iki şifre birbiriyle aynı değil.");
            txtSifreTekrar.Focus();
            return;
        }

        MesgulModu(true);
        try
        {
            SifreHasher.KuralKontrolEt(txtSifre.Text);

            // 2) Nesneyi oluştururken Entity katmanındaki doğrulamalar çalışır:
            //    Boş ad, hatalı telefon veya e-posta IsKuraliException fırlatır.
            var yonetici = new Personel
            {
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                Telefon = txtTelefon.Text,
                Eposta = txtEposta.Text,
                KullaniciAdi = txtKullaniciAdi.Text
            };

            // 3) Business katmanı: Rolü "Yönetici" yapar, şifreyi hash'ler ve kaydeder.
            await Servisler.Kimlik.IlkYoneticiyiOlusturAsync(yonetici, txtSifre.Text);

            // 4) Demo veriler. Yüklenemezse kurulum yine de tamamlanmış sayılır (yönetici hesabı oluştu).
            if (chkDemo.Checked)
            {
                try
                {
                    await new DemoVeriOlusturucu().YukleAsync(txtSifre.Text);
                }
                catch (Exception ex)
                {
                    HataGunlugu.Yaz(ex);
                    Mesaj.Uyari($"Yönetici hesabı oluşturuldu ancak demo veriler yüklenemedi:\n{ex.Message}");
                }
            }

            // 5) Yeni hesapla otomatik giriş yapılır; kullanıcıdan şifreyi tekrar istemeye gerek yok.
            await Servisler.Kimlik.GirisYapAsync(yonetici.KullaniciAdi, txtSifre.Text);

            Mesaj.Bilgi($"Kurulum tamamlandı. Hoş geldiniz, {yonetici.AdSoyad}!", "İlk Kurulum");
            DialogResult = DialogResult.OK;
        }
        catch (IsKuraliException ex)
        {
            Mesaj.Uyari(ex.Message);
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        finally
        {
            if (!IsDisposed) MesgulModu(false);
        }
    }

    private void MesgulModu(bool mesgul)
    {
        prgBekleme.Visible = mesgul;
        btnTamamla.Enabled = btnIptal.Enabled = !mesgul;
        UseWaitCursor = mesgul;
    }
}
