"""
Diyagramları SVG olarak çizmek için küçük, bağımlılıksız yardımcı kütüphane.

Neden kendi kütüphanemiz? Rapor diyagramları (UML, ER, Gantt) için ek program kurmadan,
sürümü GitHub'da izlenebilen, metin tabanlı ve her an yeniden üretilebilir çizimler istiyoruz.
Her diyagram ayrı bir betikte (er.py, sinif.py ...) koordinatlarıyla tanımlanır.
"""
from __future__ import annotations

import math
from xml.sax.saxutils import escape

FONT = "Segoe UI, Helvetica Neue, Arial, sans-serif"
MONO = "Consolas, Menlo, monospace"

# Renkler (sade, baskıda da okunur)
MAVI = "#1F4E8C"
MAVI_ACIK = "#E8F0FB"
TURUNCU = "#D97706"
TURUNCU_ACIK = "#FEF3E2"
YESIL = "#2F7D4A"
YESIL_ACIK = "#E7F4EC"
GRI = "#5B6470"
GRI_ACIK = "#F4F5F7"
CIZGI = "#3A4150"
MOR = "#6B4FA0"
MOR_ACIK = "#F1ECFA"


def metin_genisligi(metin: str, boyut: float = 13, kalin: bool = False, mono: bool = False) -> float:
    """Yazının yaklaşık piksel genişliği (SVG tarayıcıda ölçülemediği için tahmin)."""
    if mono:
        return len(metin) * boyut * 0.6
    dar = sum(1 for c in metin if c in "iİıl.,:;'|!()[]{}1 ")
    genis = sum(1 for c in metin if c in "MWmwĞÖÜŞÇ%@")
    normal = len(metin) - dar - genis
    g = (normal * 0.56 + dar * 0.30 + genis * 0.82) * boyut
    return g * (1.07 if kalin else 1.0)


class Svg:
    def __init__(self, genislik: int, yukseklik: int, baslik: str | None = None, alt_baslik: str | None = None):
        self.g, self.y = genislik, yukseklik
        self.parcalar: list[str] = []
        self.ust: list[str] = []
        if baslik:
            self.yazi(24, 34, baslik, boyut=20, kalin=True, renk=MAVI)
        if alt_baslik:
            self.yazi(24, 56, alt_baslik, boyut=12.5, renk=GRI)

    # ---- temel şekiller -------------------------------------------------
    def ekle(self, s: str):
        self.parcalar.append(s)

    def ustte(self, s: str):
        """Her şeyin üstünde çizilecek öğe (etiketler, işaretler)."""
        self.ust.append(s)

    def dikdortgen(self, x, y, w, h, dolgu="white", kenar=CIZGI, kalinlik=1.2, r=0, kesik=False, ust=False):
        dash = ' stroke-dasharray="6 4"' if kesik else ""
        s = (f'<rect x="{x:.1f}" y="{y:.1f}" width="{w:.1f}" height="{h:.1f}" rx="{r}" ry="{r}" '
             f'fill="{dolgu}" stroke="{kenar}" stroke-width="{kalinlik}"{dash}/>')
        (self.ustte if ust else self.ekle)(s)

    def cizgi(self, x1, y1, x2, y2, renk=CIZGI, kalinlik=1.3, kesik=False, ust=False):
        dash = ' stroke-dasharray="6 4"' if kesik else ""
        s = f'<line x1="{x1:.1f}" y1="{y1:.1f}" x2="{x2:.1f}" y2="{y2:.1f}" stroke="{renk}" stroke-width="{kalinlik}"{dash}/>'
        (self.ustte if ust else self.ekle)(s)

    def yol(self, noktalar, renk=CIZGI, kalinlik=1.3, kesik=False, dolgu="none"):
        d = " ".join(f"{'M' if i == 0 else 'L'}{x:.1f},{y:.1f}" for i, (x, y) in enumerate(noktalar))
        dash = ' stroke-dasharray="6 4"' if kesik else ""
        self.ekle(f'<path d="{d}" fill="{dolgu}" stroke="{renk}" stroke-width="{kalinlik}" stroke-linejoin="round"{dash}/>')

    def cokgen(self, noktalar, dolgu="white", kenar=CIZGI, kalinlik=1.3, ust=True):
        p = " ".join(f"{x:.1f},{y:.1f}" for x, y in noktalar)
        s = f'<polygon points="{p}" fill="{dolgu}" stroke="{kenar}" stroke-width="{kalinlik}" stroke-linejoin="round"/>'
        (self.ustte if ust else self.ekle)(s)

    def daire(self, x, y, r, dolgu="white", kenar=CIZGI, kalinlik=1.3, ust=True):
        s = f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{r}" fill="{dolgu}" stroke="{kenar}" stroke-width="{kalinlik}"/>'
        (self.ustte if ust else self.ekle)(s)

    def elips(self, x, y, rx, ry, dolgu="white", kenar=CIZGI, kalinlik=1.3):
        self.ekle(f'<ellipse cx="{x:.1f}" cy="{y:.1f}" rx="{rx:.1f}" ry="{ry:.1f}" fill="{dolgu}" stroke="{kenar}" stroke-width="{kalinlik}"/>')

    def yazi(self, x, y, metin, boyut=13, kalin=False, renk="#1D232E", hiza="start", italik=False,
             mono=False, ust=False, arka_plan: str | None = None, alti_cizili=False):
        if arka_plan:
            w = metin_genisligi(metin, boyut, kalin, mono) + 6
            x0 = x - (w / 2 if hiza == "middle" else (w if hiza == "end" else 0)) - (0 if hiza != "start" else 3)
            self.ustte(f'<rect x="{x0:.1f}" y="{y - boyut:.1f}" width="{w:.1f}" height="{boyut + 5:.1f}" fill="{arka_plan}"/>')
            ust = True
        stil = []
        if kalin:
            stil.append('font-weight="700"')
        if italik:
            stil.append('font-style="italic"')
        if alti_cizili:
            stil.append('text-decoration="underline"')
        s = (f'<text x="{x:.1f}" y="{y:.1f}" font-family="{MONO if mono else FONT}" font-size="{boyut}" '
             f'fill="{renk}" text-anchor="{hiza}" {" ".join(stil)}>{escape(metin)}</text>')
        (self.ustte if ust else self.ekle)(s)

    def cok_satir(self, x, y, satirlar, boyut=13, aralik=None, **kw):
        aralik = aralik or boyut * 1.3
        for i, s in enumerate(satirlar):
            self.yazi(x, y + i * aralik, s, boyut=boyut, **kw)

    # ---- oklar -----------------------------------------------------------
    def ok_ucu(self, x, y, aci, tur="acik", boyut=11, renk=CIZGI):
        """(x,y) noktasında, 'aci' yönüne bakan ok ucu.
        tur: acik (>), dolu (dolu üçgen), kalitim (içi boş üçgen), elmas_dolu, elmas_bos"""
        ca, sa = math.cos(aci), math.sin(aci)

        def nokta(ileri, yan):
            return (x - ileri * ca - yan * sa, y - ileri * sa + yan * ca)

        if tur == "acik":
            a, b = nokta(boyut, boyut * 0.5), nokta(boyut, -boyut * 0.5)
            self.ustte(f'<path d="M{a[0]:.1f},{a[1]:.1f} L{x:.1f},{y:.1f} L{b[0]:.1f},{b[1]:.1f}" fill="none" '
                       f'stroke="{renk}" stroke-width="1.4" stroke-linejoin="round"/>')
        elif tur == "dolu":
            self.cokgen([(x, y), nokta(boyut, boyut * 0.45), nokta(boyut, -boyut * 0.45)], dolgu=renk, kenar=renk)
        elif tur == "kalitim":
            b = boyut * 1.35
            self.cokgen([(x, y), nokta(b, b * 0.55), nokta(b, -b * 0.55)], dolgu="white", kenar=renk)
        elif tur in ("elmas_dolu", "elmas_bos"):
            b = boyut * 1.2
            self.cokgen([(x, y), nokta(b, b * 0.42), nokta(2 * b, 0), nokta(b, -b * 0.42)],
                        dolgu=renk if tur == "elmas_dolu" else "white", kenar=renk)

    def ok(self, noktalar, bas=None, son="acik", kesik=False, renk=CIZGI, kalinlik=1.3, etiket=None,
           etiket_konum=0.5, etiket_kayma=(0, -6), etiket_boyut=11.5):
        """Kırık çizgili ok. bas/son: uçlardaki işaret türü (None = yok)."""
        self.yol(noktalar, renk=renk, kalinlik=kalinlik, kesik=kesik)
        if son:
            (x1, y1), (x2, y2) = noktalar[-2], noktalar[-1]
            self.ok_ucu(x2, y2, math.atan2(y2 - y1, x2 - x1), son, renk=renk)
        if bas:
            (x1, y1), (x2, y2) = noktalar[1], noktalar[0]
            self.ok_ucu(x2, y2, math.atan2(y2 - y1, x2 - x1), bas, renk=renk)
        if etiket:
            x, y = yol_uzerinde(noktalar, etiket_konum)
            self.yazi(x + etiket_kayma[0], y + etiket_kayma[1], etiket, boyut=etiket_boyut, hiza="middle",
                      renk=renk if renk != CIZGI else "#1D232E", arka_plan="white")

    # ---- çıktı -----------------------------------------------------------
    def kaydet(self, yol: str):
        icerik = "\n".join(self.parcalar + self.ust)
        with open(yol, "w", encoding="utf-8") as f:
            f.write(f'<svg xmlns="http://www.w3.org/2000/svg" width="{self.g}" height="{self.y}" '
                    f'viewBox="0 0 {self.g} {self.y}">\n'
                    f'<rect width="100%" height="100%" fill="white"/>\n{icerik}\n</svg>\n')


def yol_uzerinde(noktalar, oran):
    """Kırık çizginin toplam uzunluğunun 'oran' kadarındaki nokta."""
    parcalar = [math.dist(a, b) for a, b in zip(noktalar, noktalar[1:])]
    hedef = sum(parcalar) * oran
    for (a, b), u in zip(zip(noktalar, noktalar[1:]), parcalar):
        if hedef <= u and u > 0:
            t = hedef / u
            return a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t
        hedef -= u
    return noktalar[-1]
