"""ER (Varlık-İlişki) diyagramı — PostgreSQL'deki gerçek tablolar (EF Core migration'dan alındı).
Gösterim: Karga ayağı (Crow's Foot)."""
from svgcizim import *

SATIR = 21
BASLIK = 30


class Tablo:
    def __init__(self, svg: Svg, x, y, ad, kolonlar, renk=MAVI, aciklama=None):
        # kolonlar: (anahtar, ad, tip)  anahtar: "PK", "FK", "UQ", "FK?", ""
        self.x, self.y, self.ad, self.kolonlar = x, y, ad, kolonlar
        ad_g = max(metin_genisligi(a, 12.5, k.startswith("PK")) for k, a, t in kolonlar)
        tip_g = max(metin_genisligi(t, 11.5, mono=True) for k, a, t in kolonlar)
        self.w = max(46 + ad_g + 18 + tip_g + 12, metin_genisligi(ad, 14, True) + 30)
        self.h = BASLIK + SATIR * len(kolonlar) + 6
        s = svg
        s.dikdortgen(x + 3, y + 3, self.w, self.h, dolgu="#00000014", kenar="none", r=6)
        s.dikdortgen(x, y, self.w, self.h, dolgu="white", kenar=renk, kalinlik=1.5, r=6)
        s.ekle(f'<path d="M{x},{y + BASLIK} V{y + 6} Q{x},{y} {x + 6},{y} H{x + self.w - 6} '
               f'Q{x + self.w},{y} {x + self.w},{y + 6} V{y + BASLIK} Z" fill="{renk}"/>')
        s.yazi(x + self.w / 2, y + 20, ad, boyut=14, kalin=True, renk="white", hiza="middle")
        for i, (k, a, t) in enumerate(kolonlar):
            yy = y + BASLIK + i * SATIR
            if i % 2 == 1:
                s.dikdortgen(x + 1, yy, self.w - 2, SATIR, dolgu=GRI_ACIK, kenar="none")
            if k:
                renk_k = {"PK": TURUNCU, "UQ": MOR}.get(k[:2], YESIL)
                s.dikdortgen(x + 6, yy + 4, 32, 14, dolgu=renk_k, kenar="none", r=3)
                s.yazi(x + 22, yy + 15, k, boyut=9.5, kalin=True, renk="white", hiza="middle")
            s.yazi(x + 46, yy + 15, a, boyut=12.5, kalin=k == "PK")
            s.yazi(x + self.w - 10, yy + 15, t, boyut=11.5, renk=GRI, hiza="end", mono=True)
        if aciklama:
            s.yazi(x, y + self.h + 16, aciklama, boyut=11, renk=GRI, italik=True)

    def satir(self, ad):
        for i, (k, a, t) in enumerate(self.kolonlar):
            if a == ad:
                return self.y + BASLIK + i * SATIR + SATIR / 2
        raise KeyError(ad)

    @property
    def sag(self):
        return self.x + self.w


def karga(svg: Svg, x, y, dx, dy, tur):
    """(x,y): tablo kenarı. (dx,dy): çizgiden tabloya doğru birim yön."""
    px, py = -dy, dx  # dik yön

    def p(geri, yan=0):
        return x - dx * geri + px * yan, y - dy * geri + py * yan

    def cubuk(geri):
        a, b = p(geri, 7), p(geri, -7)
        svg.cizgi(a[0], a[1], b[0], b[1], kalinlik=1.5, ust=True)

    if tur in ("cok", "sifir_cok"):
        for yan in (7, 0, -7):
            a, b = p(14), p(0, yan)
            svg.cizgi(a[0], a[1], b[0], b[1], kalinlik=1.4, ust=True)
        if tur == "cok":
            cubuk(19)
        else:
            c = p(23)
            svg.daire(c[0], c[1], 4.5)
    else:
        cubuk(7)
        if tur == "bir":
            cubuk(12)
        else:
            c = p(17)
            svg.daire(c[0], c[1], 4.5)


def iliski(svg, noktalar, bas_tur, son_tur, etiket=None, etiket_konum=0.5, kesik=False):
    svg.yol(noktalar, kalinlik=1.4, kesik=kesik)
    (x0, y0), (x1, y1) = noktalar[0], noktalar[1]
    d = math.dist((x0, y0), (x1, y1))
    karga(svg, x0, y0, (x0 - x1) / d, (y0 - y1) / d, bas_tur)
    (x0, y0), (x1, y1) = noktalar[-1], noktalar[-2]
    d = math.dist((x0, y0), (x1, y1))
    karga(svg, x0, y0, (x0 - x1) / d, (y0 - y1) / d, son_tur)
    if etiket:
        x, y = yol_uzerinde(noktalar, etiket_konum)
        svg.yazi(x, y - 5, etiket, boyut=11, hiza="middle", renk=GRI, italik=True, arka_plan="white")


s = Svg(1530, 1010, "ER Diyagramı — Oto Servis İş Emri Takibi (PostgreSQL)",
        "Kaynak: EF Core migration (IlkOlusturma). Her tabloda ayrıca OlusturmaTarihi ve GuncellemeTarihi sütunları vardır.")

Y1, Y2 = 90, 520
musteri = Tablo(s, 30, Y1, "Musteriler", [
    ("PK", "Id", "int"), ("", "Tip", "int (enum)"), ("", "Ad", "varchar(50)"), ("", "Soyad", "varchar(50)"),
    ("", "FirmaAdi", "varchar(150)?"), ("", "VergiNo", "varchar(11)?"), ("IX", "Telefon", "varchar(11)"),
    ("", "Eposta", "varchar(100)?"), ("", "Adres", "varchar(500)?")])
arac = Tablo(s, 390, Y1, "Araclar", [
    ("PK", "Id", "int"), ("FK", "MusteriId", "int"), ("UQ", "Plaka", "varchar(10)"), ("UQ", "SasiNo", "varchar(17)?"),
    ("", "Marka", "varchar(50)"), ("", "Model", "varchar(50)"), ("", "ModelYili", "int"),
    ("", "YakitTipi", "int (enum)"), ("", "Renk", "varchar(30)?"), ("", "Kilometre", "int")])
isemri = Tablo(s, 760, Y1, "IsEmirleri", [
    ("PK", "Id", "int"), ("UQ", "IsEmriNo", "varchar(20)"), ("FK", "AracId", "int"), ("FK", "DanismanId", "int"),
    ("FK?", "UstaId", "int?"), ("", "Sikayet", "varchar(1000)"), ("", "ArizaTespiti", "varchar(2000)?"),
    ("", "YapayZekaOnerisi", "text?"), ("", "GirisKilometresi", "int"), ("IX", "Durum", "int (enum)"),
    ("IX", "AcilisTarihi", "timestamp"), ("", "TahminiTeslimTarihi", "timestamp?"), ("", "TeslimTarihi", "timestamp?"),
    ("", "IskontoOrani", "numeric(5,2)"), ("", "KdvOrani", "numeric(5,2)")], renk=TURUNCU)
personel = Tablo(s, 1170, Y1, "Personeller", [
    ("PK", "Id", "int"), ("", "Ad", "varchar(50)"), ("", "Soyad", "varchar(50)"), ("", "Telefon", "varchar(11)"),
    ("", "Eposta", "varchar(100)?"), ("UQ", "KullaniciAdi", "varchar(30)"), ("", "SifreHash", "varchar(200)"),
    ("", "Rol", "int (enum)"), ("", "UzmanlikAlani", "varchar(100)?"), ("", "SaatlikUcret", "numeric(10,2)"),
    ("", "AktifMi", "boolean")])

kategori = Tablo(s, 30, Y2 + 40, "ParcaKategorileri", [
    ("PK", "Id", "int"), ("UQ", "Ad", "varchar(50)"), ("", "Aciklama", "varchar(250)?")])
parca = Tablo(s, 390, Y2, "Parcalar", [
    ("PK", "Id", "int"), ("FK", "KategoriId", "int"), ("UQ", "StokKodu", "varchar(30)"), ("", "Ad", "varchar(100)"),
    ("", "Marka", "varchar(50)?"), ("", "AlisFiyati", "numeric(18,2)"), ("", "SatisFiyati", "numeric(18,2)"),
    ("", "StokMiktari", "int"), ("", "KritikStokSeviyesi", "int")])
kalem = Tablo(s, 760, Y2 + 40, "IsKalemleri", [
    ("PK", "Id", "int"), ("FK", "IsEmriId", "int"), ("", "KalemTipi", "varchar(10)"), ("", "Aciklama", "varchar(250)"),
    ("FK?", "ParcaId", "int?"), ("", "Miktar", "int?"), ("", "BirimFiyat", "numeric(18,2)?"),
    ("FK?", "UstaId", "int?"), ("", "Saat", "numeric(6,2)?"), ("", "SaatlikUcret", "numeric(10,2)?")], renk=TURUNCU,
    aciklama="KalemTipi = 'Parca' | 'Iscilik' (TPH kalıtımı: iki alt sınıf tek tabloda)")
gecmis = Tablo(s, 1170, Y2 + 120, "IsEmriDurumGecmisleri", [
    ("PK", "Id", "int"), ("FK", "IsEmriId", "int"), ("", "EskiDurum", "int?"), ("", "YeniDurum", "int"),
    ("", "Tarih", "timestamp"), ("FK?", "PersonelId", "int?"), ("", "Not", "varchar(500)?")])

# --- İlişkiler -----------------------------------------------------------
iliski(s, [(musteri.sag, musteri.satir("Id")), (arac.x, arac.satir("MusteriId"))], "bir", "sifir_cok", "sahibidir")
iliski(s, [(arac.sag, arac.satir("Id")), (isemri.x, isemri.satir("AracId"))], "bir", "sifir_cok", "için açılır")
iliski(s, [(kategori.sag, kategori.satir("Id")), (360, kategori.satir("Id")), (360, parca.satir("KategoriId")),
           (parca.x, parca.satir("KategoriId"))], "bir", "sifir_cok")
iliski(s, [(parca.sag, parca.satir("Id")), (720, parca.satir("Id")), (720, kalem.satir("ParcaId")),
           (kalem.x, kalem.satir("ParcaId"))], "sifir_bir", "sifir_cok", "kullanılır", 0.2)

# İş emri → kalemler / geçmiş (Cascade)
ix = isemri.x + 60
iliski(s, [(ix, isemri.y + isemri.h), (ix, kalem.y)], "bir", "sifir_cok", "içerir (cascade)", 0.45)
gx = isemri.sag - 18
iliski(s, [(gx, isemri.y + isemri.h), (gx, 600), (gecmis.x + 60, 600), (gecmis.x + 60, gecmis.y)],
       "bir", "cok", "durum geçmişi (cascade)", 0.78)

# Personel ilişkileri
pid = personel.satir("Id")
iliski(s, [(personel.x, pid), (1140, pid), (1140, isemri.satir("DanismanId")), (isemri.sag, isemri.satir("DanismanId"))],
       "bir", "sifir_cok")
s.yazi(isemri.sag + 36, isemri.satir("DanismanId") - 7, "danışman", boyut=11, renk=GRI, italik=True)
iliski(s, [(personel.x, pid), (1140, pid), (1140, isemri.satir("UstaId")), (isemri.sag, isemri.satir("UstaId"))],
       "sifir_bir", "sifir_cok")
s.yazi(isemri.sag + 36, isemri.satir("UstaId") + 17, "usta", boyut=11, renk=GRI, italik=True)
iliski(s, [(personel.x + 40, personel.y + personel.h), (personel.x + 40, 470), (1100, 470), (1100, kalem.satir("UstaId")),
           (kalem.sag, kalem.satir("UstaId"))], "sifir_bir", "sifir_cok")
s.yazi(kalem.sag + 4, kalem.satir("UstaId") + 19, "işçiliği yapan usta", boyut=11, renk=GRI, italik=True)
iliski(s, [(personel.x + 200, personel.y + personel.h), (personel.x + 200, gecmis.y)], "sifir_bir", "sifir_cok",
       "değiştiren", 0.6)

# --- Lejant --------------------------------------------------------------
lx, ly = 30, 880
s.dikdortgen(lx, ly, 690, 112, dolgu=GRI_ACIK, kenar="#D5D9E0", r=6)
s.yazi(lx + 14, ly + 22, "Gösterim", boyut=13, kalin=True)
ornekler = [("bir", "sifir_cok", "1  —  0..*  (bir-çok, isteğe bağlı)"), ("sifir_bir", "sifir_cok", "0..1  —  0..*  (FK boş olabilir)"),
            ("bir", "cok", "1  —  1..*  (en az bir kayıt)")]
for i, (a, b, m) in enumerate(ornekler):
    yy = ly + 46 + i * 24
    s.yol([(lx + 20, yy), (lx + 120, yy)], kalinlik=1.4)
    karga(s, lx + 20, yy, -1, 0, a)
    karga(s, lx + 120, yy, 1, 0, b)
    s.yazi(lx + 134, yy + 4, m, boyut=12)
rozetler = [("PK", TURUNCU, "Birincil anahtar"), ("FK", YESIL, "Yabancı anahtar (FK? = boş olabilir)"),
            ("UQ", MOR, "Benzersiz indeks"), ("IX", YESIL, "Arama hızı için indeks")]
for i, (k, r, m) in enumerate(rozetler):
    yy = ly + 34 + i * 19
    s.dikdortgen(lx + 400, yy, 32, 14, dolgu=r, kenar="none", r=3)
    s.yazi(lx + 416, yy + 11, k, boyut=9.5, kalin=True, renk="white", hiza="middle")
    s.yazi(lx + 442, yy + 11.5, m, boyut=12)

s.yazi(760, 905, "Silme kuralları: Müşteri→Araç, Araç→İş emri, Kategori→Parça, Parça→Kalem: RESTRICT (kullanılan kayıt silinemez).",
       boyut=11.5, renk=GRI)
s.yazi(760, 925, "İş emri→Kalemler ve Durum geçmişi: CASCADE.  Usta / işlemi yapan personel: SET NULL.", boyut=11.5, renk=GRI)
s.yazi(760, 945, "Enum'lar int olarak saklanır: Durum 1-7, Rol 1-3, Tip 1-2, YakitTipi 1-5.", boyut=11.5, renk=GRI)

s.kaydet("er_diyagrami.svg")
print("er_diyagrami.svg")
