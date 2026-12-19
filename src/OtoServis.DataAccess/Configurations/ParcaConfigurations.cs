using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OtoServis.Entities.Concrete;

namespace OtoServis.DataAccess.Configurations;

public class ParcaKategoriConfiguration : IEntityTypeConfiguration<ParcaKategori>
{
    public void Configure(EntityTypeBuilder<ParcaKategori> builder)
    {
        builder.ToTable("ParcaKategorileri");
        builder.Property(k => k.Ad).IsRequired().HasMaxLength(50);
        builder.Property(k => k.Aciklama).HasMaxLength(250);
        builder.HasIndex(k => k.Ad).IsUnique();
    }
}

public class ParcaConfiguration : IEntityTypeConfiguration<Parca>
{
    public void Configure(EntityTypeBuilder<Parca> builder)
    {
        builder.ToTable("Parcalar");

        builder.Property(p => p.StokKodu).IsRequired().HasMaxLength(30);
        builder.Property(p => p.Ad).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Marka).HasMaxLength(50);

        builder.HasIndex(p => p.StokKodu).IsUnique();

        builder.HasOne(p => p.Kategori)
               .WithMany(k => k.Parcalar)
               .HasForeignKey(p => p.KategoriId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
