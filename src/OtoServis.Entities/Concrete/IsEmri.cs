using OtoServis.Entities.Abstract;
using OtoServis.Entities.Enums;
using OtoServis.Entities.Exceptions;
using OtoServis.Entities.Interfaces;

namespace OtoServis.Entities.Concrete;

/// <summary>
/// Sistemin merkezindeki sınıf: bir aracın servise girişinden teslimine kadarki tüm süreci temsil eder.
///
/// Kapsülleme burada en güçlü hâlinde:
///   - Durum dışarıdan doğrudan değiştirilemez, yalnızca DurumDegistir() ile ve izin verilen geçişlerle değişir.
///   - Kalem listesi dışarıya "salt okunur" açılır; ekleme/silme yalnızca KalemEkle()/KalemSil() ile yapılır.
/// </summary>
public class IsEmri : BaseEntity, ITutarHesaplanabilir
{
    /// <summary>
    /// Hangi durumdan hangi durumlara geçilebileceğini tanımlayan kural tablosu.
    /// Dictionary (sözlük) koleksiyonu: Anahtar = mevcut durum, Değer = gidilebilecek durumlar.
    /// "static readonly": tüm iş emirleri için tek bir kopya vardır ve değiştirilemez.
    /// </summary>
    private static readonly Dictionary<IsEmriDurumu, IsEmriDurumu[]> IzinliGecisler = new()
    {
        [IsEmriDurumu.Kabul] = [IsEmriDurumu.ArizaTespit, IsEmriDurumu.IptalEdildi],
        [IsEmriDurumu.ArizaTespit] = [IsEmriDurumu.ParcaBekleniyor, IsEmriDurumu.Onarimda, IsEmriDurumu.IptalEdildi],
        [IsEmriDurumu.ParcaBekleniyor] = [IsEmriDurumu.Onarimda, IsEmriDurumu.IptalEdildi],
        [IsEmriDurumu.Onarimda] = [IsEmriDurumu.ParcaBekleniyor, IsEmriDurumu.Hazir, IsEmriDurumu.IptalEdildi],
        [IsEmriDurumu.Hazir] = [IsEmriDurumu.Onarimda, IsEmriDurumu.TeslimEdildi],
        [IsEmriDurumu.TeslimEdildi] = [],
        [IsEmriDurumu.IptalEdildi] = []
    };

    public const decimal VarsayilanKdvOrani = 20m;

    // Koleksiyonların gerçek hâli özel (private) listelerde tutulur.
    private readonly List<IsKalemi> _kalemler = new();
    private readonly List<IsEmriDurumGecmisi> _durumGecmisi = new();

    private string _sikayet = string.Empty;
    private decimal _iskontoOrani;
    private decimal _kdvOrani = VarsayilanKdvOrani;

    /// <summary>Entity Framework'ün veritabanından nesne oluşturabilmesi için gerekli boş yapıcı.</summary>
    private IsEmri() { }

    /// <summary>
    /// Yeni iş emri oluşturmanın TEK yolu (Factory Method).
    /// Böylece her iş emri doğru başlangıç durumuyla ve ilk geçmiş kaydıyla doğar.
    /// acilisTarihi: Normalde boş bırakılır (şu an). Yalnızca geçmiş kayıtların sisteme
    /// aktarılması (örn. demo verisi) için geriye dönük tarih verilebilir.
    /// </summary>
    public static IsEmri Olustur(string isEmriNo, int aracId, int danismanId, string sikayet,
                                 int girisKilometresi, DateTime? acilisTarihi = null)
    {
        if (string.IsNullOrWhiteSpace(isEmriNo))
            throw new IsKuraliException("İş emri numarası boş olamaz.");
        if (girisKilometresi < 0)
            throw new IsKuraliException("Giriş kilometresi negatif olamaz.");
        if (acilisTarihi > DateTime.Now)
            throw new IsKuraliException("Açılış tarihi ileri bir tarih olamaz.");

        var tarih = acilisTarihi ?? DateTime.Now;

        var isEmri = new IsEmri
        {
            IsEmriNo = isEmriNo,
            AracId = aracId,
            DanismanId = danismanId,
            Sikayet = sikayet,
            GirisKilometresi = girisKilometresi,
            Durum = IsEmriDurumu.Kabul,
            AcilisTarihi = tarih
        };

        isEmri._durumGecmisi.Add(new IsEmriDurumGecmisi
        {
            EskiDurum = null,
            YeniDurum = IsEmriDurumu.Kabul,
            Tarih = tarih,
            PersonelId = danismanId,
            Not = "Araç servise kabul edildi."
        });

        return isEmri;
    }

    // ================= Temel bilgiler =================

    /// <summary>Örn: IE-2026-0001</summary>
    public string IsEmriNo { get; private set; } = string.Empty;

    public int AracId { get; set; }
    public Arac Arac { get; set; } = null!;

    /// <summary>Aracı kabul eden servis danışmanı.</summary>
    public int DanismanId { get; set; }
    public Personel Danisman { get; set; } = null!;

    /// <summary>İşten sorumlu usta (henüz atanmamış olabilir).</summary>
    public int? UstaId { get; set; }
    public Personel? Usta { get; set; }

    /// <summary>Müşterinin kendi ifadesiyle şikayeti. Yapay zeka bu metni analiz eder.</summary>
    public string Sikayet
    {
        get => _sikayet;
        set => _sikayet = string.IsNullOrWhiteSpace(value)
            ? throw new IsKuraliException("Müşteri şikayeti boş bırakılamaz.")
            : value.Trim();
    }

    /// <summary>Ustanın yaptığı teknik arıza tespiti.</summary>
    public string? ArizaTespiti { get; set; }

    /// <summary>Yapay zekanın ürettiği teşhis önerisi (kayıt altında tutulur).</summary>
    public string? YapayZekaOnerisi { get; set; }

    public int GirisKilometresi { get; private set; }

    public IsEmriDurumu Durum { get; private set; }

    public DateTime AcilisTarihi { get; private set; }

    public DateTime? TahminiTeslimTarihi { get; set; }

    public DateTime? TeslimTarihi { get; private set; }

    public decimal IskontoOrani
    {
        get => _iskontoOrani;
        set => _iskontoOrani = value is < 0 or > 100
            ? throw new IsKuraliException("İskonto oranı %0 ile %100 arasında olmalıdır.")
            : value;
    }

    public decimal KdvOrani
    {
        get => _kdvOrani;
        set => _kdvOrani = value is < 0 or > 100
            ? throw new IsKuraliException("KDV oranı %0 ile %100 arasında olmalıdır.")
            : value;
    }

    // ================= Koleksiyonlar (salt okunur) =================

    public IReadOnlyCollection<IsKalemi> Kalemler => _kalemler.AsReadOnly();

    public IReadOnlyCollection<IsEmriDurumGecmisi> DurumGecmisi => _durumGecmisi.AsReadOnly();

    // ================= Durum yönetimi =================

    /// <summary>Teslim edilmiş veya iptal edilmiş iş emri artık değiştirilemez.</summary>
    public bool DuzenlenebilirMi => Durum is not (IsEmriDurumu.TeslimEdildi or IsEmriDurumu.IptalEdildi);

    /// <summary>Mevcut durumdan gidilebilecek durumlar (arayüzdeki butonları/menüyü doldurmak için).</summary>
    public IReadOnlyList<IsEmriDurumu> GecilebilecekDurumlar() => IzinliGecisler[Durum];

    /// <summary>
    /// İş emrini yeni duruma taşır. Kural tablosunda olmayan geçişler reddedilir.
    /// islemTarihi: Normalde boş (şu an); geriye dönük kayıt aktarımı için verilebilir.
    /// </summary>
    public void DurumDegistir(IsEmriDurumu yeniDurum, int? personelId, string? not = null, DateTime? islemTarihi = null)
    {
        if (yeniDurum == Durum)
            throw new IsKuraliException("İş emri zaten bu durumda.");

        if (!IzinliGecisler[Durum].Contains(yeniDurum))
            throw new IsKuraliException($"'{Durum}' durumundan '{yeniDurum}' durumuna geçiş yapılamaz.");

        if (yeniDurum == IsEmriDurumu.TeslimEdildi && _kalemler.Count == 0)
            throw new IsKuraliException("Hiç kalem eklenmemiş bir iş emri teslim edilemez.");

        var tarih = islemTarihi ?? DateTime.Now;
        if (tarih < AcilisTarihi)
            throw new IsKuraliException("Durum değişikliği, iş emrinin açılış tarihinden önce olamaz.");

        _durumGecmisi.Add(new IsEmriDurumGecmisi
        {
            EskiDurum = Durum,
            YeniDurum = yeniDurum,
            Tarih = tarih,
            PersonelId = personelId,
            Not = string.IsNullOrWhiteSpace(not) ? null : not.Trim()
        });

        Durum = yeniDurum;
        GuncellemeTarihi = DateTime.Now;

        if (yeniDurum == IsEmriDurumu.TeslimEdildi)
            TeslimTarihi = tarih;
    }

    // ================= Kalem yönetimi =================

    /// <summary>
    /// Parametre tipi soyut IsKalemi'dir: hem ParcaKalemi hem IscilikKalemi gönderilebilir (çok biçimlilik).
    /// </summary>
    public void KalemEkle(IsKalemi kalem)
    {
        ArgumentNullException.ThrowIfNull(kalem);
        if (!DuzenlenebilirMi)
            throw new IsKuraliException("Teslim edilmiş veya iptal edilmiş iş emrine kalem eklenemez.");

        _kalemler.Add(kalem);
        GuncellemeTarihi = DateTime.Now;
    }

    public void KalemSil(IsKalemi kalem)
    {
        if (!DuzenlenebilirMi)
            throw new IsKuraliException("Teslim edilmiş veya iptal edilmiş iş emrinden kalem silinemez.");
        if (!_kalemler.Remove(kalem))
            throw new IsKuraliException("Silinmek istenen kalem bu iş emrine ait değil.");

        GuncellemeTarihi = DateTime.Now;
    }

    // ================= Tutar hesapları =================
    // Hepsi "hesaplanan" özelliklerdir; veritabanında saklanmaz, her seferinde kalemlerden üretilir.

    /// <summary>OfType&lt;T&gt;: generic metot ile listeden yalnızca belirli türdeki kalemler süzülür.</summary>
    public decimal ParcaToplami => _kalemler.OfType<ParcaKalemi>().Sum(k => k.ToplamTutar());

    public decimal IscilikToplami => _kalemler.OfType<IscilikKalemi>().Sum(k => k.ToplamTutar());

    /// <summary>Her kalem kendi ToplamTutar() hesabını yapar — hangi tür olduğunu bilmemize gerek yok.</summary>
    public decimal AraToplam => _kalemler.Sum(k => k.ToplamTutar());

    public decimal IskontoTutari => Math.Round(AraToplam * IskontoOrani / 100, 2);

    public decimal KdvMatrahi => AraToplam - IskontoTutari;

    public decimal KdvTutari => Math.Round(KdvMatrahi * KdvOrani / 100, 2);

    public decimal GenelToplam => KdvMatrahi + KdvTutari;

    public decimal ToplamTutar() => GenelToplam;

    public override string ToString() => $"{IsEmriNo} ({Durum})";
}
