using System.Drawing;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using OtoServis.Entities.Abstract;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Enums;
using OtoServis.UI.Altyapi;

namespace OtoServis.UI.Raporlar;

/// <summary>
/// İş emrinin yazdırılabilir / PDF hâli (DevExpress XtraReports).
///
/// Rapor tasarımcı (designer) yerine KODLA kurulur; böylece her satırı okunup açıklanabilir.
/// Bir XtraReport "bantlardan" (band) oluşur:
///   ReportHeader  → yalnızca ilk sayfanın başında: başlık, müşteri, araç, şikayet
///   GroupHeader   → kalem tablosunun sütun başlıkları (her sayfada tekrar eder)
///   Detail        → her kalem için bir kez basılan satır (veri kaynağındaki her öğe)
///   ReportFooter  → son sayfada: tutar özeti, yapay zekâ notu, imza alanları
///   PageFooter    → her sayfanın altında: sayfa numarası ve basım tarihi
///
/// Teslim edilmiş iş "SERVİS FATURASI", diğerleri "İŞ EMRİ FORMU" başlığıyla basılır.
/// </summary>
public sealed class IsEmriRaporu : XtraReport
{
    /// <summary>Tablo satırı. Detay bandındaki hücreler bu kaydın alanlarına bağlanır.</summary>
    public sealed record KalemSatiri(int SiraNo, string Tur, string Aciklama, string Miktar, decimal BirimFiyat, decimal Tutar);

    // A4 dikey, birim: milimetrenin onda biri (1 mm = 10 birim). Kenar boşlukları 15 mm.
    private const float Genislik = 1800f; // 210 mm − 2 × 15 mm

    /// <summary>
    /// Kontrollerin birimi: 254 nokta/inç = milimetrenin onda biri. Kodla oluşturulan her kontrol ve bant
    /// varsayılan olarak "inçin yüzde biri" (100) biriminde doğar; raporla aynı birimi kullanmaları için
    /// her birine Dpi = 254 verilir. (Verilmezse koordinatlar 2,54 kat büyük yorumlanır ve sayfa taşar.)
    /// </summary>
    private const float Birim = 254f;

    private static readonly Color Vurgu = Color.FromArgb(30, 64, 175);
    private static readonly Color AcikGri = Color.FromArgb(243, 244, 246);
    private static readonly Color Cizgi = Color.FromArgb(209, 213, 219);
    private static readonly Color SoluYazi = Color.FromArgb(107, 114, 128);

    public IsEmriRaporu(IsEmri isEmri, IReadOnlyList<Personel> ustalar)
    {
        ReportUnit = ReportUnit.TenthsOfAMillimeter;
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(150, 150, 260, 120); // Üst boşluk geniş: deneme sürümü uyarısı başlığa binmesin.
        Font = new DXFont("Segoe UI", 9f);
        DisplayName = $"{isEmri.IsEmriNo} - {isEmri.Arac.Plaka}"; // PDF dosya adı önerisi

        // Dönüşümlü satır rengi için stil (kalem tablosunun OddStyleName'i bu adı kullanır).
        StyleSheet.Add(new XRControlStyle { Name = "TekSatir", BackColor = Color.FromArgb(249, 250, 251) });

        var teslimEdildi = isEmri.Durum == IsEmriDurumu.TeslimEdildi;

        Bands.AddRange(
        [
            BaslikBandi(isEmri, teslimEdildi),
            TabloBasligi(),
            DetayBandi(),
            AltBilgiBandi(isEmri, teslimEdildi),
            SayfaAltligi(),
            new TopMarginBand { Dpi = Birim, HeightF = 260 },
            new BottomMarginBand { Dpi = Birim, HeightF = 120 }
        ]);

        // Veri kaynağı: kalemler düz satırlara çevrilir. Detay bandı her satır için bir kez basılır.
        var sira = 0;
        DataSource = isEmri.Kalemler
            .OrderBy(k => k.OlusturmaTarihi)
            .Select(k => KalemSatiriOlustur(++sira, k, ustalar))
            .ToList();
    }

    /// <summary>Çok biçimlilik: kalemin türüne göre miktar yazısı farklı (adet / saat).</summary>
    private static KalemSatiri KalemSatiriOlustur(int sira, IsKalemi kalem, IReadOnlyList<Personel> ustalar) => kalem switch
    {
        ParcaKalemi p => new(sira, p.KalemTuru, p.Aciklama, $"{p.Miktar} adet", p.BirimFiyat, p.ToplamTutar()),
        IscilikKalemi i => new(sira, i.KalemTuru,
            i.UstaId is { } id && ustalar.FirstOrDefault(u => u.Id == id) is { } usta ? $"{i.Aciklama} ({usta.AdSoyad})" : i.Aciklama,
            $"{i.Saat:0.##} saat", i.SaatlikUcret, i.ToplamTutar()),
        _ => new(sira, kalem.KalemTuru, kalem.Aciklama, "", 0, kalem.ToplamTutar())
    };

    // =====================================================================
    //  Bantlar
    // =====================================================================

    private static ReportHeaderBand BaslikBandi(IsEmri i, bool teslimEdildi)
    {
        var bant = new ReportHeaderBand { Dpi = Birim };
        var arac = i.Arac;
        var musteri = arac.Musteri;
        float y = 0;

        // ---- Üst şerit: firma ve belge türü ----
        bant.Controls.Add(Etiket("OTO SERVİS", 0, y, 900, 70, 18, kalin: true, renk: Vurgu));
        bant.Controls.Add(Etiket(teslimEdildi ? "SERVİS FATURASI" : "İŞ EMRİ FORMU", 900, y, 900, 70, 16, kalin: true,
                                 hiza: TextAlignment.MiddleRight));
        y += 70;
        bant.Controls.Add(Etiket("İş Emri Takip Sistemi", 0, y, 900, 40, 9, renk: SoluYazi));
        bant.Controls.Add(Etiket($"No: {i.IsEmriNo}", 900, y, 900, 40, 11, kalin: true, hiza: TextAlignment.MiddleRight));
        y += 50;
        bant.Controls.Add(Yatay(y, 6, Vurgu));
        y += 30;

        // ---- İki sütun: müşteri | araç ----
        const float sutun = 880f;
        bant.Controls.Add(BolumBasligi("MÜŞTERİ", 0, y, sutun));
        bant.Controls.Add(BolumBasligi("ARAÇ", 920, y, sutun));
        y += 55;

        var musteriSatirlari = new List<(string, string)>
        {
            ("Ad / Unvan", musteri.GorunenAd),
            ("Telefon", Izgara.TelefonBicimle(musteri.Telefon)),
            ("E-posta", musteri.Eposta ?? "—"),
            ("Vergi / TC No", string.IsNullOrWhiteSpace(musteri.VergiNo) ? "—" : musteri.VergiNo)
        };
        var aracSatirlari = new List<(string, string)>
        {
            ("Plaka", arac.Plaka),
            ("Marka / Model", $"{arac.Marka} {arac.Model} ({arac.ModelYili})"),
            ("Yakıt", OtoServis.Business.Yardimcilar.EnumYardimcisi.GorunenAd(arac.YakitTipi)),
            ("Giriş km", $"{i.GirisKilometresi:N0}")
        };
        for (var s = 0; s < 4; s++)
        {
            bant.Controls.Add(Etiket(musteriSatirlari[s].Item1, 0, y, 260, 45, renk: SoluYazi));
            bant.Controls.Add(Etiket(musteriSatirlari[s].Item2, 260, y, sutun - 260, 45));
            bant.Controls.Add(Etiket(aracSatirlari[s].Item1, 920, y, 260, 45, renk: SoluYazi));
            bant.Controls.Add(Etiket(aracSatirlari[s].Item2, 1180, y, sutun - 260, 45));
            y += 45;
        }
        y += 25;

        // ---- Süreç bilgileri ----
        bant.Controls.Add(BolumBasligi("SERVİS BİLGİLERİ", 0, y, Genislik));
        y += 55;
        var surec = new (string, string)[]
        {
            ("Açılış", $"{i.AcilisTarihi:dd.MM.yyyy HH:mm}"),
            ("Durum", DurumGorunumu.Ad(i.Durum)),
            ("Danışman", i.Danisman.AdSoyad),
            ("Usta", i.Usta?.AdSoyad ?? "—"),
            ("Tahmini teslim", i.TahminiTeslimTarihi is { } t ? $"{t:dd.MM.yyyy}" : "—"),
            ("Teslim", i.TeslimTarihi is { } td ? $"{td:dd.MM.yyyy HH:mm}" : "—")
        };
        for (var s = 0; s < surec.Length; s++)
        {
            var x = s % 2 == 0 ? 0f : 920f;
            bant.Controls.Add(Etiket(surec[s].Item1, x, y, 260, 45, renk: SoluYazi));
            bant.Controls.Add(Etiket(surec[s].Item2, x + 260, y, sutun - 260, 45, kalin: s == 1));
            if (s % 2 == 1) y += 45;
        }
        y += 25;

        // ---- Şikayet ve arıza tespiti (çok satırlı, içeriğe göre uzar) ----
        bant.Controls.Add(BolumBasligi("MÜŞTERİ ŞİKAYETİ", 0, y, Genislik));
        y += 55;
        bant.Controls.Add(CokSatirli(i.Sikayet, 0, y, Genislik));
        y += 60;
        bant.Controls.Add(BolumBasligi("ARIZA TESPİTİ", 0, y, Genislik));
        y += 55;
        bant.Controls.Add(CokSatirli(string.IsNullOrWhiteSpace(i.ArizaTespiti) ? "—" : i.ArizaTespiti, 0, y, Genislik));
        y += 80;

        bant.HeightF = y;
        return bant;
    }

    private static readonly float[] SutunGenislikleri = [90, 200, 870, 200, 220, 220];

    private static GroupHeaderBand TabloBasligi()
    {
        var bant = new GroupHeaderBand { Dpi = Birim, HeightF = 60, RepeatEveryPage = true };
        var tablo = Tablo(0, 60, ["#", "Tür", "Açıklama", "Miktar", "Birim Fiyat", "Tutar"], baslik: true);
        bant.Controls.Add(tablo);
        return bant;
    }

    private static DetailBand DetayBandi()
    {
        var bant = new DetailBand { Dpi = Birim, HeightF = 50 };
        var tablo = Tablo(0, 50, ["", "", "", "", "", ""], baslik: false);
        var hucreler = tablo.Rows[0].Cells;

        // Her hücre veri kaynağındaki KalemSatiri'nin bir alanına bağlanır: [Alan] ifadesi.
        string[] alanlar = [nameof(KalemSatiri.SiraNo), nameof(KalemSatiri.Tur), nameof(KalemSatiri.Aciklama),
                            nameof(KalemSatiri.Miktar), nameof(KalemSatiri.BirimFiyat), nameof(KalemSatiri.Tutar)];
        for (var c = 0; c < alanlar.Length; c++)
            hucreler[c].ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{alanlar[c]}]"));
        hucreler[4].TextFormatString = "{0:c2}";
        hucreler[5].TextFormatString = "{0:c2}";

        // Satırlar dönüşümlü gri (okumayı kolaylaştırır).
        tablo.OddStyleName = "TekSatir";
        bant.Controls.Add(tablo);
        return bant;
    }

    private static ReportFooterBand AltBilgiBandi(IsEmri i, bool teslimEdildi)
    {
        var bant = new ReportFooterBand { Dpi = Birim };
        float y = 30;

        if (i.Kalemler.Count == 0)
        {
            bant.Controls.Add(Etiket("Bu iş emrine henüz kalem eklenmemiş.", 0, y, Genislik, 45, renk: SoluYazi));
            y += 60;
        }

        // ---- Tutar özeti (sağa yaslı kutu) ----
        const float kutuX = 1000f, kutuG = 800f;
        var satirlar = new List<(string, string, bool)>
        {
            ("Parça toplamı", $"{i.ParcaToplami:c2}", false),
            ("İşçilik toplamı", $"{i.IscilikToplami:c2}", false),
            ("Ara toplam", $"{i.AraToplam:c2}", false)
        };
        if (i.IskontoTutari > 0)
            satirlar.Add(($"İskonto (%{i.IskontoOrani:0.##})", $"− {i.IskontoTutari:c2}", false));
        satirlar.Add(($"KDV (%{i.KdvOrani:0.##})", $"{i.KdvTutari:c2}", false));

        foreach (var (ad, deger, _) in satirlar)
        {
            bant.Controls.Add(Etiket(ad, kutuX, y, 420, 45, renk: SoluYazi));
            bant.Controls.Add(Etiket(deger, kutuX + 420, y, kutuG - 420, 45, hiza: TextAlignment.MiddleRight));
            y += 45;
        }
        bant.Controls.Add(Yatay(y + 5, 4, Vurgu, kutuX, kutuG));
        y += 20;
        bant.Controls.Add(Etiket("GENEL TOPLAM", kutuX, y, 420, 70, 12, kalin: true));
        bant.Controls.Add(Etiket($"{i.GenelToplam:c2}", kutuX + 420, y, kutuG - 420, 70, 14, kalin: true,
                                 renk: Vurgu, hiza: TextAlignment.MiddleRight));
        y += 100;

        // ---- Yapay zekâ önerisi (varsa, kısa not olarak) ----
        if (!string.IsNullOrWhiteSpace(i.YapayZekaOnerisi) && !teslimEdildi)
        {
            bant.Controls.Add(BolumBasligi("YAPAY ZEKÂ ÖN TEŞHİS ÖNERİSİ (bilgi amaçlıdır)", 0, y, Genislik));
            y += 55;
            var not = CokSatirli(i.YapayZekaOnerisi, 0, y, Genislik);
            not.Font = new DXFont("Segoe UI", 8f);
            not.ForeColor = SoluYazi;
            bant.Controls.Add(not);
            y += 80;
        }

        // ---- İmza alanları ----
        y += 60;
        bant.Controls.Add(Etiket(teslimEdildi ? "Teslim Eden (Servis)" : "Aracı Kabul Eden (Servis)", 0, y, 700, 45, kalin: true));
        bant.Controls.Add(Etiket(teslimEdildi ? "Teslim Alan (Müşteri)" : "Müşteri Onayı", 1100, y, 700, 45, kalin: true));
        y += 120;
        bant.Controls.Add(Yatay(y, 2, Cizgi, 0, 700));
        bant.Controls.Add(Yatay(y, 2, Cizgi, 1100, 700));
        y += 10;
        bant.Controls.Add(Etiket("Ad Soyad / İmza", 0, y, 700, 40, 8, renk: SoluYazi));
        bant.Controls.Add(Etiket("Ad Soyad / İmza", 1100, y, 700, 40, 8, renk: SoluYazi));
        y += 50;

        bant.HeightF = y;
        return bant;
    }

    private static PageFooterBand SayfaAltligi()
    {
        var bant = new PageFooterBand { Dpi = Birim, HeightF = 60 };
        bant.Controls.Add(Yatay(0, 2, Cizgi));
        bant.Controls.Add(Etiket($"Basım: {DateTime.Now:dd.MM.yyyy HH:mm}", 0, 15, 900, 40, 8, renk: SoluYazi));
        var sayfa = new XRPageInfo
        {
            Dpi = Birim,
            LocationF = new PointF(900, 15),
            SizeF = new SizeF(900, 40),
            PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Sayfa {0} / {1}",
            TextAlignment = TextAlignment.MiddleRight,
            Font = new DXFont("Segoe UI", 8f),
            ForeColor = SoluYazi
        };
        bant.Controls.Add(sayfa);
        return bant;
    }

    // =====================================================================
    //  Küçük yardımcılar
    // =====================================================================

    private static XRLabel Etiket(string metin, float x, float y, float g, float h, float boyut = 9f,
                                  bool kalin = false, Color? renk = null, TextAlignment hiza = TextAlignment.MiddleLeft) => new()
    {
        Dpi = Birim,
        Text = metin,
        LocationF = new PointF(x, y),
        SizeF = new SizeF(g, h),
        Font = new DXFont("Segoe UI", boyut, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
        ForeColor = renk ?? Color.Black,
        TextAlignment = hiza,
        Padding = new PaddingInfo(4, 4, 0, 0, 100f),
        WordWrap = false
    };

    /// <summary>Uzun metin: kelime kaydırır ve içeriğe göre aşağı doğru büyür.</summary>
    private static XRLabel CokSatirli(string metin, float x, float y, float g)
    {
        var etiket = Etiket(metin, x, y, g, 45, hiza: TextAlignment.TopLeft);
        etiket.WordWrap = true;
        etiket.CanGrow = true;
        etiket.Multiline = true;
        return etiket;
    }

    private static XRLabel BolumBasligi(string metin, float x, float y, float g)
    {
        var etiket = Etiket(metin, x, y, g, 45, 9, kalin: true, renk: Vurgu);
        etiket.BackColor = AcikGri;
        etiket.Padding = new PaddingInfo(10, 4, 0, 0, 100f);
        return etiket;
    }

    private static XRLine Yatay(float y, float kalinlik, Color renk, float x = 0, float g = Genislik) => new()
    {
        Dpi = Birim,
        LocationF = new PointF(x, y),
        SizeF = new SizeF(g, Math.Max(kalinlik, 4)),
        LineWidth = kalinlik / 2f,
        ForeColor = renk
    };

    private static XRTable Tablo(float y, float h, string[] metinler, bool baslik)
    {
        var tablo = new XRTable { Dpi = Birim, LocationF = new PointF(0, y), SizeF = new SizeF(Genislik, h) };
        tablo.BeginInit();
        var satir = new XRTableRow { Dpi = Birim, HeightF = h };
        for (var c = 0; c < metinler.Length; c++)
        {
            var hucre = new XRTableCell
            {
                Dpi = Birim,
                Text = metinler[c],
                WidthF = SutunGenislikleri[c],
                Padding = new PaddingInfo(6, 6, 0, 0, 100f),
                TextAlignment = c >= 3 ? TextAlignment.MiddleRight : (c == 0 ? TextAlignment.MiddleCenter : TextAlignment.MiddleLeft),
                Borders = BorderSide.Bottom,
                BorderColor = Cizgi,
                WordWrap = c == 2
            };
            if (baslik)
            {
                hucre.Font = new DXFont("Segoe UI", 9f, DXFontStyle.Bold);
                hucre.BackColor = Vurgu;
                hucre.ForeColor = Color.White;
                hucre.Borders = BorderSide.None;
            }
            else if (c == 2)
            {
                hucre.CanGrow = true;
            }
            satir.Cells.Add(hucre);
        }
        tablo.Rows.Add(satir);
        tablo.EndInit();
        return tablo;
    }
}
