namespace OtoServis.Business.Modeller;

/// <summary>
/// İş emri formunda düzenlenebilen alanlar tek pakette taşınır.
/// Böylece metot 5 ayrı parametre yerine tek, anlamlı bir nesne alır.
/// </summary>
public record IsEmriBilgileri(
    int? UstaId,
    string Sikayet,
    string? ArizaTespiti,
    DateTime? TahminiTeslimTarihi,
    decimal IskontoOrani,
    decimal KdvOrani);
