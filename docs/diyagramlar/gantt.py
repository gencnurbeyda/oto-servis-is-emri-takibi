"""GANTT şeması — 19–31 Aralık 2026. Planlanan (01_PROJE_PLANI) ve gerçekleşen (git commit tarihleri)."""
from svgcizim import *

GUNLER = list(range(19, 32))
GUN_ADLARI = {19: "Cmt", 20: "Paz", 21: "Pzt", 22: "Sal", 23: "Çar", 24: "Per", 25: "Cum", 26: "Cmt", 27: "Paz",
              28: "Pzt", 29: "Sal", 30: "Çar", 31: "Per"}
BUGUN = 22

# (grup, iş, planlanan (başlangıç, bitiş), gerçekleşen/tahmini (başlangıç, bitiş), durum)
#   durum: "bitti" | "suruyor" | "plan"
ISLER = [
    ("Planlama", "Föy incelemesi, gereksinimler, teknoloji kararları", (19, 19), (19, 19), "bitti"),
    ("Planlama", "Ortam: GitHub, Windows VM, VS 2026, PostgreSQL, DevExpress", (19, 20), (19, 20), "bitti"),
    ("Geliştirme", "Entities katmanı (soyut sınıflar, arayüz, enum)", (19, 19), (19, 19), "bitti"),
    ("Geliştirme", "DataAccess: EF Core, migration, Repository / Unit of Work", (20, 20), (19, 20), "bitti"),
    ("Geliştirme", "Business: servisler, iş kuralları, giriş-yetki + 28 test", (21, 21), (20, 20), "bitti"),
    ("Geliştirme", "Arayüz: giriş, Ribbon ana form, gösterge paneli", (22, 24), (21, 21), "bitti"),
    ("Geliştirme", "Arayüz: Müşteri, Araç, Parça/Stok, Personel ekranları", (22, 24), (21, 21), "bitti"),
    ("Geliştirme", "Arayüz: İş emirleri (liste, detay, kalemler, durumlar)", (22, 24), (21, 21), "bitti"),
    ("Geliştirme", "PDF raporu (XtraReports: iş emri formu / fatura)", (25, 25), (21, 21), "bitti"),
    ("Geliştirme", "Yapay zekâ entegrasyonu (Claude teşhis önerisi) + 2 test", (26, 26), (21, 21), "bitti"),
    ("Teslim hazırlığı", "Kurulum paketi (Inno Setup, setup.exe) ve deneme kurulumu", (27, 27), (21, 21), "bitti"),
    ("Teslim hazırlığı", "Test ve hata düzeltme (ekran görüntüleriyle kontrol)", (27, 27), (19, 27), "suruyor"),
    ("Rapor", "UML (Sınıf, Aktivite, Use-Case, Sıralama, Etkileşim) ve ER", (28, 29), (22, 22), "suruyor"),
    ("Rapor", "Rapor yazımı: ihtiyaçlar, ekran görüntüleri, eksiklikler", (28, 29), (23, 26), "plan"),
    ("Sunum", "Sunum slaytları ve soru-cevap çalışması", (30, 30), (27, 29), "plan"),
    ("Sunum", "Son kontroller ve prova", (30, 30), (30, 30), "plan"),
    ("Sürekli", "Öğrenme rehberi (her adımın açıklaması)", (19, 30), (19, 30), "suruyor"),
    ("Sürekli", "GitHub: düzenli commit ve README", (19, 31), (19, 31), "suruyor"),
    ("Teslim", "Proje teslimi ve sunum", (31, 31), (31, 31), "tas"),
]
TESLIM = 31

SOL, UST, SATIR, GUN_G = 520, 90, 32, 66
G = SOL + GUN_G * len(GUNLER) + 30
H = UST + 46 + SATIR * len(ISLER) + 120
s = Svg(G, H, "GANTT Şeması — Oto Servis İş Emri Takibi (19–31 Aralık 2026)",
        "Açık çubuk: ilk planlanan tarih. Koyu çubuk: gerçekleşen. Taralı: süren / kalan iş (tahmini). Gerçekleşen tarihler git commit geçmişinden alınmıştır.")
s.ekle('<defs><pattern id="tarama" width="8" height="8" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">'
       f'<rect width="8" height="8" fill="{MAVI_ACIK}"/><line x1="0" y1="0" x2="0" y2="8" stroke="{MAVI}" stroke-width="3"/></pattern></defs>')


def gx(gun):
    return SOL + (gun - GUNLER[0]) * GUN_G


# Gün başlıkları
for g in GUNLER:
    x = gx(g)
    hafta_sonu = GUN_ADLARI[g] in ("Cmt", "Paz")
    s.dikdortgen(x, UST, GUN_G, 46, dolgu=MAVI if g != TESLIM else TURUNCU, kenar="white", kalinlik=1)
    s.yazi(x + GUN_G / 2, UST + 20, f"{g} Ara", boyut=12.5, kalin=True, renk="white", hiza="middle")
    s.yazi(x + GUN_G / 2, UST + 37, GUN_ADLARI[g], boyut=11, renk="#D6E2F3", hiza="middle")
    if hafta_sonu:
        s.dikdortgen(x, UST + 46, GUN_G, SATIR * len(ISLER), dolgu="#F3F5F8", kenar="none")
s.dikdortgen(20, UST, SOL - 20, 46, dolgu=MAVI, kenar="white")
s.yazi(32, UST + 28, "Grup / İş", boyut=13, kalin=True, renk="white")

y0 = UST + 46
onceki_grup = None
for i, (grup, is_, plan, ger, durum) in enumerate(ISLER):
    y = y0 + i * SATIR
    if i % 2 == 1:
        s.dikdortgen(20, y, G - 50, SATIR, dolgu="#00000008", kenar="none")
    if grup != onceki_grup:
        s.cizgi(20, y, G - 30, y, renk="#C9CFD8", kalinlik=1)
        s.yazi(30, y + 20, grup, boyut=11.5, kalin=True, renk=TURUNCU)
        onceki_grup = grup
    s.yazi(140, y + 20, is_, boyut=12)
    if durum == "tas":
        tx, ty = gx(ger[0]) + GUN_G / 2, y + SATIR / 2
        s.cokgen([(tx, ty - 11), (tx + 11, ty), (tx, ty + 11), (tx - 11, ty)], dolgu=TURUNCU, kenar=TURUNCU)
        continue
    # planlanan
    x1, x2 = gx(plan[0]) + 4, gx(plan[1] + 1) - 4
    s.dikdortgen(x1, y + 5, x2 - x1, 9, dolgu="#C8D6EC", kenar="none", r=3)
    # gerçekleşen / tahmini
    x1, x2 = gx(ger[0]) + 4, gx(ger[1] + 1) - 4
    if durum == "bitti":
        s.dikdortgen(x1, y + 15, x2 - x1, 12, dolgu=MAVI, kenar="none", r=3)
    elif durum == "suruyor":
        bx = min(x2, gx(BUGUN + 1) - 4)
        if bx > x1:
            s.dikdortgen(x1, y + 15, bx - x1, 12, dolgu=MAVI, kenar="none", r=3)
        if x2 > bx:
            s.dikdortgen(max(bx, x1), y + 15, x2 - max(bx, x1), 12, dolgu="url(#tarama)", kenar=MAVI, kalinlik=1, r=3)
    else:
        s.dikdortgen(x1, y + 15, x2 - x1, 12, dolgu="url(#tarama)", kenar=MAVI, kalinlik=1, r=3)

# Dikey gün çizgileri
for g in GUNLER + [32]:
    s.cizgi(gx(g), y0, gx(g), y0 + SATIR * len(ISLER), renk="#E1E5EB", kalinlik=1)

# Bugün çizgisi
bx = gx(BUGUN) + GUN_G / 2
s.cizgi(bx, UST + 46, bx, y0 + SATIR * len(ISLER) + 8, renk="#B42318", kalinlik=1.6, kesik=True, ust=True)
s.yazi(bx, y0 + SATIR * len(ISLER) + 24, "bugün (22 Ara)", boyut=11.5, kalin=True, renk="#B42318", hiza="middle", ust=True)

# Lejant
ly = y0 + SATIR * len(ISLER) + 50
s.dikdortgen(SOL, ly, 40, 9, dolgu="#C8D6EC", kenar="none", r=3)
s.yazi(SOL + 48, ly + 9, "Planlanan", boyut=12)
s.dikdortgen(SOL + 150, ly - 1, 40, 12, dolgu=MAVI, kenar="none", r=3)
s.yazi(SOL + 198, ly + 9, "Gerçekleşen", boyut=12)
s.dikdortgen(SOL + 310, ly - 1, 40, 12, dolgu="url(#tarama)", kenar=MAVI, kalinlik=1, r=3)
s.yazi(SOL + 358, ly + 9, "Süren / kalan (tahmini)", boyut=12)
s.cokgen([(SOL + 540, ly - 4), (SOL + 549, ly + 5), (SOL + 540, ly + 14), (SOL + 531, ly + 5)], dolgu=TURUNCU, kenar=TURUNCU)
s.yazi(SOL + 558, ly + 9, "Kilometre taşı", boyut=12)
s.yazi(30, ly + 9, "Kodlama planın önünde bitti; kazanılan süre rapor ve sunuma ayrıldı.", boyut=11.5,
       renk=GRI, italik=True)

s.kaydet("gantt.svg")
print("gantt.svg")
