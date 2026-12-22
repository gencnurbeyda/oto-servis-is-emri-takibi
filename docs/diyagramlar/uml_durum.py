"""UML Durum Makinesi (State Machine) Diyagramı — IsEmri.Durum. Geçişler IsEmri.IzinliGecisler tablosundan birebir."""
from uml_ortak import *

s = Svg(1480, 700, "UML Durum (State Machine) Diyagramı — İş Emri Durumları",
        "Geçişler IsEmri.IzinliGecisler sözlüğünden alınmıştır. Tabloda olmayan her geçiş IsKuraliException fırlatır.")


class Durum:
    def __init__(self, x, y, ad, alt=None, w=170, renk=MAVI, zemin=MAVI_ACIK):
        self.x, self.y, self.w = x, y, w
        self.h = 54 if alt else 44
        s.dikdortgen(x - w / 2, y - self.h / 2, w, self.h, dolgu=zemin, kenar=renk, kalinlik=1.6, r=14)
        s.yazi(x, y + (-4 if alt else 5), ad, boyut=13.5, kalin=True, hiza="middle", renk=renk)
        if alt:
            s.cizgi(x - w / 2, y + 3, x + w / 2, y + 3, renk=renk, kalinlik=1)
            s.yazi(x, y + 19, alt, boyut=10.5, hiza="middle", renk=GRI)

    def k(self, yon, kayma=0):
        return {"sol": (self.x - self.w / 2, self.y + kayma), "sag": (self.x + self.w / 2, self.y + kayma),
                "ust": (self.x + kayma, self.y - self.h / 2), "alt": (self.x + kayma, self.y + self.h / 2)}[yon]


def gecis(*n, etiket=None, konum=0.5, kayma=(0, -6)):
    s.ok(list(n), son="acik", etiket=etiket, etiket_konum=konum, etiket_kayma=kayma, etiket_boyut=11)


Y = 230
kabul = Durum(210, Y, "Kabul Edildi", "entry / no üret, geçmişe yaz")
ariza = Durum(460, Y, "Arıza Tespiti")
onarim = Durum(760, Y, "Onarımda")
hazir = Durum(1030, Y, "Teslime Hazır")
teslim = Durum(1290, Y, "Teslim Edildi", "entry / tarih yaz, kilitle", renk=YESIL, zemin=YESIL_ACIK)
parca = Durum(610, 400, "Parça Bekleniyor", w=180)
iptal = Durum(560, 580, "İptal Edildi", "entry / parçalar stoka döner", w=260, renk="#B42318", zemin="#FDECEA")

# Başlangıç ve bitiş
s.daire(40, Y, 11, dolgu=CIZGI, kenar=CIZGI)
gecis((51, Y), kabul.k("sol"))
s.yazi(75, Y - 34, "OlusturAsync()", boyut=11, hiza="middle")


def bitis(x, y):
    s.daire(x, y, 13, dolgu="white", kenar=CIZGI, kalinlik=1.6)
    s.daire(x, y, 8, dolgu=CIZGI, kenar=CIZGI)


bitis(1420, Y)
gecis(teslim.k("sag"), (1407, Y))
bitis(830, 580)
gecis(iptal.k("sag"), (817, 580))

# Ana akış
gecis(kabul.k("sag"), ariza.k("sol"))
gecis(ariza.k("sag"), onarim.k("sol"), etiket="[usta atanmış]")
gecis(onarim.k("sag"), hazir.k("sol"))
gecis(hazir.k("sag"), teslim.k("sol"), etiket="[en az 1 kalem]", kayma=(0, -8))

# Hazır → Onarımda (geri dönüş)
gecis(hazir.k("ust"), (hazir.x, 140), (onarim.x, 140), onarim.k("ust"), etiket="kontrolde sorun çıktı", konum=0.5)

# Parça bekleme döngüsü
gecis(ariza.k("alt", 30), (ariza.x + 30, parca.y), parca.k("sol"), etiket="parça stokta yok", konum=0.3, kayma=(62, 0))
gecis(parca.k("sag", -8), (onarim.x - 30, parca.y - 8), onarim.k("alt", -30), etiket="parça geldi", konum=0.35,
      kayma=(0, -8))
gecis(onarim.k("alt", 10), (onarim.x + 10, parca.y + 10), parca.k("sag", 10), etiket="eksik parça", konum=0.72,
      kayma=(0, 18))

# İptal geçişleri (teslime hazır ve sonrası iptal edilemez)
gecis(kabul.k("alt"), (kabul.x, iptal.y), iptal.k("sol"), etiket="iptal", konum=0.75)
gecis(ariza.k("alt", -20), (ariza.x - 20, iptal.y - iptal.h / 2))
gecis(parca.k("alt", -20), (parca.x - 20, iptal.y - iptal.h / 2))
gecis(onarim.k("alt", 50), (onarim.x + 50, 530), (iptal.x + 100, 530), (iptal.x + 100, iptal.y - iptal.h / 2))

not_kutusu(s, 960, 400, 470, [
    "Her geçişte IsEmri.DurumDegistir() çağrılır:",
    "  1) IzinliGecisler[Durum] yeni durumu içeriyor mu? değilse hata",
    "  2) DurumGecmisi'ne (eski, yeni, tarih, personel, not) eklenir",
    "Teslim Edildi ve İptal Edildi son durumlardır: iş emri salt okunur",
    "olur, kalem eklenemez (DuzenlenebilirMi = false).",
    "Onarımda'ya her girişte usta atanmış olmalı (IsEmriServisi).",
    "Teslim ve iptal: yalnız Yönetici / Servis Danışmanı (usta yapamaz)."])

s.kaydet("uml_durum.svg")
print("uml_durum.svg")
