using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities.Concrete;

namespace OtoServis.DataAccess.Configurations;

public class AracConfiguration : IEntityTypeConfiguration<Arac>
{
    public void Configure(EntityTypeBuilder<Arac> builder)
    {
        builder.ToTable("Araclar");

        builder.Property(a => a.Plaka).IsRequired().HasMaxLength(10);
        builder.Property(a => a.Marka).IsRequired().HasMaxLength(50);
        builder.Property(a => a.Model).IsRequired().HasMaxLength(50);
        builder.Property(a => a.SasiNo).HasMaxLength(17);
        builder.Property(a => a.Renk).HasMaxLength(30);

        builder.HasIndex(a => a.Plaka).IsUnique();
        builder.HasIndex(a => a.SasiNo).IsUnique();

        // İlişki: Bir müşterinin çok aracı olur (1-N).
        // Restrict: Aracı olan müşteri yanlışlıkla silinip araçları da yok olmasın.
        builder.HasOne(a => a.Musteri)
               .WithMany(m => m.Araclar)
               .HasForeignKey(a => a.MusteriId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
