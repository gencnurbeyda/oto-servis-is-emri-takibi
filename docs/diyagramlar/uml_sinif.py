"""UML Sınıf Diyagramı — Entities katmanı (alan modeli)."""
from uml_ortak import *

s = Svg(2080, 1290, "UML Sınıf Diyagramı — Varlık (Entities) Katmanı",
        "Soyut sınıflar italik. + public, − private, # protected. Altı çizili = static. Tüm sınıflar BaseEntity'den türer.")

base = Sinif(s, 760, 80, "BaseEntity", ["+ Id : int", "+ OlusturmaTarihi : DateTime", "+ GuncellemeTarihi : DateTime?"],
             [], stereotip="abstract", soyut=True)
arayuz = Sinif(s, 1420, 80, "ITutarHesaplanabilir", [], ["+ ToplamTutar() : decimal"], stereotip="interface",
               renk=MOR, zemin=MOR_ACIK)

R1 = 300
kisi = Sinif(s, 150, R1, "Kisi", ["+ Ad : string", "+ Soyad : string", "+ Telefon : string", "+ Eposta : string?",
                                  "+ AdSoyad : string  {get}"],
             ["+ KisiTuru : string  {abstract}", "# MetinDogrula(deger, alan, max) : string  {static}",
              "+ ToString() : string  {override}"], stereotip="abstract", soyut=True)
arac = Sinif(s, kisi.x + kisi.w + 50, R1, "Arac", [
    "+ Plaka : string", "+ SasiNo : string?", "+ Marka : string", "+ Model : string", "+ ModelYili : int",
    "+ YakitTipi : YakitTipi", "+ Renk : string?", "+ Kilometre : int"],
             ["+ KilometreGuncelle(yeniKm : int)", "+ Tanim : string  {get}"])
isemri = Sinif(s, arac.x + arac.w + 90, R1, "IsEmri", [
    "+ IsEmriNo : string  {readOnly}", "+ Durum : IsEmriDurumu  {readOnly}", "+ Sikayet : string",
    "+ ArizaTespiti : string?", "+ YapayZekaOnerisi : string?", "+ GirisKilometresi : int",
    "+ AcilisTarihi : DateTime", "+ TahminiTeslimTarihi : DateTime?", "+ TeslimTarihi : DateTime?",
    "+ IskontoOrani : decimal", "+ KdvOrani : decimal", "− _kalemler : List<IsKalemi>",
    "− IzinliGecisler : Dictionary<Durum, Durum[]>"],
               ["+ Olustur(no, aracId, danismanId, sikayet, km) : IsEmri  {static}",
                "+ DurumDegistir(yeni, personelId, not)", "+ GecilebilecekDurumlar() : IReadOnlyList",
                "+ KalemEkle(kalem : IsKalemi)", "+ KalemSil(kalem : IsKalemi)",
                "+ AraToplam / KdvTutari / GenelToplam : decimal", "+ ToplamTutar() : decimal"],
               renk=TURUNCU, zemin=TURUNCU_ACIK)
kalem = Sinif(s, isemri.x + isemri.w + 90, R1, "IsKalemi", ["+ Aciklama : string"],
              ["+ KalemTuru : string  {abstract}", "+ ToplamTutar() : decimal  {abstract}"],
              stereotip="abstract", soyut=True, renk=TURUNCU, zemin=TURUNCU_ACIK)
parca = Sinif(s, kalem.x + kalem.w + 60, R1, "Parca", [
    "+ StokKodu : string", "+ Ad : string", "+ Marka : string?", "+ AlisFiyati : decimal", "+ SatisFiyati : decimal",
    "+ StokMiktari : int", "+ KritikStokSeviyesi : int", "+ KritikStoktaMi : bool  {get}"],
              ["+ StokEkle(miktar : int)", "+ StokDus(miktar : int)"])
kategori = Sinif(s, parca.x + parca.w + 50, R1, "ParcaKategori", ["+ Ad : string", "+ Aciklama : string?"], [])

R2 = 690
personel = Sinif(s, 30, R2, "Personel", [
    "+ KullaniciAdi : string", "+ SifreHash : string", "+ Rol : PersonelRolu", "+ UzmanlikAlani : string?",
    "+ SaatlikUcret : decimal", "+ AktifMi : bool"], ["+ KisiTuru : string  {override}"])
musteri = Sinif(s, personel.x + personel.w + 40, R2, "Musteri", [
    "+ Tip : MusteriTipi", "+ FirmaAdi : string?", "+ VergiNo : string?", "+ Adres : string?",
    "+ GorunenAd : string  {get}"], ["+ KisiTuru : string  {override}"])
gecmis = Sinif(s, isemri.x + 130, R2 + 140, "IsEmriDurumGecmisi", [
    "+ EskiDurum : IsEmriDurumu?", "+ YeniDurum : IsEmriDurumu", "+ Tarih : DateTime", "+ Not : string?"], [])
iscilik = Sinif(s, kalem.x - 30, R2, "IscilikKalemi", ["+ Saat : decimal", "+ SaatlikUcret : decimal"],
                ["+ KalemTuru = \"İşçilik\"  {override}", "+ ToplamTutar() = Saat × SaatlikUcret"],
                renk=TURUNCU, zemin=TURUNCU_ACIK)
parcakalemi = Sinif(s, iscilik.x + iscilik.w + 40, R2, "ParcaKalemi", ["+ Miktar : int", "+ BirimFiyat : decimal"],
                    ["+ KalemTuru = \"Parça\"  {override}", "+ ToplamTutar() = Miktar × BirimFiyat"],
                    renk=TURUNCU, zemin=TURUNCU_ACIK)

# ---- Kalıtım: BaseEntity ağacı (tek üçgen + ortak hat) -------------------
BUS = 250
bx, by = base.alt()
s.ok([(bx, BUS), (bx, by)], son="kalitim")
cocuklar = [kisi, arac, isemri, kalem, parca, kategori]
s.cizgi(kisi.ox, BUS, kategori.ox, BUS)
for c in cocuklar:
    s.cizgi(c.ox, BUS, c.ox, c.y)
# IsEmriDurumGecmisi de BaseEntity'den türer: hat iş emrinin sağından iner
kx = isemri.x + isemri.w + 28
s.yol([(kx, BUS), (kx, gecmis.y + 30), (gecmis.x + gecmis.w, gecmis.y + 30)])

# Kisi → Personel, Musteri
KB = R2 - 40
s.ok([(kisi.ox, KB), kisi.alt()], son="kalitim")
s.cizgi(personel.ox, KB, musteri.ox, KB)
s.cizgi(personel.ox, KB, personel.ox, personel.y)
s.cizgi(musteri.ox, KB, musteri.ox, musteri.y)

# IsKalemi → IscilikKalemi, ParcaKalemi
s.ok([(kalem.ox, KB), kalem.alt()], son="kalitim")
s.cizgi(iscilik.ox, KB, parcakalemi.ox, KB)
s.cizgi(iscilik.ox, KB, iscilik.ox, iscilik.y)
s.cizgi(parcakalemi.ox, KB, parcakalemi.ox, parcakalemi.y)

# Arayüz gerçekleştirme (kesikli çizgi + boş üçgen)
ay = arayuz.y + arayuz.h
s.ok([(isemri.x + isemri.w - 40, isemri.y), (isemri.x + isemri.w - 40, 200), (arayuz.x + 40, 200), (arayuz.x + 40, ay)],
     son="kalitim", kesik=True)
s.ok([(kalem.x + kalem.w - 30, kalem.y), (kalem.x + kalem.w - 30, 220), (arayuz.x + 90, 220), (arayuz.x + 90, ay)],
     son="kalitim", kesik=True)
s.yazi(arayuz.x + arayuz.w + 8, ay + 18, "IsEmri ve IsKalemi uygular", boyut=11, renk=MOR, italik=True)

# ---- İlişkiler -------------------------------------------------------------
# Musteri 1 — 0..* Arac
my = musteri.y + 40
s.yol([musteri.sag(0.12), (arac.ox, musteri.y + musteri.h * 0.12), (arac.ox, arac.y + arac.h)])
iliski_etiketi(s, musteri.x + musteri.w + 6, musteri.y + musteri.h * 0.12 - 6, "1")
iliski_etiketi(s, arac.ox + 6, arac.y + arac.h + 16, "0..*")
iliski_etiketi(s, arac.ox + 6, musteri.y + musteri.h * 0.12 - 6, "Araclar")

# Arac 1 — 0..* IsEmri
ay2 = arac.y + 60
s.yol([(arac.x + arac.w, ay2), (isemri.x, ay2)])
iliski_etiketi(s, arac.x + arac.w + 5, ay2 - 6, "1")
iliski_etiketi(s, isemri.x - 6, ay2 - 6, "0..*", hiza="end")
iliski_etiketi(s, (arac.x + arac.w + isemri.x) / 2, ay2 + 16, "IsEmirleri", hiza="middle")

# IsEmri ◆ 1 — 0..* IsKalemi (bileşim)
ky = kalem.y + 40
s.ok([(kalem.x, ky), (isemri.x + isemri.w, ky)], son="elmas_dolu")
iliski_etiketi(s, kalem.x - 6, ky - 6, "0..*", hiza="end")
iliski_etiketi(s, kalem.x - 6, ky + 17, "Kalemler", hiza="end")

# IsEmri ◆ — 1..* IsEmriDurumGecmisi (bileşim)
s.ok([gecmis.ust(0.5), (gecmis.ox, isemri.y + isemri.h)], son="elmas_dolu")
iliski_etiketi(s, gecmis.ox + 8, gecmis.y - 8, "1..*")
iliski_etiketi(s, gecmis.ox + 8, isemri.y + isemri.h + 44, "DurumGecmisi")

# ParcaKalemi 0..* — 1 Parca
px = max(parca.x + parca.w, parcakalemi.x + parcakalemi.w) + 28
py = parca.y + parca.h * 0.85
s.yol([parcakalemi.sag(0.3), (px, parcakalemi.y + parcakalemi.h * 0.3), (px, py), (parca.x + parca.w, py)])
iliski_etiketi(s, parcakalemi.x + parcakalemi.w + 6, parcakalemi.y + parcakalemi.h * 0.3 - 6, "0..*")
iliski_etiketi(s, parca.x + parca.w + 6, py - 6, "1  Parca")

# Parca 0..* — 1 ParcaKategori
pky = parca.y + 40
s.yol([(parca.x + parca.w, pky), (kategori.x, pky)])
iliski_etiketi(s, parca.x + parca.w + 5, pky - 6, "0..*")
iliski_etiketi(s, kategori.x - 5, pky - 6, "1", hiza="end")
iliski_etiketi(s, (parca.x + parca.w + kategori.x) / 2, pky + 16, "Kategori", hiza="middle")

# Personel ilişkileri (alttaki ortak kanal üzerinden)
AY = 1110
pxs = [personel.x + 40, personel.x + 80, personel.x + 120, personel.x + 160]
hedefler = [
    (isemri.x + 30, isemri.y + isemri.h, "Danisman  1", "0..*"),
    (isemri.x + 75, isemri.y + isemri.h, "Usta  0..1", "0..*"),
    (gecmis.x + 40, gecmis.y + gecmis.h, "Personel  0..1", "0..*"),
    (iscilik.x + 50, iscilik.y + iscilik.h, "Usta  0..1", "0..*"),
]
for i, ((tx, ty, et1, et2), sx) in enumerate(zip(hedefler, pxs)):
    yk = AY + i * 14 - 40
    s.yol([(sx, personel.y + personel.h), (sx, yk), (tx, yk), (tx, ty)])
    iliski_etiketi(s, tx + 6, ty + 16, et2)
    iliski_etiketi(s, tx + 6, yk - 4, et1)

# ---- Enum'lar ve not --------------------------------------------------------
def enum(x, y, ad, degerler, w=165):
    return Sinif(s, x, y, ad, degerler, [], stereotip="enumeration", renk=YESIL, zemin=YESIL_ACIK, min_w=w)

e1 = enum(1520, 890, "IsEmriDurumu", ["Kabul = 1", "ArizaTespit = 2", "ParcaBekleniyor = 3", "Onarimda = 4",
                                       "Hazir = 5", "TeslimEdildi = 6", "IptalEdildi = 7"], 175)
e2 = enum(1715, 890, "PersonelRolu", ["Yonetici = 1", "ServisDanismani = 2", "Usta = 3"], 165)
enum(1715, 890 + e2.h + 14, "MusteriTipi", ["Bireysel = 1", "Kurumsal = 2"], 165)
enum(1900, 890, "YakitTipi", ["Benzin = 1", "Dizel = 2", "Lpg = 3", "Hibrit = 4", "Elektrik = 5"], 150)

not_kutusu(s, 30, 1150, 620, [
    "Kapsülleme: Durum, IsEmriNo, AcilisTarihi dışarıdan değiştirilemez (private set).",
    "Durum yalnızca DurumDegistir() ile, IzinliGecisler tablosuna uygun değişir; her",
    "değişiklik DurumGecmisi'ne yazılır. Kalemler dışarıya IReadOnlyCollection olarak açılır.",
    "Çok biçimlilik: AraToplam = Σ kalem.ToplamTutar() — parça mı işçilik mi bilmeden."])

s.kaydet("uml_sinif.svg")
print("uml_sinif.svg")
