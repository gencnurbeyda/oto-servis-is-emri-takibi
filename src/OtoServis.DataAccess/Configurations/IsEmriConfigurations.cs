using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities.Abstract;
using OtoServis.Entities.Concrete;

namespace OtoServis.DataAccess.Configurations;

public class IsEmriConfiguration : IEntityTypeConfiguration<IsEmri>
{
    public void Configure(EntityTypeBuilder<IsEmri> builder)
    {
        builder.ToTable("IsEmirleri");

        builder.Property(i => i.IsEmriNo).IsRequired().HasMaxLength(20);
        builder.Property(i => i.Sikayet).IsRequired().HasMaxLength(1000);
        builder.Property(i => i.ArizaTespiti).HasMaxLength(2000);
        builder.Property(i => i.YapayZekaOnerisi);            // uzunluk sınırı yok (PostgreSQL "text")
        builder.Property(i => i.IskontoOrani).HasPrecision(5, 2);
        builder.Property(i => i.KdvOrani).HasPrecision(5, 2);

        builder.HasIndex(i => i.IsEmriNo).IsUnique();
        builder.HasIndex(i => i.Durum);
        builder.HasIndex(i => i.AcilisTarihi);

        builder.HasOne(i => i.Arac)
               .WithMany(a => a.IsEmirleri)
               .HasForeignKey(i => i.AracId)
               .OnDelete(DeleteBehavior.Restrict);

        // Personel tablosuna İKİ ayrı ilişki var (danışman ve usta), bu yüzden açıkça belirtiyoruz.
        builder.HasOne(i => i.Danisman)
               .WithMany()
               .HasForeignKey(i => i.DanismanId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Usta)
               .WithMany()
               .HasForeignKey(i => i.UstaId)
               .OnDelete(DeleteBehavior.SetNull);

        // Kalemler ve durum geçmişi: iş emri silinirse bunlar da silinir (Cascade).
        builder.HasMany(i => i.Kalemler)
               .WithOne(k => k.IsEmri)
               .HasForeignKey(k => k.IsEmriId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(i => i.DurumGecmisi)
               .WithOne(g => g.IsEmri)
               .HasForeignKey(g => g.IsEmriId)
               .OnDelete(DeleteBehavior.Cascade);

        // Koleksiyonlar dışarıya salt okunur; EF verileri doğrudan private listelere (_kalemler) yazsın.
        builder.Navigation(i => i.Kalemler).HasField("_kalemler").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(i => i.DurumGecmisi).HasField("_durumGecmisi").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

/// <summary>
/// Kalıtım hiyerarşisinin veritabanına eşlenmesi: TPH (Table Per Hierarchy).
/// ParcaKalemi ve IscilikKalemi TEK bir tabloda (IsKalemleri) tutulur.
/// "KalemTipi" sütunu her satırın hangi sınıfa ait olduğunu söyler.
/// </summary>
public class IsKalemiConfiguration : IEntityTypeConfiguration<IsKalemi>
{
    public void Configure(EntityTypeBuilder<IsKalemi> builder)
    {
        builder.ToTable("IsKalemleri");

        builder.HasDiscriminator<string>("KalemTipi")
               .HasValue<ParcaKalemi>("Parca")
               .HasValue<IscilikKalemi>("Iscilik");

        builder.Property("KalemTipi").HasMaxLength(10);
        builder.Property(k => k.Aciklama).IsRequired().HasMaxLength(250);
    }
}

public class ParcaKalemiConfiguration : IEntityTypeConfiguration<ParcaKalemi>
{
    public void Configure(EntityTypeBuilder<ParcaKalemi> builder)
    {
        builder.HasOne(k => k.Parca)
               .WithMany()
               .HasForeignKey(k => k.ParcaId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class IscilikKalemiConfiguration : IEntityTypeConfiguration<IscilikKalemi>
{
    public void Configure(EntityTypeBuilder<IscilikKalemi> builder)
    {
        builder.Property(k => k.Saat).HasPrecision(6, 2);
        builder.Property(k => k.SaatlikUcret).HasPrecision(10, 2);

        builder.HasOne(k => k.Usta)
               .WithMany()
               .HasForeignKey(k => k.UstaId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}

public class IsEmriDurumGecmisiConfiguration : IEntityTypeConfiguration<IsEmriDurumGecmisi>
{
    public void Configure(EntityTypeBuilder<IsEmriDurumGecmisi> builder)
    {
        builder.ToTable("IsEmriDurumGecmisleri");
        builder.Property(g => g.Not).HasMaxLength(500);

        builder.HasOne(g => g.Personel)
               .WithMany()
               .HasForeignKey(g => g.PersonelId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
