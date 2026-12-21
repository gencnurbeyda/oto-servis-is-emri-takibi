using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using OtoServis.Business.Guvenlik;
using OtoServis.Entities.Concrete;
using OtoServis.UI.Altyapi;
using OtoServis.UI.Formlar;

namespace OtoServis.UI.Moduller;

/// <summary>
/// Personel ekranı (yalnızca yönetici).
/// Personel SİLİNMEZ: geçmiş iş emirlerinde adı geçtiği için yalnızca pasife alınır.
/// Pasif personel giriş yapamaz ve listede soluk görünür.
/// </summary>
public sealed class PersonelModulu : KayitListesiModulu<Personel>
{
    private const string DurumAlani = "Durum";
    private readonly SimpleButton _btnAktiflik;

    public override string Baslik => "Personel";

    protected override bool DegisiklikYapabilir => Oturum.YoneticiMi;

    /// <summary>Silme yok; onun yerine "Pasife Al" var.</summary>
    protected override bool SilebilirMi => false;

    public PersonelModulu()
    {
        Gorunum.Sutun(nameof(Personel.AdSoyad), "Ad Soyad");
        Gorunum.Sutun(nameof(Personel.KullaniciAdi), "Kullanıcı Adı", genislik: 100);
        Gorunum.Sutun(nameof(Personel.Rol), "Rol", genislik: 110);
        Gorunum.Sutun(nameof(Personel.UzmanlikAlani), "Uzmanlık", genislik: 90);
        Gorunum.Sutun(nameof(Personel.Telefon), "Telefon", genislik: 110);
        Gorunum.Sutun(nameof(Personel.SaatlikUcret), "Saatlik Ücret", "c2", 90, HorzAlignment.Far);

        var durum = Gorunum.Sutun(DurumAlani, "Durum", genislik: 70);
        durum.UnboundDataType = typeof(string);
        Gorunum.CustomUnboundColumnData += (_, e) =>
        {
            if (e.Column.FieldName == DurumAlani && e.IsGetData && e.Row is Personel p)
                e.Value = p.AktifMi ? "✓ Aktif" : "Pasif";
        };
        // Pasif personelin tüm satırı soluk görünür.
        Gorunum.RowStyle += (_, e) =>
        {
            if (Gorunum.GetRow(e.RowHandle) is Personel { AktifMi: false })
                e.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        };

        Gorunum.Columns[nameof(Personel.AdSoyad)].SortOrder = ColumnSortOrder.Ascending;

        AracCubugunaDugmeEkle("Şifre Sıfırla", Ikonlar.Anahtar, SifreSifirlaAsync);
        _btnAktiflik = AracCubugunaDugmeEkle("Pasife Al", Ikonlar.Kilit, AktiflikDegistirAsync);

        // Seçili personele göre düğme metni değişir: aktifse "Pasife Al", pasifse "Aktif Et".
        Gorunum.FocusedRowChanged += (_, _) =>
            _btnAktiflik.Text = SeciliKayit is { AktifMi: false } ? "Aktif Et" : "Pasife Al";
    }

    protected override Task<List<Personel>> VerileriGetirAsync() => Servisler.Personel.ListeleAsync();

    protected override bool DuzenlemeFormunuAc(Personel? kayit)
    {
        using var form = new PersonelDuzenleFormu(kayit);
        return form.ShowDialog(FindForm()) == DialogResult.OK;
    }

    protected override Task KaydiSilAsync(Personel kayit) =>
        throw new NotSupportedException("Personel silinmez, pasife alınır.");

    protected override string KayitTanimi(Personel kayit) => $"{kayit.AdSoyad} ({kayit.KullaniciAdi})";

    private async Task SifreSifirlaAsync()
    {
        if (SeciliKayit is not { } personel)
        {
            Mesaj.Uyari("Önce listeden bir personel seçin.");
            return;
        }

        var sifre = SifreSor($"{KayitTanimi(personel)} için yeni şifre (en az {SifreHasher.EnAzUzunluk} karakter):");
        if (sifre is null) return;
        var tekrar = SifreSor("Yeni şifreyi tekrar girin:");
        if (tekrar is null) return;

        await GuvenliCalistirAsync(async () =>
        {
            PersonelDuzenleFormu.SifreKontrol(sifre, tekrar);
            await Servisler.Personel.SifreSifirlaAsync(personel.Id, sifre);
            Mesaj.Bilgi($"{personel.AdSoyad} kullanıcısının şifresi değiştirildi.\nYeni şifreyi kendisine güvenli bir şekilde iletin.");
        });
    }

    private async Task AktiflikDegistirAsync()
    {
        if (SeciliKayit is not { } personel)
        {
            Mesaj.Uyari("Önce listeden bir personel seçin.");
            return;
        }

        var yeniDurum = !personel.AktifMi;
        var soru = yeniDurum
            ? $"{KayitTanimi(personel)} yeniden aktif edilsin mi?"
            : $"{KayitTanimi(personel)} pasife alınsın mı?\n\nPasif personel sisteme giriş yapamaz; geçmiş kayıtları korunur.";
        if (!Mesaj.Onay(soru, "Personel Durumu")) return;

        await GuvenliCalistirAsync(() => Servisler.Personel.AktiflikDegistirAsync(personel.Id, yeniDurum));
        await YenileAsync();
    }

    /// <summary>Şifreyi gizli karakterle soran küçük pencere. Vazgeçilirse null döner.</summary>
    private static string? SifreSor(string soru)
    {
        var kutu = new TextEdit();
        kutu.Properties.UseSystemPasswordChar = true;
        var sonuc = XtraInputBox.Show(new XtraInputBoxArgs { Caption = "Şifre Sıfırla", Prompt = soru, Editor = kutu, DefaultResponse = string.Empty });
        return sonuc is string { Length: > 0 } s ? s : null;
    }
}
