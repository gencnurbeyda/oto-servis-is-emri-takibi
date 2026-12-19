using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities.Abstract;
using OtoServis.Entities.Concrete;

namespace OtoServis.DataAccess.Configurations;

/// <summary>
/// Kisi'den türeyen tüm sınıfların ortak sütun ayarları.
/// Generic + kısıtlama (where T : Kisi): Bu metot yalnızca Kisi türündeki sınıflar için çağrılabilir.
/// Böylece Ad/Soyad/Telefon ayarlarını Musteri ve Personel için iki kez yazmıyoruz.
/// </summary>
internal static class KisiAyarlari
{
    public static void OrtakAlanlariAyarla<T>(EntityTypeBuilder<T> builder) where T : Kisi
    {
        builder.Property(k => k.Ad).IsRequired().HasMaxLength(50);
        builder.Property(k => k.Soyad).IsRequired().HasMaxLength(50);
        builder.Property(k => k.Telefon).IsRequired().HasMaxLength(11);
        builder.Property(k => k.Eposta).HasMaxLength(100);
    }
}

public class MusteriConfiguration : IEntityTypeConfiguration<Musteri>
{
    public void Configure(EntityTypeBuilder<Musteri> builder)
    {
        builder.ToTable("Musteriler");
        KisiAyarlari.OrtakAlanlariAyarla(builder);

        builder.Property(m => m.FirmaAdi).HasMaxLength(150);
        builder.Property(m => m.VergiNo).HasMaxLength(11);
        builder.Property(m => m.Adres).HasMaxLength(500);

        // Telefonla hızlı arama için indeks.
        builder.HasIndex(m => m.Telefon);
    }
}

public class PersonelConfiguration : IEntityTypeConfiguration<Personel>
{
    public void Configure(EntityTypeBuilder<Personel> builder)
    {
        builder.ToTable("Personeller");
        KisiAyarlari.OrtakAlanlariAyarla(builder);

        builder.Property(p => p.KullaniciAdi).IsRequired().HasMaxLength(30);
        builder.Property(p => p.SifreHash).IsRequired().HasMaxLength(200);
        builder.Property(p => p.UzmanlikAlani).HasMaxLength(100);
        builder.Property(p => p.SaatlikUcret).HasPrecision(10, 2);

        // Aynı kullanıcı adıyla iki personel olamaz (benzersiz indeks).
        builder.HasIndex(p => p.KullaniciAdi).IsUnique();
    }
}
