using DevExpress.XtraEditors;
using OtoServis.Business.Guvenlik;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Personel ekleme / düzenleme penceresi (yalnızca yönetici açabilir).
/// Şifre alanları YALNIZCA yeni personelde görünür; var olan personelin şifresi
/// listedeki "Şifre Sıfırla" düğmesiyle değiştirilir (şifre hash'i formdan ezilmesin diye).
/// </summary>
public sealed class PersonelDuzenleFormu : DuzenlemeFormuTabani
{
    private readonly Personel? _mevcut;

    private readonly TextEdit _txtAd = Metin(50);
    private readonly TextEdit _txtSoyad = Metin(50);
    private readonly TextEdit _txtTelefon = Metin(16, "05XX XXX XX XX");
    private readonly TextEdit _txtEposta = Metin(100);
    private readonly TextEdit _txtKullaniciAdi = Metin(30);
    private readonly ComboBoxEdit _cmbRol;
    private readonly TextEdit _txtUzmanlik = Metin(50, "ör. Motor, Elektrik, Kaporta");
    private readonly SpinEdit _spnUcret = Sayi(0, 100_000, ondalik: true);
    private readonly TextEdit _txtSifre = Metin(100);
    private readonly TextEdit _txtSifreTekrar = Metin(100);

    public PersonelDuzenleFormu(Personel? mevcut)
        : base(mevcut is null ? "Yeni Personel" : $"Personel Düzenle — {mevcut.AdSoyad}", 500)
    {
        _mevcut = mevcut;
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Personel);

        _cmbRol = EnumListesi(mevcut?.Rol ?? PersonelRolu.Usta);
        _spnUcret.Properties.EditMask = "c2";
        _txtSifre.Properties.UseSystemPasswordChar = true;
        _txtSifreTekrar.Properties.UseSystemPasswordChar = true;
        _txtSifre.Properties.NullValuePrompt = $"en az {SifreHasher.EnAzUzunluk} karakter";

        Alan("Ad", _txtAd, zorunlu: true);
        Alan("Soyad", _txtSoyad, zorunlu: true);
        Alan("Telefon", _txtTelefon, zorunlu: true);
        Alan("E-posta", _txtEposta);
        Alan("Kullanıcı adı", _txtKullaniciAdi, zorunlu: true);
        Alan("Rol", _cmbRol, zorunlu: true);
        Alan("Uzmanlık alanı", _txtUzmanlik);
        Alan("Saatlik ücret", _spnUcret);
        if (mevcut is null)
        {
            Alan("Şifre", _txtSifre, zorunlu: true);
            Alan("Şifre (tekrar)", _txtSifreTekrar, zorunlu: true);
        }
        YerlesimiTamamla();

        if (mevcut is not null)
        {
            _txtAd.Text = mevcut.Ad;
            _txtSoyad.Text = mevcut.Soyad;
            _txtTelefon.Text = mevcut.Telefon;
            _txtEposta.Text = mevcut.Eposta;
            _txtKullaniciAdi.Text = mevcut.KullaniciAdi;
            _txtUzmanlik.Text = mevcut.UzmanlikAlani;
            _spnUcret.Value = mevcut.SaatlikUcret;
        }
    }

    protected override async Task KaydetAsync()
    {
        var personel = new Personel
        {
            Id = _mevcut?.Id ?? 0,
            OlusturmaTarihi = _mevcut?.OlusturmaTarihi ?? DateTime.Now,
            Ad = _txtAd.Text,
            Soyad = _txtSoyad.Text,
            Telefon = _txtTelefon.Text,
            Eposta = _txtEposta.Text,
            KullaniciAdi = _txtKullaniciAdi.Text,
            Rol = SeciliEnum<PersonelRolu>(_cmbRol),
            UzmanlikAlani = string.IsNullOrWhiteSpace(_txtUzmanlik.Text) ? null : _txtUzmanlik.Text.Trim(),
            SaatlikUcret = _spnUcret.Value,
            AktifMi = _mevcut?.AktifMi ?? true
        };

        if (_mevcut is not null)
        {
            await Servisler.Personel.GuncelleAsync(personel);
            return;
        }

        SifreKontrol(_txtSifre.Text, _txtSifreTekrar.Text);
        await Servisler.Personel.EkleAsync(personel, _txtSifre.Text);
    }

    /// <summary>Yeni personel ve şifre sıfırlamada ortak kullanılan kontrol.</summary>
    public static void SifreKontrol(string sifre, string tekrar)
    {
        if (sifre.Length < SifreHasher.EnAzUzunluk)
            throw new IsKuraliException($"Şifre en az {SifreHasher.EnAzUzunluk} karakter olmalıdır.");
        if (sifre != tekrar)
            throw new IsKuraliException("Girilen şifreler aynı değil.");
    }
}
