"""UML Sıralama (Sequence) Diyagramı — "Yapay zekâ teşhis önerisi al" (IsEmriDetayFormu → YapayZekaServisi → Claude)."""
from uml_ortak import *

G, H = 1480, 1300
s = Svg(G, H, "UML Sıralama (Sequence) Diyagramı — Yapay Zekâ Teşhis Önerisi",
        "Mesaj adları koddaki metotlardır (IsEmriDetayFormu.YapayZekaOnerisiAlAsync, YapayZekaServisi.TeshisOnerAsync).")

UST, ALT = 90, H - 40
katilimcilar = {}


def katilimci(anahtar, x, ad, stereotip=None, aktor_mu=False, renk=MAVI, zemin=MAVI_ACIK):
    katilimcilar[anahtar] = x
    if aktor_mu:
        aktor(s, x, UST - 8, ad, boyut=0.62)
        bas = UST + 72
    else:
        w = max(metin_genisligi(ad, 13, True) + 26, 150)
        s.dikdortgen(x - w / 2, UST, w, 50, dolgu=zemin, kenar=renk, kalinlik=1.5)
        if stereotip:
            s.yazi(x, UST + 18, f"«{stereotip}»", boyut=10.5, hiza="middle", renk=GRI)
        s.yazi(x, UST + (38 if stereotip else 30), ad, boyut=13, kalin=True, hiza="middle", renk=renk)
        bas = UST + 50
    s.cizgi(x, bas, x, ALT, renk="#9AA3B0", kalinlik=1.1, kesik=True)


def aktivasyon(anahtar, y1, y2, kayma=0):
    x = katilimcilar[anahtar] + kayma
    s.dikdortgen(x - 6, y1, 12, y2 - y1, dolgu="#DCE6F5", kenar=MAVI, kalinlik=1.1, ust=False)


def mesaj(k1, k2, y, metin, donus=False, k1_kayma=6, k2_kayma=-6):
    x1, x2 = katilimcilar[k1], katilimcilar[k2]
    if x2 < x1:
        k1_kayma, k2_kayma = -k1_kayma, -k2_kayma
    x1, x2 = x1 + k1_kayma, x2 + k2_kayma
    s.ok([(x1, y), (x2, y)], son="acik" if donus else "dolu", kesik=donus)
    hiza = "middle"
    s.yazi((x1 + x2) / 2, y - 7, metin, boyut=11.5, hiza=hiza, renk=GRI if donus else "#1D232E", arka_plan="white")


def oz_mesaj(k, y, metin, h=24):
    x = katilimcilar[k] + 6
    s.ok([(x, y), (x + 40, y), (x + 40, y + h), (x + 6, y + h)], son="dolu")
    s.yazi(x + 50, y + h / 2 + 4, metin, boyut=11.5, arka_plan="white")


def parca(x1, y1, x2, y2, tur, kosullar):
    """Birleşik parça (combined fragment): alt / opt / break. kosullar: [(y, '[koşul]'), ...]"""
    s.dikdortgen(x1, y1, x2 - x1, y2 - y1, dolgu="none", kenar="#6B7280", kalinlik=1.2, ust=True)
    w = metin_genisligi(tur, 12, True) + 18
    s.cokgen([(x1, y1), (x1 + w, y1), (x1 + w, y1 + 14), (x1 + w - 8, y1 + 22), (x1, y1 + 22)],
             dolgu="#EEF0F3", kenar="#6B7280", kalinlik=1.2)
    s.yazi(x1 + 7, y1 + 16, tur, boyut=12, kalin=True, ust=True)
    for i, (yy, kosul) in enumerate(kosullar):
        if i > 0:
            s.cizgi(x1, yy - 14, x2, yy - 14, renk="#6B7280", kalinlik=1.1, kesik=True, ust=True)
        s.yazi(x1 + w + 10 if i == 0 else x1 + 10, yy + (2 if i == 0 else 0), kosul, boyut=11.5, renk=TURUNCU,
               kalin=True, ust=True)


katilimci("usta", 80, "Usta", aktor_mu=True)
katilimci("form", 300, "IsEmriDetayFormu", "form (UI)")
katilimci("servis", 600, "YapayZekaServisi", "servis (Business)", renk=TURUNCU, zemin=TURUNCU_ACIK)
katilimci("uow", 880, "UnitOfWork / IsEmriRepository", "DataAccess", renk=YESIL, zemin=YESIL_ACIK)
katilimci("db", 1130, "PostgreSQL", "veritabanı", renk=GRI, zemin=GRI_ACIK)
katilimci("claude", 1350, "Claude API", "dış sistem", renk=MOR, zemin=MOR_ACIK)

aktivasyon("form", 190, 1215)
aktivasyon("servis", 268, 1070)
aktivasyon("uow", 395, 485)
aktivasyon("uow", 515, 605)
aktivasyon("uow", 915, 1030)
aktivasyon("db", 422, 455)
aktivasyon("db", 542, 575)
aktivasyon("db", 972, 1000)
aktivasyon("claude", 690, 735)

mesaj("usta", "form", 190, "\"Teşhis Önerisi Al\" tıklar", k1_kayma=0)
oz_mesaj("form", 210, "ShowOverlayForm()  — bekleme göstergesi")
mesaj("form", "servis", 268, "await TeshisOnerAsync(isEmriId)")

parca(250, 285, 1440, 362, "break", [(306, "[HazirMi == false]  (API anahtarı tanımlı değil)")])
mesaj("servis", "form", 340, "IsKuraliException(\"API anahtarı tanımlı değil...\")", donus=True)

mesaj("servis", "uow", 395, "IsEmirleri.DetayliGetirAsync(id)")
mesaj("uow", "db", 422, "SELECT iş emri + araç + müşteri + kalemler")
mesaj("db", "uow", 455, "satırlar", donus=True)
mesaj("uow", "servis", 485, "isEmri", donus=True)
mesaj("servis", "uow", 515, "IsEmirleri.AracGecmisiAsync(aracId)")
mesaj("uow", "db", 542, "SELECT aracın önceki iş emirleri")
mesaj("db", "uow", 575, "satırlar", donus=True)
mesaj("uow", "servis", 605, "son 5 iş emri", donus=True)
oz_mesaj("servis", 628, "IstemOlustur(isEmri, gecmis)  — Türkçe istem")

mesaj("servis", "claude", 690, "Beta.Messages.Create(model, sistem istemi, istem, JSON şeması, fallbacks)")
mesaj("claude", "servis", 735, "yanıt: JSON metni + stop_reason", donus=True)

parca(250, 755, 1440, 884, "alt", [(776, "[HTTP 401 / 429 / 529 / bağlantı hatası]  veya  [stop_reason = refusal | max_tokens]"),
                                    (842, "[else]")])
mesaj("servis", "form", 810, "IsKuraliException(anlaşılır Türkçe mesaj)", donus=True)
oz_mesaj("servis", 852, "YanitiCoz(json) → ArizaTeshisi  (şema dışıysa IsKuraliException)")

mesaj("servis", "uow", 915, "GetirAsync(id);  YapayZekaOnerisi = teshis.MetinOlarakBicimle()")
mesaj("servis", "uow", 945, "KaydetAsync()")
mesaj("uow", "db", 972, "UPDATE \"IsEmirleri\" SET \"YapayZekaOnerisi\" = ...")
mesaj("db", "uow", 1000, "1 satır", donus=True)
mesaj("uow", "servis", 1030, "tamam", donus=True)
mesaj("servis", "form", 1070, "ArizaTeshisi", donus=True)

parca(40, 1088, 560, 1150, "opt", [(1108, "[GuvenlikUyarisi dolu]")])
mesaj("form", "usta", 1135, "Mesaj.Uyari(güvenlik uyarısı)", k2_kayma=0)
oz_mesaj("form", 1165, "CloseOverlayForm();  await YukleAsync()")
mesaj("form", "usta", 1215, "öneri sekmede gösterilir", donus=True, k2_kayma=0)

not_kutusu(s, 700, 1110, 560, [
    "async / await: Claude'un cevabı saniyeler sürebilir; bu sırada arayüz donmaz.",
    "Hatalar her zaman IsKuraliException'a çevrilir; form Mesaj.Hata() ile gösterir.",
    "API anahtarı koda yazılmaz: appsettings.Local.json veya ortam değişkeninden okunur."])

s.kaydet("uml_sira.svg")
print("uml_sira.svg")
