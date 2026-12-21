using System.Globalization;
using System.Text;
using System.Text.Json;
using Anthropic;
using Anthropic.Exceptions;
using Anthropic.Models.Beta.Messages;
using OtoServis.Business.Guvenlik;
using OtoServis.Business.Modeller;
using OtoServis.Business.Servisler.Abstract;
using OtoServis.Business.Yardimcilar;
using OtoServis.DataAccess;
using OtoServis.DataAccess.Ayarlar;
using OtoServis.Entities.Concrete;
using OtoServis.Entities.Exceptions;

namespace OtoServis.Business.Servisler.Concrete;

/// <summary>
/// YAPAY ZEKÂ ENTEGRASYONU: Müşterinin şikayetine, araç bilgilerine ve aracın servis geçmişine bakarak
/// Claude (Anthropic) modelinden arıza teşhis önerisi alır ve iş emrine kaydeder.
///
/// Akış:
///   1. İş emri + aracın önceki iş emirleri veritabanından okunur.
///   2. Bunlardan Türkçe bir istem (prompt) hazırlanır  → <see cref="IstemOlustur"/>
///   3. Claude'a gönderilir; cevabın belirli bir JSON şemasına UYMASI zorunlu tutulur (structured output).
///   4. JSON → <see cref="ArizaTeshisi"/> nesnesi  → <see cref="YanitiCoz"/>
///   5. Okunabilir metin hâli iş emrinin YapayZekaOnerisi alanına kaydedilir.
///
/// API anahtarı koda YAZILMAZ: appsettings.Local.json (GitHub'a gitmez) veya ortam değişkeninden okunur.
/// Öneri yalnızca yardımcıdır; kararı her zaman usta verir.
/// </summary>
public class YapayZekaServisi(Func<IUnitOfWork>? uowFabrikasi = null) : ServisTabani(uowFabrikasi), IYapayZekaServisi
{
    public virtual bool HazirMi => !string.IsNullOrWhiteSpace(ApiAnahtari);

    public string Model => UygulamaAyarlari.YapayZekaModeli;

    /// <summary>Önce bizim ayarımız, yoksa Anthropic'in standart ortam değişkeni.</summary>
    private static string? ApiAnahtari =>
        UygulamaAyarlari.YapayZekaApiAnahtari ?? Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY");

    public async Task<ArizaTeshisi> TeshisOnerAsync(int isEmriId, CancellationToken iptal = default)
    {
        _ = Oturum.Kullanici; // Oturum açık olmalı.

        if (!HazirMi)
            throw new IsKuraliException(
                "Yapay zekâ özelliği için API anahtarı tanımlanmamış.\n\n" +
                $"'{UygulamaAyarlari.DosyaAdi}' dosyasındaki \"YapayZeka\" → \"ApiAnahtari\" alanına " +
                "Anthropic API anahtarınızı yazın (bu dosya GitHub'a yüklenmez).");

        // ---- 1. Verileri oku ----
        IsEmri isEmri;
        List<IsEmri> gecmis;
        await using (var uow = YeniUow())
        {
            isEmri = await uow.IsEmirleri.DetayliGetirAsync(isEmriId)
                     ?? throw new IsKuraliException("İş emri bulunamadı.");
            gecmis = (await uow.IsEmirleri.AracGecmisiAsync(isEmri.AracId))
                     .Where(i => i.Id != isEmriId)
                     .OrderByDescending(i => i.AcilisTarihi)
                     .Take(5)
                     .ToList();
        }

        // ---- 2-4. Modele sor, cevabı çöz ----
        var json = await ModeliCagirAsync(SistemIstemi, IstemOlustur(isEmri, gecmis), iptal);
        var teshis = YanitiCoz(json);

        // ---- 5. Kaydet ----
        await using (var uow = YeniUow())
        {
            var kayit = await uow.IsEmirleri.GetirAsync(isEmriId)
                        ?? throw new IsKuraliException("İş emri bulunamadı.");
            kayit.YapayZekaOnerisi = teshis.MetinOlarakBicimle(DateTime.Now, Model);
            await uow.KaydetAsync();
        }

        return teshis;
    }

    // =====================================================================
    //  İstem (prompt)
    // =====================================================================

    /// <summary>Modelin rolünü ve cevap biçimini anlatan sabit "sistem" metni.</summary>
    internal const string SistemIstemi = """
        Sen bir oto servisinde ustalara yardımcı olan deneyimli bir otomotiv arıza teşhis danışmanısın.
        Sana müşterinin şikayeti, araç bilgileri ve varsa ustanın ilk tespiti ile aracın servis geçmişi verilecek.

        Görevin: Ustaya, aracı incelemeye nereden başlaması gerektiğini gösteren kısa ve somut bir ön teşhis önerisi vermek.
        - En olası nedenleri olasılık sırasına göre yaz (en fazla 5). Her biri için neden o nedeni düşündüğünü bir cümleyle açıkla.
        - Önerilen kontrolleri ustanın atölyede uygulayacağı somut adımlar olarak yaz (ölçüm, test, gözle kontrol).
        - Şikayet aracı sürmeyi tehlikeli hâle getirebiliyorsa (fren, direksiyon, yakıt kaçağı, aşırı ısınma vb.)
          bunu güvenlik uyarısında açıkça belirt; yoksa güvenlik uyarısını boş bırak.
        - Servis geçmişi ilgiliyse (aynı parça yakın zamanda değişti, tekrarlayan şikayet) bunu kullan.
        - Bilgi yetersizse tahmin uydurma; olasılığı düşük işaretle ve hangi kontrolün belirsizliği gidereceğini söyle.
        - Bu bir öneridir; kesin teşhisi usta koyar. Kesinmiş gibi yazma.
        Tüm metinleri Türkçe ve atölyede kullanılan sade bir dille yaz.
        """;

    /// <summary>İş emrine özgü bilgilerden kullanıcı mesajını hazırlar. (Test edilebilsin diye ayrı ve static.)</summary>
    internal static string IstemOlustur(IsEmri isEmri, IReadOnlyList<IsEmri> gecmis)
    {
        var tr = CultureInfo.GetCultureInfo("tr-TR");
        var arac = isEmri.Arac;
        var sb = new StringBuilder();

        sb.AppendLine("ARAÇ:");
        sb.AppendLine($"- {arac.Marka} {arac.Model}, model yılı {arac.ModelYili}, yakıt: {arac.YakitTipi.GorunenAd()}");
        sb.AppendLine($"- Servise giriş kilometresi: {isEmri.GirisKilometresi.ToString("N0", tr)} km");
        sb.AppendLine();
        sb.AppendLine("MÜŞTERİNİN ŞİKAYETİ:");
        sb.AppendLine(isEmri.Sikayet);

        if (!string.IsNullOrWhiteSpace(isEmri.ArizaTespiti))
        {
            sb.AppendLine();
            sb.AppendLine("USTANIN İLK TESPİTİ:");
            sb.AppendLine(isEmri.ArizaTespiti);
        }

        sb.AppendLine();
        if (gecmis.Count == 0)
        {
            sb.AppendLine("SERVİS GEÇMİŞİ: Bu aracın sistemde önceki kaydı yok.");
        }
        else
        {
            sb.AppendLine("SERVİS GEÇMİŞİ (en yeniden eskiye):");
            foreach (var g in gecmis)
            {
                var yapilanlar = g.Kalemler.Count == 0
                    ? "kalem yok"
                    : string.Join("; ", g.Kalemler.Select(k => k.Aciklama));
                sb.AppendLine($"- {g.AcilisTarihi.ToString("dd.MM.yyyy", tr)}, {g.GirisKilometresi.ToString("N0", tr)} km, " +
                              $"durum: {g.Durum.GorunenAd()}. Şikayet: {g.Sikayet} Yapılanlar: {yapilanlar}");
            }
        }

        return sb.ToString();
    }

    // =====================================================================
    //  Claude API çağrısı
    // =====================================================================

    /// <summary>
    /// Cevabın uyması gereken JSON şeması. "additionalProperties: false" ve "required" ile
    /// modelin fazladan ya da eksik alan döndürmesi engellenir.
    /// </summary>
    internal const string CevapSemasi = """
        {
          "type": "object",
          "additionalProperties": false,
          "properties": {
            "ozet": { "type": "string", "description": "Tek cümlelik ön teşhis özeti" },
            "aciliyet": { "type": "string", "enum": ["Düşük", "Orta", "Yüksek", "Kritik"] },
            "guvenlikUyarisi": { "type": "string", "description": "Sürüş güvenliği riski yoksa boş metin" },
            "olasiNedenler": {
              "type": "array",
              "items": {
                "type": "object",
                "additionalProperties": false,
                "properties": {
                  "neden": { "type": "string" },
                  "olasilik": { "type": "string", "enum": ["Yüksek", "Orta", "Düşük"] },
                  "aciklama": { "type": "string" }
                },
                "required": ["neden", "olasilik", "aciklama"]
              }
            },
            "onerilenKontroller": { "type": "array", "items": { "type": "string" } },
            "muhtemelParcalar": { "type": "array", "items": { "type": "string" } },
            "tahminiIscilikSaati": { "type": "number" }
          },
          "required": ["ozet", "aciliyet", "guvenlikUyarisi", "olasiNedenler", "onerilenKontroller", "muhtemelParcalar", "tahminiIscilikSaati"]
        }
        """;

    /// <summary>
    /// Modeli çağırıp JSON metnini döndürür.
    /// "protected virtual": Testlerde bu metot ezilerek (override) gerçek API'ye gitmeden sahte cevap verilir.
    /// </summary>
    protected virtual async Task<string> ModeliCagirAsync(string sistem, string kullanici, CancellationToken iptal)
    {
        var istemci = new AnthropicClient { ApiKey = ApiAnahtari! };

        var sema = JsonDocument.Parse(CevapSemasi).RootElement
            .EnumerateObject()
            .ToDictionary(p => p.Name, p => p.Value.Clone());

        BetaMessage yanit;
        try
        {
            yanit = await istemci.Beta.Messages.Create(new MessageCreateParams
            {
                Model = Model,
                MaxTokens = 16000,
                // Model bir isteği güvenlik nedeniyle reddederse, sunucu uygun bir yedek modelle
                // aynı çağrı içinde yeniden dener (server-side fallback).
                Betas = ["server-side-fallback-2026-07-01"],
                Fallbacks = new Default(),
                System = sistem,
                OutputConfig = new BetaOutputConfig
                {
                    Effort = Effort.Medium,
                    Format = new BetaJsonOutputFormat { Schema = sema },
                },
                Messages = [new BetaUserMessageParam { Content = kullanici }],
            }, iptal);
        }
        catch (AnthropicUnauthorizedException)
        {
            throw new IsKuraliException("Yapay zekâ API anahtarı geçersiz. Lütfen appsettings.Local.json dosyasındaki anahtarı kontrol edin.");
        }
        catch (AnthropicRateLimitException)
        {
            throw new IsKuraliException("Yapay zekâ servisine çok sık istek gönderildi. Lütfen biraz sonra tekrar deneyin.");
        }
        catch (AnthropicOverloadedException)
        {
            throw new IsKuraliException("Yapay zekâ servisi şu anda yoğun. Lütfen birkaç dakika sonra tekrar deneyin.");
        }
        catch (AnthropicIOException)
        {
            throw new IsKuraliException("Yapay zekâ servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.");
        }
        catch (AnthropicServiceException ex)
        {
            throw new IsKuraliException($"Yapay zekâ servisi bir hata döndürdü: {ex.Message}");
        }

        if (yanit.StopReason == "refusal")
            throw new IsKuraliException("Yapay zekâ bu istek için öneri vermedi. Şikayet metnini düzenleyip tekrar deneyebilirsiniz.");
        if (yanit.StopReason == "max_tokens")
            throw new IsKuraliException("Yapay zekâ cevabı yarıda kesildi. Lütfen tekrar deneyin.");

        var metin = string.Concat(yanit.Content
            .Select(b => b.TryPickText(out var t) ? t.Text : string.Empty));
        return metin;
    }

    private static readonly JsonSerializerOptions JsonAyarlari = new() { PropertyNameCaseInsensitive = true };

    /// <summary>Modelin JSON cevabını nesneye çevirir; eksik/bozuk cevapta anlaşılır hata verir.</summary>
    internal static ArizaTeshisi YanitiCoz(string json)
    {
        ArizaTeshisi? sonuc;
        try
        {
            sonuc = JsonSerializer.Deserialize<ArizaTeshisi>(json, JsonAyarlari);
        }
        catch (JsonException)
        {
            sonuc = null;
        }

        if (sonuc is null || string.IsNullOrWhiteSpace(sonuc.Ozet))
            throw new IsKuraliException("Yapay zekâ beklenmeyen biçimde cevap verdi. Lütfen tekrar deneyin.");

        // Listeler JSON'da gelmezse null kalmasın.
        return sonuc with
        {
            GuvenlikUyarisi = sonuc.GuvenlikUyarisi ?? string.Empty,
            OlasiNedenler = sonuc.OlasiNedenler ?? [],
            OnerilenKontroller = sonuc.OnerilenKontroller ?? [],
            MuhtemelParcalar = sonuc.MuhtemelParcalar ?? []
        };
    }
}
