using System.ComponentModel.DataAnnotations;

namespace OtoServis.Entities.Enums;

/// <summary>Bir iş emrinin yaşam döngüsündeki aşamalar.</summary>
public enum IsEmriDurumu
{
    [Display(Name = "Kabul Edildi")] Kabul = 1,
    [Display(Name = "Arıza Tespiti")] ArizaTespit = 2,
    [Display(Name = "Parça Bekleniyor")] ParcaBekleniyor = 3,
    [Display(Name = "Onarımda")] Onarimda = 4,
    [Display(Name = "Teslime Hazır")] Hazir = 5,
    [Display(Name = "Teslim Edildi")] TeslimEdildi = 6,
    [Display(Name = "İptal Edildi")] IptalEdildi = 7
}

/// <summary>Sistemi kullanan personelin yetki rolü.</summary>
public enum PersonelRolu
{
    [Display(Name = "Yönetici")] Yonetici = 1,
    [Display(Name = "Servis Danışmanı")] ServisDanismani = 2,
    [Display(Name = "Usta")] Usta = 3
}

public enum MusteriTipi
{
    [Display(Name = "Bireysel")] Bireysel = 1,
    [Display(Name = "Kurumsal")] Kurumsal = 2
}

public enum YakitTipi
{
    [Display(Name = "Benzin")] Benzin = 1,
    [Display(Name = "Dizel")] Dizel = 2,
    [Display(Name = "LPG")] Lpg = 3,
    [Display(Name = "Hibrit")] Hibrit = 4,
    [Display(Name = "Elektrik")] Elektrik = 5
}
