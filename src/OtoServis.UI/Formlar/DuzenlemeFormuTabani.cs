using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using OtoServis.Entities.Exceptions;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Formlar;

/// <summary>
/// Tüm "kayıt ekle / düzenle" pencerelerinin ortak atası (Müşteri, Araç, Parça, Personel...).
///
/// DevExpress LayoutControl kullanır: Kontrolleri piksel piksel konumlandırmak yerine
///     Alan("Ad", txtAd);
/// demek yeterli; etiketler otomatik hizalanır, pencere büyüyünce kutular da büyür.
///
/// Kaydet düğmesine basılınca alt sınıfın KaydetAsync metodu çalışır. Hata olursa
/// (ör. "Bu plaka zaten kayıtlı") pencere KAPANMAZ, kullanıcı düzeltip tekrar dener.
/// </summary>
public abstract class DuzenlemeFormuTabani : XtraForm
{
    private readonly LayoutControl _yerlesim = new() { Dock = DockStyle.Fill };
    private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet", Size = new Size(110, 32) };
    private readonly SimpleButton _btnIptal = new() { Text = "Vazgeç", Size = new Size(90, 32), DialogResult = DialogResult.Cancel };

    protected DuzenlemeFormuTabani(string baslik, int genislik = 480)
    {
        Text = baslik;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Width = genislik;

        _btnKaydet.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kaydet);
        _btnKaydet.ImageOptions.SvgImageSize = new Size(16, 16);
        _btnKaydet.Click += async (_, _) => await KaydetDugmesiAsync();

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Height = 52, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder };
        _btnKaydet.Anchor = _btnIptal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        altPanel.Controls.AddRange([_btnIptal, _btnKaydet]);
        altPanel.Resize += (_, _) =>
        {
            _btnKaydet.Location = new Point(altPanel.Width - _btnKaydet.Width - 16, 10);
            _btnIptal.Location = new Point(_btnKaydet.Left - _btnIptal.Width - 8, 10);
        };

        _yerlesim.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(10);
        Controls.Add(_yerlesim);
        Controls.Add(altPanel);

        AcceptButton = _btnKaydet;
        CancelButton = _btnIptal;
        IconOptions.SvgImage = Ikonlar.Getir(Ikonlar.Duzenle);
    }

    /// <summary>Forma etiketli bir alan ekler. Zorunlu alanların etiketine * konur.</summary>
    /// <param name="yukseklik">Çok satırlı kutular (MemoEdit) için sabit yükseklik; boşsa varsayılan.</param>
    protected TKontrol Alan<TKontrol>(string etiket, TKontrol kontrol, bool zorunlu = false, int? yukseklik = null) where TKontrol : Control
    {
        var oge = _yerlesim.Root.AddItem(zorunlu ? $"{etiket} *" : etiket, kontrol);
        oge.TextLocation = DevExpress.Utils.Locations.Left;
        if (yukseklik is { } y)
        {
            oge.SizeConstraintsType = SizeConstraintsType.Custom;
            oge.MinSize = new Size(100, y);
            oge.MaxSize = new Size(0, y); // 0 = genişlik sınırsız
        }
        return kontrol;
    }

    /// <summary>
    /// Alanlar eklendikten sonra alt sınıf bunu çağırır: Kalan boşluğu doldurur ve pencere
    /// yüksekliğini içeriğe göre ayarlar.
    /// </summary>
    protected void YerlesimiTamamla()
    {
        _yerlesim.Root.AddItem(new EmptySpaceItem());
        _yerlesim.BestFit();
        var icerik = _yerlesim.Root.MinSize.Height;
        ClientSize = new Size(ClientSize.Width, Math.Max(200, icerik + 52 + 30));
    }

    /// <summary>Formdaki bilgileri nesneye aktarıp servise kaydeder. Hata fırlatabilir.</summary>
    protected abstract Task KaydetAsync();

    private async Task KaydetDugmesiAsync()
    {
        _btnKaydet.Enabled = false;
        UseWaitCursor = true;
        try
        {
            await KaydetAsync();
            DialogResult = DialogResult.OK; // Başarılı: pencere kapanır, liste yenilenir.
        }
        catch (IsKuraliException ex) when (ex is not OtoServis.Business.Guvenlik.YetkiException)
        {
            Mesaj.Uyari(ex.Message);        // Kullanıcının düzeltebileceği hata: pencere açık kalır.
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        finally
        {
            if (!IsDisposed)
            {
                _btnKaydet.Enabled = true;
                UseWaitCursor = false;
            }
        }
    }

    // ---------- Formlarda sık kullanılan kontroller için kısa yollar ----------

    protected static TextEdit Metin(int azamiUzunluk, string? ipucu = null) => new()
    {
        Properties = { MaxLength = azamiUzunluk, NullValuePrompt = ipucu ?? string.Empty }
    };

    /// <summary>Çok satırlı metin kutusu (şikayet, adres, not...).</summary>
    protected static MemoEdit CokSatirliMetin(int azamiUzunluk) => new()
    {
        Properties = { MaxLength = azamiUzunluk, ScrollBars = ScrollBars.Vertical }
    };

    protected static SpinEdit Sayi(decimal min, decimal max, bool ondalik = false) => new()
    {
        Properties =
        {
            MinValue = min, MaxValue = max, IsFloatValue = ondalik,
            EditMask = ondalik ? "n2" : "N0",
            UseMaskAsDisplayFormat = true
        }
    };

    /// <summary>Bir enum'un tüm seçeneklerini Türkçe adlarıyla gösteren açılır liste.</summary>
    protected static ComboBoxEdit EnumListesi<TEnum>(TEnum secili) where TEnum : struct, Enum
    {
        var kutu = new ComboBoxEdit();
        kutu.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        foreach (var secenek in OtoServis.Business.Yardimcilar.EnumYardimcisi.Secenekler<TEnum>())
        {
            kutu.Properties.Items.Add(secenek);
            if (EqualityComparer<TEnum>.Default.Equals(secenek.Deger, secili))
                kutu.SelectedItem = secenek;
        }
        return kutu;
    }

    protected static TEnum SeciliEnum<TEnum>(ComboBoxEdit kutu) where TEnum : struct, Enum =>
        kutu.SelectedItem is OtoServis.Business.Yardimcilar.EnumSecenek<TEnum> secenek ? secenek.Deger : default;
}
