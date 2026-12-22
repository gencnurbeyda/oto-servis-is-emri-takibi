"""UML diyagramları için ortak çizim parçaları (sınıf kutusu, aktör, not)."""
from svgcizim import *

SATIR_Y = 17


class Sinif:
    """UML sınıf kutusu: ad bölmesi + öznitelikler + işlemler."""

    def __init__(self, svg: Svg, x, y, ad, oznitelikler=(), islemler=(), stereotip=None, soyut=False,
                 renk=MAVI, zemin=MAVI_ACIK, min_w=0):
        self.x, self.y = x, y
        bas_h = 26 + (15 if stereotip else 0)
        g = [metin_genisligi(ad, 14, True) + 24, min_w]
        g += [metin_genisligi(t, 12) + 20 for t in list(oznitelikler) + list(islemler)]
        self.w = max(g)
        oh = len(oznitelikler) * SATIR_Y + 10 if oznitelikler else 8
        ih = len(islemler) * SATIR_Y + 10 if islemler else 8
        self.h = bas_h + oh + ih
        s = svg
        s.dikdortgen(x + 3, y + 3, self.w, self.h, dolgu="#00000012", kenar="none")
        s.dikdortgen(x, y, self.w, self.h, dolgu="white", kenar=renk, kalinlik=1.5)
        s.dikdortgen(x, y, self.w, bas_h, dolgu=zemin, kenar=renk, kalinlik=1.5)
        if stereotip:
            s.yazi(x + self.w / 2, y + 15, f"«{stereotip}»", boyut=11, hiza="middle", renk=GRI)
        s.yazi(x + self.w / 2, y + bas_h - 9, ad, boyut=14, kalin=True, hiza="middle", italik=soyut, renk=renk)
        yy = y + bas_h
        for i, t in enumerate(oznitelikler):
            s.yazi(x + 9, yy + 16 + i * SATIR_Y, t, boyut=12, italik="{abstract}" in t)
        yy += oh
        s.cizgi(x, yy, x + self.w, yy, renk=renk, kalinlik=1.2)
        for i, t in enumerate(islemler):
            s.yazi(x + 9, yy + 16 + i * SATIR_Y, t, boyut=12, italik="{abstract}" in t,
                   alti_cizili="{static}" in t)

    # Kenar noktaları
    def ust(self, oran=0.5):
        return (self.x + self.w * oran, self.y)

    def alt(self, oran=0.5):
        return (self.x + self.w * oran, self.y + self.h)

    def sol(self, oran=0.5):
        return (self.x, self.y + self.h * oran)

    def sag(self, oran=0.5):
        return (self.x + self.w, self.y + self.h * oran)

    @property
    def ox(self):
        return self.x + self.w / 2


def aktor(svg: Svg, x, y, ad, renk=CIZGI, boyut=1.0):
    """Çöp adam (UML aktör). (x,y) = başın üstü ortası."""
    k = boyut
    svg.daire(x, y + 10 * k, 10 * k, dolgu="white", kenar=renk, kalinlik=1.6, ust=False)
    svg.cizgi(x, y + 20 * k, x, y + 48 * k, renk=renk, kalinlik=1.6)
    svg.cizgi(x - 18 * k, y + 30 * k, x + 18 * k, y + 30 * k, renk=renk, kalinlik=1.6)
    svg.cizgi(x, y + 48 * k, x - 14 * k, y + 70 * k, renk=renk, kalinlik=1.6)
    svg.cizgi(x, y + 48 * k, x + 14 * k, y + 70 * k, renk=renk, kalinlik=1.6)
    for i, satir in enumerate(ad.split("\n")):
        svg.yazi(x, y + 90 * k + i * 16, satir, boyut=13, kalin=True, hiza="middle")


def not_kutusu(svg: Svg, x, y, w, satirlar, boyut=11.5):
    """Köşesi kıvrık UML notu."""
    h = len(satirlar) * boyut * 1.35 + 14
    k = 10
    svg.cokgen([(x, y), (x + w - k, y), (x + w, y + k), (x + w, y + h), (x, y + h)], dolgu="#FFFBEA",
               kenar="#B59B3B", kalinlik=1.1, ust=False)
    svg.yol([(x + w - k, y), (x + w - k, y + k), (x + w, y + k)], renk="#B59B3B", kalinlik=1.1)
    svg.cok_satir(x + 8, y + 6 + boyut, satirlar, boyut=boyut, renk="#5A4A12")
    return h


def iliski_etiketi(svg: Svg, x, y, metin, hiza="start", renk="#1D232E"):
    svg.yazi(x, y, metin, boyut=11.5, hiza=hiza, renk=renk, ust=True)
