using OtoServis.Business.Servisler.Abstract;
using OtoServis.Business.Servisler.Concrete;

namespace OtoServis.UI.Altyapi;

/// <summary>
/// Arayüzün kullandığı tüm servislerin TEK bir yerde oluşturulduğu sınıf ("composition root").
///
/// Formlar somut sınıfları (MusteriServisi...) değil, arayüzleri (IMusteriServisi...) görür.
/// Yarın servisin başka bir uygulaması yazılırsa yalnızca bu dosya değişir, formlar değişmez.
///
/// Servisler durum (state) tutmaz: Her metot kendi kısa ömürlü Unit of Work'ünü açıp kapatır.
/// Bu yüzden uygulama boyunca her servisten tek bir nesne kullanmak güvenlidir.
/// </summary>
public static class Servisler
{
    public static IKimlikServisi Kimlik { get; } = new KimlikServisi();
    public static IMusteriServisi Musteri { get; } = new MusteriServisi();
    public static IAracServisi Arac { get; } = new AracServisi();
    public static IPersonelServisi Personel { get; } = new PersonelServisi();
    public static IParcaServisi Parca { get; } = new ParcaServisi();
    public static IIsEmriServisi IsEmri { get; } = new IsEmriServisi();
    public static IRaporServisi Rapor { get; } = new RaporServisi();
    public static IYapayZekaServisi YapayZeka { get; } = new YapayZekaServisi();
}
