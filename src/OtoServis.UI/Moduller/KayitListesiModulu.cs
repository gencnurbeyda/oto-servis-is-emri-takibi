using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using OtoServis.Entities.Abstract;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Moduller;

/// <summary>
/// "Liste + Yeni / Düzenle / Sil" ekranlarının ortak atası (Müşteriler, Araçlar, Parçalar, Personel).
///
/// GENERIC (soysal) sınıf: &lt;T&gt; yerine hangi tür verilirse onunla çalışır.
///     MusteriModulu : KayitListesiModulu&lt;Musteri&gt;
///     AracModulu    : KayitListesiModulu&lt;Arac&gt;
/// "where T : BaseEntity" kısıtı: T mutlaka BaseEntity'den türemiş olmalı (Id'si olmalı).
///
/// Bu sınıf İŞİN İSKELETİNİ yazar (araç çubuğu, ızgara, arama, çift tıklama, silme onayı, hata yakalama).
/// Alt sınıflar yalnızca kendilerine özgü boşlukları doldurur (abstract metotlar).
/// Bu tasarım kalıbının adı "Template Method" (şablon metot) kalıbıdır.
/// </summary>
public abstract class KayitListesiModulu<T> : ModulTabani where T : BaseEntity
{
    protected readonly GridView Gorunum;
    private readonly SimpleButton _btnYeni;
    private readonly SimpleButton _btnDuzenle;
    private readonly SimpleButton _btnSil;
    private readonly LabelControl _lblSayi;
    private readonly PanelControl _aracCubugu;

    protected KayitListesiModulu()
    {
        // ---------- Araç çubuğu (üstte düğmeler) ----------
        _aracCubugu = new PanelControl { Dock = DockStyle.Top, Height = 46, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        _btnYeni = Dugme("Yeni", Ikonlar.Ekle, 8);
        _btnDuzenle = Dugme(DuzenleMetni, Ikonlar.Duzenle, 116);
        _btnSil = Dugme("Sil", Ikonlar.Sil, 224);
        _lblSayi = new LabelControl { Location = new Point(340, 15) };
        _lblSayi.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.DisabledText;
        _aracCubugu.Controls.AddRange([_btnYeni, _btnDuzenle, _btnSil, _lblSayi]);

        _btnYeni.Click += async (_, _) => await YeniKayitAsync();
        _btnDuzenle.Click += async (_, _) => await SeciliyiDuzenleAsync();
        _btnSil.Click += async (_, _) => await SeciliyiSilAsync();

        // ---------- Izgara (arama kutulu) ----------
        var (izgara, gorunum) = Izgara.Olustur(aramaPaneli: true);
        Gorunum = gorunum;
        Gorunum.DoubleClick += async (_, _) =>
        {
            // Yalnızca bir satıra çift tıklandıysa düzenle (başlığa tıklama değil).
            var bilgi = Gorunum.CalcHitInfo(izgara.PointToClient(MousePosition));
            if (bilgi.InRow) await SeciliyiDuzenleAsync();
        };
        Gorunum.FocusedRowChanged += (_, _) => DugmeleriGuncelle();

        Controls.Add(izgara);
        Controls.Add(_aracCubugu);
    }

    // ================= Alt sınıfların dolduracağı boşluklar =================

    /// <summary>Kayıtları servisten getirir.</summary>
    protected abstract Task<List<T>> VerileriGetirAsync();

    /// <summary>Yeni (kayit = null) veya var olan kaydı düzenleme formu. Kaydedilirse true döner.</summary>
    protected abstract bool DuzenlemeFormunuAc(T? kayit);

    protected abstract Task KaydiSilAsync(T kayit);

    /// <summary>Silme onayında görünecek ad (ör. "34ABC123 plakalı araç").</summary>
    protected abstract string KayitTanimi(T kayit);

    /// <summary>Giriş yapan kullanıcı bu ekranda ekleme/düzenleme yapabilir mi? (Varsayılan: evet)</summary>
    protected virtual bool DegisiklikYapabilir => true;

    /// <summary>Seçili kaydı açma/düzenleme yetkisi (varsayılan: değişiklik yetkisiyle aynı).
    /// Örn. usta iş emri AÇAMAZ ama var olanı açıp kalem ekleyebilir.</summary>
    protected virtual bool AcabilirMi => DegisiklikYapabilir;

    /// <summary>"Düzenle" düğmesinin yazısı (iş emirlerinde "Detay").</summary>
    protected virtual string DuzenleMetni => "Düzenle";

    /// <summary>Silme yetkisi (varsayılan: değişiklik yetkisiyle aynı).</summary>
    protected virtual bool SilebilirMi => DegisiklikYapabilir;

    // ================= Ortak davranış =================

    public override bool YeniKayitDestekler => DegisiklikYapabilir;

    protected T? SeciliKayit => Gorunum.GetFocusedRow() as T;

    public override Task YenileAsync() => GuvenliCalistirAsync(async () =>
    {
        // Yenilemeden sonra aynı satır seçili kalsın diye seçili kaydın Id'si hatırlanır.
        var seciliId = SeciliKayit?.Id;

        var kayitlar = await VerileriGetirAsync();
        Gorunum.GridControl.DataSource = kayitlar;
        _lblSayi.Text = $"{kayitlar.Count} kayıt";

        if (seciliId is not null)
        {
            var satir = Gorunum.LocateByValue(nameof(BaseEntity.Id), seciliId.Value);
            if (satir >= 0) Gorunum.FocusedRowHandle = satir;
        }
        DugmeleriGuncelle();
    });

    public override async Task YeniKayitAsync()
    {
        if (!DegisiklikYapabilir) return;
        if (DuzenlemeFormunuAc(null))
            await YenileAsync();
    }

    private async Task SeciliyiDuzenleAsync()
    {
        if (SeciliKayit is not { } kayit || !AcabilirMi) return;
        if (DuzenlemeFormunuAc(kayit))
            await YenileAsync();
    }

    private async Task SeciliyiSilAsync()
    {
        if (SeciliKayit is not { } kayit || !SilebilirMi) return;
        if (!Mesaj.Onay($"{KayitTanimi(kayit)} silinsin mi?\n\nBu işlem geri alınamaz.", "Silme Onayı"))
            return;

        await GuvenliCalistirAsync(() => KaydiSilAsync(kayit));
        await YenileAsync();
    }

    private void DugmeleriGuncelle()
    {
        var secili = SeciliKayit is not null;
        _btnYeni.Visible = DegisiklikYapabilir;
        _btnDuzenle.Visible = AcabilirMi;
        _btnSil.Visible = SilebilirMi;
        _btnDuzenle.Enabled = secili;
        _btnSil.Enabled = secili;
    }

    /// <summary>Araç çubuğuna alt sınıfların kendi düğmelerini eklemesi için (ör. "Stok Girişi").</summary>
    protected SimpleButton AracCubugunaDugmeEkle(string metin, string ikon, Func<Task> islem)
    {
        // Sil düğmesi gizliyse (ör. Personel ekranı) ek düğmeler onun yerinden başlar, boşluk kalmaz.
        var baslangic = SilebilirMi ? 340 : 232;
        var x = baslangic + _aracCubugu.Controls.OfType<SimpleButton>().Count(b => b.Tag is "ek") * 130;
        var dugme = Dugme(metin, ikon, x);
        dugme.Width = 122;
        dugme.Tag = "ek";
        dugme.Click += async (_, _) => await islem();
        _aracCubugu.Controls.Add(dugme);
        _lblSayi.Left = dugme.Right + 16;
        return dugme;
    }

    private static SimpleButton Dugme(string metin, string ikon, int x)
    {
        var dugme = new SimpleButton { Text = metin, Location = new Point(x, 8), Size = new Size(100, 30) };
        dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
        dugme.ImageOptions.SvgImageSize = new Size(16, 16);
        return dugme;
    }
}
