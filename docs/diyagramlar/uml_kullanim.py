"""UML Kullanım Senaryosu (Use-Case) Diyagramı — roller ve yetkiler koddaki Oturum.YetkiKontrol çağrılarına göre."""
from uml_ortak import *

s = Svg(1560, 1130, "UML Kullanım Senaryosu (Use-Case) Diyagramı",
        "Aktörler, sistemdeki rollerdir (PersonelRolu). Yetkiler iş katmanında Oturum.YetkiKontrol() ile denetlenir.")


class Senaryo:
    def __init__(self, x, y, metin, w=200, h=46, renk=MAVI, zemin=MAVI_ACIK):
        self.x, self.y, self.rx, self.ry = x, y, w / 2, h / 2
        s.elips(x, y, self.rx, self.ry, dolgu=zemin, kenar=renk, kalinlik=1.4)
        satirlar = metin.split("\n")
        for i, t in enumerate(satirlar):
            s.yazi(x, y + 4.5 + (i - (len(satirlar) - 1) / 2) * 15, t, boyut=12.5, hiza="middle")

    def kenar(self, tx, ty):
        a = math.atan2(ty - self.y, tx - self.x)
        # elips üzerindeki nokta (yaklaşık, parametrik)
        t = math.atan2(math.sin(a) * self.rx, math.cos(a) * self.ry)
        return self.x + self.rx * math.cos(t), self.y + self.ry * math.sin(t)


def bagla(aktor_xy, sen: Senaryo):
    ax, ay = aktor_xy
    # Aktör soldaysa baloncuğun sol ucuna, sağdaysa sağ ucuna bağlanır (çizgiler baloncukları kesmesin).
    ex, ey = (sen.x - sen.rx if ax < sen.x else sen.x + sen.rx), sen.y
    s.cizgi(ax, ay, ex, ey, kalinlik=1.2)


def bagimlilik(kaynak: Senaryo, hedef: Senaryo, etiket):
    x1, y1 = kaynak.kenar(hedef.x, hedef.y)
    x2, y2 = hedef.kenar(kaynak.x, kaynak.y)
    s.ok([(x1, y1), (x2, y2)], son="acik", kesik=True, etiket=etiket, etiket_kayma=(0, -4), etiket_boyut=11)


# Sistem sınırı
SX, SY, SW, SH = 300, 80, 1040, 1030
s.dikdortgen(SX, SY, SW, SH, dolgu="#FBFCFE", kenar=MAVI, kalinlik=1.6, r=10)
s.yazi(SX + SW / 2, SY + 26, "Oto Servis İş Emri Takibi Sistemi", boyut=15, kalin=True, hiza="middle", renk=MAVI)

# ---- Aktörler ------------------------------------------------------------
AX, SAGX = 130, 1450
aktor(s, AX, 100, "Personel\n(tüm roller)")
aktor(s, AX, 360, "Yönetici")
aktor(s, AX, 680, "Servis\nDanışmanı")
aktor(s, SAGX, 650, "Usta")
aktor(s, SAGX, 900, "Claude API\n(dış sistem)", renk=MOR)
s.yazi(SAGX, 888, "«sistem»", boyut=11, hiza="middle", renk=MOR)

# Aktör kalıtımı: Yönetici → Danışman → Personel, Usta → Personel
s.ok([(AX - 22, 720), (40, 720), (40, 140), (AX - 22, 140)], son="kalitim")          # Danışman → Personel
s.ok([(AX + 26, 410), (AX + 50, 410), (AX + 50, 712), (AX + 26, 712)], son="kalitim")  # Yönetici → Danışman
s.yazi(AX + 56, 560, "Yönetici, danışmanın", boyut=10.5, renk=GRI, italik=True)
s.yazi(AX + 56, 574, "her işini yapabilir", boyut=10.5, renk=GRI, italik=True)
s.ok([(SAGX, 650), (SAGX, 60), (AX + 40, 60), (AX + 40, 98)], son="kalitim")         # Usta → Personel
s.yazi(SAGX - 8, 76, "Usta da bir Personel'dir", boyut=10.5, renk=GRI, italik=True, hiza="end")

P = (AX + 22, 130)
Y = (AX + 22, 390)
D = (AX + 22, 710)
U = (SAGX - 22, 680)

C1, C2, C3 = 520, 840, 1170

# ---- Ortak (tüm roller) ---------------------------------------------------
ortak = [Senaryo(470, 140, "Giriş Yap"), Senaryo(530, 192, "Şifresini Değiştir"),
         Senaryo(600, 247, "Gösterge Panelini İncele", w=220), Senaryo(670, 300, "İş Emirlerini\nListele / Filtrele")]
for o in ortak:
    bagla(P, o)
dogrula = Senaryo(C2, 140, "Şifre Doğrula\n(PBKDF2)", w=180, renk=GRI, zemin=GRI_ACIK)
bagimlilik(ortak[0], dogrula, "«include»")

# ---- Yalnız yönetici ------------------------------------------------------
yon = [Senaryo(C1, 370, "Personel Yönet\n(ekle, pasife al, şifre sıfırla)", w=240, h=50),
       Senaryo(C1, 425, "Parça / Kategori Sil", w=210),
       Senaryo(C1, 478, "İlk Kurulum\n(ilk yönetici hesabı)", w=210)]
for o in yon:
    bagla(Y, o)

# ---- Danışman (ve yönetici) — ortadaki koridor ortak işlere ayrıldı -----------
dan = [Senaryo(C1, 532, "Müşteri Yönet"), Senaryo(C1, 586, "Araç Yönet"),
       Senaryo(480, 645, "Parça ve Stok Yönet\n(stok girişi)", w=210),
       Senaryo(470, 815, "İş Emri Aç"), Senaryo(540, 868, "İskonto / KDV Belirle"),
       Senaryo(610, 921, "Aracı Teslim Et"), Senaryo(680, 974, "İş Emrini İptal Et")]
for d in dan:
    bagla(D, d)
teslim, iptal = dan[5], dan[6]

# ---- Danışman + Usta ortak işler ----------------------------------------
ortak_is = [Senaryo(C2, 650, "Durumu Güncelle\n(geçiş kurallarıyla)", w=210),
            Senaryo(C2, 728, "Arıza Tespitini Gir", w=200),
            Senaryo(C2, 806, "İş Kalemlerini Yönet\n(parça / işçilik ekle, sil)", w=230, h=50)]
for o in ortak_is:
    bagla(D, o)
    bagla(U, o)

gecmis = Senaryo(C3, 545, "Durum Geçmişine Yaz", w=200, renk=GRI, zemin=GRI_ACIK)
bagimlilik(ortak_is[0], gecmis, "«include»")
ai = Senaryo(C3, 900, "Yapay Zekâ Teşhis\nÖnerisi Al", w=200, renk=MOR, zemin=MOR_ACIK)
bagimlilik(ai, ortak_is[1], "«extend»")
s.cizgi(ai.x + ai.rx, ai.y, SAGX - 22, 930, kalinlik=1.2, renk=MOR)
s.cizgi(*U, *ai.kenar(*U), kalinlik=1.2)
stok = Senaryo(C2, 882, "Stoktan Düş", w=160, renk=GRI, zemin=GRI_ACIK)
bagimlilik(ortak_is[2], stok, "«include»")
pdf = Senaryo(C2 + 100, 955, "Fatura / İş Emri\nPDF Çıktısı Al", w=200, renk=YESIL, zemin=YESIL_ACIK)
bagimlilik(pdf, teslim, "«extend»")
iade = Senaryo(680, 1050, "Parçaları Stoka\nGeri Al", w=190, renk=GRI, zemin=GRI_ACIK)
bagimlilik(iptal, iade, "«include»")

not_kutusu(s, 1000, 300, 320, [
    "Usta: teslim/iptal yapamaz, iskonto-KDV",
    "değiştiremez, müşteri-araç-parça kaydedemez.",
    "Bu kurallar arayüzde düğme gizlenerek ve",
    "iş katmanında YetkiException ile korunur."])

s.yazi(SX + SW - 14, SY + SH - 14, "Gri: başka senaryoya dahil edilen (include) sistem adımları.",
       boyut=11, renk=GRI, italik=True, hiza="end")

s.kaydet("uml_kullanim_senaryosu.svg")
print("uml_kullanim_senaryosu.svg")
