using DevExpress.XtraEditors;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Müşteri ekleme / düzenleme penceresi.
/// mevcut = null ise "Yeni Müşteri", dolu ise "Müşteri Düzenle" olarak açılır.
/// </summary>
public sealed class MusteriDuzenleFormu : DuzenlemeFormuTabani
{
    private readonly Musteri? _mevcut;

    private readonly ComboBoxEdit _cmbTip;
    private readonly TextEdit _txtAd = Metin(50);
    private readonly TextEdit _txtSoyad = Metin(50);
    private readonly TextEdit _txtFirma = Metin(150);
    private readonly TextEdit _txtVergiNo = Metin(11, "10 haneli vergi no veya 11 haneli TC kimlik no");
    private readonly TextEdit _txtTelefon = Metin(20, "05XX XXX XX XX");
    private readonly TextEdit _txtEposta = Metin(100, "isteğe bağlı");
    private readonly MemoEdit _txtAdres = new() { Height = 60, Properties = { MaxLength = 500 } };

    public MusteriDuzenleFormu(Musteri? mevcut)
        : base(mevcut is null ? "Yeni Müşteri" : $"Müşteri Düzenle — {mevcut.GorunenAd}")
    {
        _mevcut = mevcut;
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Musteri);

        _cmbTip = EnumListesi(mevcut?.Tip ?? MusteriTipi.Bireysel);
        _cmbTip.SelectedIndexChanged += (_, _) => FirmaAlanlariniAyarla();

        Alan("Müşteri tipi", _cmbTip, zorunlu: true);
        Alan("Ad", _txtAd, zorunlu: true);
        Alan("Soyad", _txtSoyad, zorunlu: true);
        Alan("Firma adı", _txtFirma);
        Alan("Vergi / TC no", _txtVergiNo);
        Alan("Telefon", _txtTelefon, zorunlu: true);
        Alan("E-posta", _txtEposta);
        Alan("Adres", _txtAdres);
        YerlesimiTamamla();

        if (mevcut is not null)
        {
            _txtAd.Text = mevcut.Ad;
            _txtSoyad.Text = mevcut.Soyad;
            _txtFirma.Text = mevcut.FirmaAdi;
            _txtVergiNo.Text = mevcut.VergiNo;
            _txtTelefon.Text = Izgara.TelefonBicimle(mevcut.Telefon);
            _txtEposta.Text = mevcut.Eposta;
            _txtAdres.Text = mevcut.Adres;
        }
        FirmaAlanlariniAyarla();
    }

    /// <summary>Firma adı yalnızca kurumsal müşteride anlamlı; bireyselde kutu pasif olur.</summary>
    private void FirmaAlanlariniAyarla() =>
        _txtFirma.Enabled = SeciliEnum<MusteriTipi>(_cmbTip) == MusteriTipi.Kurumsal;

    protected override async Task KaydetAsync()
    {
        // Formdaki listede görünen nesneyi DEĞİL, yeni bir nesneyi doldurup gönderiyoruz:
        // Kullanıcı "Vazgeç" derse veya kayıt hata verirse listedeki veri bozulmamış olur.
        // Property atamaları sırasında Entity doğrulamaları çalışır (boş ad, hatalı telefon...).
        var musteri = new Musteri
        {
            Id = _mevcut?.Id ?? 0,
            OlusturmaTarihi = _mevcut?.OlusturmaTarihi ?? DateTime.Now,
            Tip = SeciliEnum<MusteriTipi>(_cmbTip),
            Ad = _txtAd.Text,
            Soyad = _txtSoyad.Text,
            FirmaAdi = BosIseNull(_txtFirma.Text),
            VergiNo = BosIseNull(_txtVergiNo.Text),
            Telefon = _txtTelefon.Text,
            Eposta = _txtEposta.Text,
            Adres = BosIseNull(_txtAdres.Text)
        };

        await Servisler.Musteri.KaydetAsync(musteri);
    }

    private static string? BosIseNull(string? metin) => string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
}
