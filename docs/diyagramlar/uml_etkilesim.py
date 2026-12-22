"""UML Etkileşime Genel Bakış (Interaction Overview) Diyagramı.
Aktivite akışı + düğümlerin yerinde etkileşimler: 'ref' (başka diyagrama gönderme) ve satır içi 'sd' çerçeveleri."""
from uml_ortak import *

G, H = 1400, 1440
s = Svg(G, H, "UML Etkileşime Genel Bakış (Interaction Overview) Diyagramı",
        "Bir iş emrinin baştan sona etkileşimleri. 'ref' çerçeveleri başka diyagramlara, 'sd' çerçeveleri satır içi sıralama parçalarına karşılık gelir.")

CX = 640


def etiket_kutusu(x, y, metin):
    w = metin_genisligi(metin, 12, True) + 18
    s.cokgen([(x, y), (x + w, y), (x + w, y + 14), (x + w - 8, y + 22), (x, y + 22)], dolgu="#EEF0F3",
             kenar="#4B5563", kalinlik=1.2)
    s.yazi(x + 7, y + 16, metin, boyut=12, kalin=True, ust=True)


def ref(x, y, w, metin, renk=MAVI, zemin=MAVI_ACIK):
    satirlar = metin.split("\n")
    h = 34 + 15 * len(satirlar)
    s.dikdortgen(x - w / 2, y, w, h, dolgu=zemin, kenar=renk, kalinlik=1.4)
    etiket_kutusu(x - w / 2, y, "ref")
    for i, t in enumerate(satirlar):
        s.yazi(x, y + 30 + i * 15, t, boyut=12.5 if i == 0 else 11.5, kalin=i == 0, hiza="middle",
               renk="#1D232E" if i == 0 else GRI)
    return (x, y, w, h)


def karar(x, y, metin, w=170, h=64):
    s.cokgen([(x, y - h / 2), (x + w / 2, y), (x, y + h / 2), (x - w / 2, y)], dolgu="#FFF8E6", kenar=TURUNCU,
             kalinlik=1.4, ust=False)
    satirlar = metin.split("\n")
    for i, t in enumerate(satirlar):
        s.yazi(x, y + 4 + (i - (len(satirlar) - 1) / 2) * 14, t, boyut=11.5, hiza="middle")


def birlestir(x, y):
    s.cokgen([(x, y - 13), (x + 13, y), (x, y + 13), (x - 13, y)], dolgu="#FFF8E6", kenar=TURUNCU, kalinlik=1.4,
             ust=False)


def akis(*n):
    s.ok(list(n), son="dolu")


def koruma(x, y, metin, hiza="start"):
    s.yazi(x, y, metin, boyut=11.5, renk=TURUNCU, kalin=True, hiza=hiza, ust=True)


class SatirIciSd:
    """Satır içi küçük sıralama diyagramı çerçevesi."""

    def __init__(self, x1, y1, x2, y2, ad, katilimcilar):
        self.y1, self.y2 = y1, y2
        s.dikdortgen(x1, y1, x2 - x1, y2 - y1, dolgu="white", kenar="#4B5563", kalinlik=1.4)
        etiket_kutusu(x1, y1, f"sd {ad}")
        self.k = {}
        for anahtar, x, ad_k, renk in katilimcilar:
            self.k[anahtar] = x
            w = max(metin_genisligi(ad_k, 12, True) + 20, 120)
            s.dikdortgen(x - w / 2, y1 + 32, w, 28, dolgu="white", kenar=renk, kalinlik=1.3)
            s.yazi(x, y1 + 51, ad_k, boyut=12, kalin=True, hiza="middle", renk=renk)
            s.cizgi(x, y1 + 60, x, y2 - 10, renk="#9AA3B0", kalinlik=1, kesik=True)

    def m(self, a, b, y, metin, donus=False):
        x1, x2 = self.k[a], self.k[b]
        d = 4 if x2 > x1 else -4
        s.ok([(x1 + d, y), (x2 - d, y)], son="acik" if donus else "dolu", kesik=donus)
        s.yazi((x1 + x2) / 2, y - 6, metin, boyut=11, hiza="middle", renk=GRI if donus else "#1D232E",
               arka_plan="white")

    def oz(self, a, y, metin):
        x = self.k[a] + 4
        s.ok([(x, y), (x + 30, y), (x + 30, y + 16), (x + 2, y + 16)], son="dolu")
        s.yazi(x + 38, y + 12, metin, boyut=11, arka_plan="white")


# ---- Akış -------------------------------------------------------------------
s.daire(CX, 92, 11, dolgu=CIZGI, kenar=CIZGI)
f1 = ref(CX, 120, 420, "Giriş Yap\nKimlikServisi.GirisYapAsync — PBKDF2 şifre doğrulama")
akis((CX, 103), (CX, 120))
karar(CX, 245, "İlk kurulum\ngerekli mi?")
akis((CX, f1[1] + f1[3]), (CX, 213))
f1b = ref(1060, 218, 360, "İlk Kurulum\nIlkYoneticiyiOlusturAsync — ilk yönetici hesabı")
akis((CX + 85, 245), (1060 - 180, 245))
koruma(CX + 92, 238, "[evet]")
birlestir(CX, 318)
akis((CX, 277), (CX, 305))
koruma(CX + 8, 295, "[hayır]")
akis((1060, f1b[1] + f1b[3]), (1060, 318), (CX + 13, 318))

# sd İş Emri Aç
sd1 = SatirIciSd(150, 352, 1250, 640, "İş Emri Aç", [
    ("form", 270, ":YeniIsEmriFormu", MAVI), ("servis", 530, ":IsEmriServisi", TURUNCU),
    ("uow", 800, ":UnitOfWork", YESIL), ("ie", 1080, "IsEmri", TURUNCU)])
akis((CX, 331), (CX, 352))
sd1.m("form", "servis", 438, "OlusturAsync(aracId, sikayet, km, ustaId, teslim)")
sd1.oz("servis", 452, "Oturum.YetkiKontrol(Yönetici, Danışman)")
sd1.m("servis", "uow", 502, "Araclar.GetirAsync · açık iş emri var mı?")
sd1.m("servis", "uow", 532, "IsEmirleri.SonrakiIsEmriNoAsync()")
sd1.m("uow", "servis", 556, "\"IE-2026-0012\"", donus=True)
sd1.m("servis", "ie", 584, "«create» Olustur(no, aracId, danismanId, sikayet, km)")
sd1.m("servis", "uow", 612, "EkleAsync(isEmri) · KaydetAsync()")
sd1.m("servis", "form", 630, "isEmri", donus=True)

birlestir(CX, 676)
akis((CX, 640), (CX, 663))

# sd Durum Güncelle
sd2 = SatirIciSd(150, 712, 1250, 960, "Durumu Güncelle", [
    ("form", 270, ":IsEmriDetayFormu", MAVI), ("servis", 530, ":IsEmriServisi", TURUNCU),
    ("uow", 800, ":UnitOfWork", YESIL), ("ie", 1080, ":IsEmri", TURUNCU)])
akis((CX, 689), (CX, 712))
sd2.m("form", "servis", 798, "DurumDegistirAsync(id, yeniDurum, not)")
sd2.m("servis", "uow", 826, "IsEmirleri.DetayliGetirAsync(id)")
sd2.m("uow", "servis", 850, "isEmri", donus=True)
sd2.m("servis", "ie", 878, "DurumDegistir(yeni, personelId, not)")
sd2.oz("ie", 890, "IzinliGecisler kontrolü")
s.yazi(1114, 930, "+ DurumGecmisi'ne ekle", boyut=11, arka_plan="white")
sd2.m("servis", "uow", 940, "KaydetAsync()")

karar(CX, 1020, "Yapay zekâ önerisi\nisteniyor mu?", w=190)
akis((CX, 960), (CX, 988))
f3 = ref(1060, 994, 360, "Yapay Zekâ Teşhis Önerisi\n(ayrıntı: Sıralama Diyagramı)", renk=MOR, zemin=MOR_ACIK)
akis((CX + 95, 1020), (1060 - 180, 1020))
koruma(CX + 102, 1013, "[evet]")
birlestir(CX, 1092)
akis((CX, 1052), (CX, 1079))
koruma(CX + 8, 1070, "[hayır]")
akis((1060, f3[1] + f3[3]), (1060, 1092), (CX + 13, 1092))

f4 = ref(CX, 1120, 420, "Parça / İşçilik Kalemi Ekle\nParcaEkleAsync (stoktan düşer) · IscilikEkleAsync")
akis((CX, 1105), (CX, 1120))
karar(CX, 1240, "İş teslime\nhazır mı?")
akis((CX, f4[1] + f4[3]), (CX, 1208))
# [hayır] → durum güncellemeye geri dön
akis((CX - 85, 1240), (100, 1240), (100, 676), (CX - 13, 676))
koruma(CX - 92, 1233, "[hayır]", hiza="end")

f5 = ref(CX, 1300, 460, "Teslim Et ve Servis Faturası\nDurumDegistirAsync(TeslimEdildi) · IsEmriRaporu → ExportToPdf", renk=YESIL,
         zemin=YESIL_ACIK)
akis((CX, 1272), (CX, 1300))
koruma(CX + 8, 1290, "[evet]")
s.daire(CX, 1404, 13, dolgu="white", kenar=CIZGI, kalinlik=1.6)
s.daire(CX, 1404, 8, dolgu=CIZGI, kenar=CIZGI)
akis((CX, f5[1] + f5[3]), (CX, 1391))

s.kaydet("uml_etkilesim.svg")
print("uml_etkilesim.svg")
