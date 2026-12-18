namespace OtoServis.Entities.Interfaces;

/// <summary>
/// Tutarı hesaplanabilen her nesnenin uyması gereken sözleşme.
/// Hem tek bir iş kalemi (parça / işçilik) hem de iş emrinin tamamı bu arayüzü uygular.
/// Böylece "tutarı olan her şey" aynı şekilde ele alınabilir.
/// </summary>
public interface ITutarHesaplanabilir
{
    decimal ToplamTutar();
}
