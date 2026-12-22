"""UML Aktivite Diyagramı — bir aracın servise gelişinden teslimine kadar iş emri akışı (kulvarlı)."""
from uml_ortak import *

G, Y = 1440, 1560
s = Svg(G, Y, "UML Aktivite Diyagramı — İş Emri Yaşam Döngüsü",
        "Kulvarlar (swimlane) işi kimin yaptığını gösterir. Durum adları IsEmriDurumu enum değerleridir.")

KULVAR = [("Müşteri", 20, 290), ("Servis Danışmanı", 290, 720), ("Usta", 720, 1080), ("Sistem (iş katmanı + veritabanı)", 1080, 1420)]
UST = 76
for i, (ad, x0, x1) in enumerate(KULVAR):
    s.dikdortgen(x0, UST, x1 - x0, Y - UST - 20, dolgu="#FAFBFD" if i % 2 == 0 else "white", kenar="#C9CFD8", kalinlik=1)
    s.dikdortgen(x0, UST, x1 - x0, 34, dolgu=MAVI_ACIK, kenar="#C9CFD8", kalinlik=1)
    s.yazi((x0 + x1) / 2, UST + 22, ad, boyut=14, kalin=True, hiza="middle", renk=MAVI)

M, D, DB, U, S = 155, 420, 612, 900, 1250


class Dugum:
    def __init__(self, x, y, w, h):
        self.x, self.y, self.w, self.h = x, y, w, h

    def ust(self): return (self.x, self.y - self.h / 2)
    def alt(self): return (self.x, self.y + self.h / 2)
    def sol(self): return (self.x - self.w / 2, self.y)
    def sag(self): return (self.x + self.w / 2, self.y)


def eylem(x, y, metin, w=210, renk=MAVI, zemin="white"):
    satirlar = metin.split("\n")
    h = 22 + 15 * len(satirlar)
    s.dikdortgen(x - w / 2, y - h / 2, w, h, dolgu=zemin, kenar=renk, kalinlik=1.4, r=12)
    for i, t in enumerate(satirlar):
        s.yazi(x, y + 4.5 + (i - (len(satirlar) - 1) / 2) * 15, t, boyut=12.5, hiza="middle")
    return Dugum(x, y, w, h)


def karar(x, y, metin="", w=150, h=62):
    s.cokgen([(x, y - h / 2), (x + w / 2, y), (x, y + h / 2), (x - w / 2, y)], dolgu="#FFF8E6", kenar=TURUNCU,
             kalinlik=1.4, ust=False)
    satirlar = metin.split("\n") if metin else []
    for i, t in enumerate(satirlar):
        s.yazi(x, y + 4 + (i - (len(satirlar) - 1) / 2) * 14, t, boyut=11.5, hiza="middle")
    return Dugum(x, y, w, h)


def birlestir(x, y):
    return karar(x, y, "", 26, 26)


def akis(*noktalar, etiket=None, konum=0.5, kayma=(0, -6)):
    s.ok(list(noktalar), son="dolu", etiket=etiket, etiket_konum=konum, etiket_kayma=kayma)


def koruma(x, y, metin, hiza="start"):
    s.yazi(x, y, metin, boyut=11.5, renk=TURUNCU, kalin=True, hiza=hiza, ust=True)


# ---- Düğümler ---------------------------------------------------------------
s.daire(M, 135, 11, dolgu=CIZGI, kenar=CIZGI)
a1 = eylem(M, 195, "Aracı servise getirir,\nşikâyetini anlatır", w=200)
d1 = karar(D, 275, "Müşteri\nkayıtlı mı?")
a2 = eylem(DB, 275, "Müşteriyi kaydet", w=170)
m1 = birlestir(D, 345)
d2 = karar(D, 410, "Araç\nkayıtlı mı?")
a3 = eylem(DB, 410, "Aracı kaydet\n(plaka, km)", w=170)
m2 = birlestir(D, 478)
a4 = eylem(D, 545, "İş emri aç: şikâyet, giriş km,\nusta, tahmini teslim", w=250)
a5 = eylem(S, 545, "İş emri no üret (IE-2026-xxxx)\nDurum = Kabul, geçmişe yaz", w=260, renk=GRI, zemin=GRI_ACIK)
a6 = eylem(U, 625, "Aracı incele\n(Durum: Arıza Tespiti)", w=210)
d3 = karar(U, 705, "Yapay zekâ\nönerisi?", w=140)
a7 = eylem(S, 705, "Claude API'ye iş emri ve araç\ngeçmişini gönder, öneriyi kaydet", w=270, renk=MOR, zemin=MOR_ACIK)
m3 = birlestir(U, 775)
a8 = eylem(U, 835, "Arıza tespitini yaz", w=190)
a9 = eylem(D, 835, "Müşteriye bilgi ver,\nfiyat onayı iste", w=210)
d4 = karar(D, 920, "Müşteri\nonaylıyor mu?", w=160)
a10 = eylem(DB, 920, "İş emrini\niptal et", w=150, renk="#B42318")
a11 = eylem(S, 920, "Kullanılan parçaları stoka\ngeri al, Durum = İptal", w=250, renk=GRI, zemin=GRI_ACIK)
d5 = karar(D, 1005, "Parça stokta\nvar mı?", w=150)
a12 = eylem(DB, 1005, "Parça tedarik, stok\ngirişi (Parça Bekleniyor)", w=180)
m4 = birlestir(D, 1078)
a13 = eylem(U, 1078, "Onarımı yap\n(Durum: Onarımda)", w=200)
a14 = eylem(U, 1155, "Parça / işçilik\nkalemlerini ekle", w=200)
a15 = eylem(S, 1155, "Stoktan düş; ara toplam,\niskonto, KDV hesapla", w=240, renk=GRI, zemin=GRI_ACIK)
a16 = eylem(U, 1232, "İşi bitir\n(Durum: Teslime Hazır)", w=200)
d6 = karar(D, 1310, "Son kontrol\nuygun mu?", w=150)
a17 = eylem(D, 1390, "Aracı teslim et", w=190)
a18 = eylem(S, 1390, "Teslim tarihini yaz,\niş emrini kilitle", w=220, renk=GRI, zemin=GRI_ACIK)
a19 = eylem(D, 1465, "Servis faturasını\nPDF olarak yazdır", w=200, renk=YESIL, zemin=YESIL_ACIK)
a20 = eylem(M, 1465, "Aracı teslim alır,\nödemeyi yapar", w=190)


def bitis(x, y):
    s.daire(x, y, 13, dolgu="white", kenar=CIZGI, kalinlik=1.6)
    s.daire(x, y, 8, dolgu=CIZGI, kenar=CIZGI)


bitis(M, 1528)
bitis(S, 990)

# ---- Akışlar ---------------------------------------------------------------
akis((M, 146), a1.ust())
akis(a1.sag(), (D, a1.y), d1.ust())
akis(d1.sag(), a2.sol())
koruma(d1.x + 78, d1.y - 8, "[hayır]")
akis(a2.alt(), (DB, m1.y), m1.sag())
akis(d1.alt(), m1.ust())
koruma(d1.x + 8, d1.y + 46, "[evet]")
akis(m1.alt(), d2.ust())
akis(d2.sag(), a3.sol())
koruma(d2.x + 78, d2.y - 8, "[hayır]")
akis(a3.alt(), (DB, m2.y), m2.sag())
akis(d2.alt(), m2.ust())
koruma(d2.x + 8, d2.y + 46, "[evet]")
akis(m2.alt(), a4.ust())
akis(a4.sag(), a5.sol())
akis(a5.alt(), (S, a6.y), a6.sag())
akis(a6.alt(), d3.ust())
akis(d3.sag(), a7.sol())
koruma(d3.x + 74, d3.y - 8, "[evet]")
akis(a7.alt(), (S, m3.y), m3.sag())
akis(d3.alt(), m3.ust())
koruma(d3.x + 8, d3.y + 46, "[hayır]")
akis(m3.alt(), a8.ust())
akis(a8.sol(), a9.sag())
akis(a9.alt(), d4.ust())
akis(d4.sag(), a10.sol())
koruma(d4.x + 84, d4.y - 8, "[hayır]")
akis(a10.sag(), a11.sol())
akis(a11.alt(), (S, 977))
akis(d4.alt(), d5.ust())
koruma(d4.x + 8, d4.y + 47, "[evet]")
akis(d5.sag(), a12.sol())
koruma(d5.x + 78, d5.y - 8, "[hayır]")
akis(a12.alt(), (DB, m4.y), m4.sag())
akis(d5.alt(), m4.ust())
koruma(d5.x + 8, d5.y + 46, "[evet]")
akis(m4.alt(), (D, 1108), (742, 1108), (742, 1068), (a13.x - a13.w / 2, 1068))
akis(a13.alt(), a14.ust())
akis(a14.sag(), a15.sol())
akis(a15.alt(), (S, a16.y), a16.sag())
akis(a16.sol(), (D, a16.y), d6.ust())
akis(d6.sag(), (768, d6.y), (768, 1090), (a13.x - a13.w / 2, 1090))
koruma(d6.x + 80, d6.y - 8, "[hayır] (Hazır → Onarımda)")
akis(d6.alt(), a17.ust())
koruma(d6.x + 8, d6.y + 46, "[evet]")
akis(a17.sag(), a18.sol())
akis(a18.alt(), (S, a19.y), a19.sag())
akis(a19.sol(), a20.sag())
akis(a20.alt(), (M, 1515))

# Notlar
not_kutusu(s, 28, 560, 250, [
    "Durum geçişleri IsEmri içindeki",
    "IzinliGecisler tablosuyla denetlenir;",
    "kural dışı geçiş IsKuraliException",
    "fırlatır. Her geçiş DurumGecmisi'ne",
    "tarih ve personelle kaydedilir."])
not_kutusu(s, 28, 1000, 250, [
    "Teslim ve iptal kararları",
    "müşteriyle ilgili olduğu için",
    "yalnız Yönetici ve Servis",
    "Danışmanı tarafından verilir."])
not_kutusu(s, 1100, 1268, 300, [
    "Kalemsiz iş emri teslim edilemez.",
    "Teslim edilen / iptal edilen iş",
    "salt okunur olur (DuzenlenebilirMi)."])

s.kaydet("uml_aktivite.svg")
print("uml_aktivite.svg")
