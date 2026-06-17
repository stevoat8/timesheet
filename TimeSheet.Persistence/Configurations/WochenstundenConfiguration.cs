using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeSheet.Domain.Models;

namespace TimeSheet.Persistence.Configurations;

public class WochenstundenConfiguration : IEntityTypeConfiguration<Wochenstunden>
{
    public void Configure(EntityTypeBuilder<Wochenstunden> builder)
    {
        builder.ToTable("Wochenstunden");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id");

        builder.Property(x => x.GueltigVon)
            .HasColumnName("GueltigVon")
            .IsRequired();

        builder.Property(x => x.GueltigBis)
            .HasColumnName("GueltigBis");

        builder.Property(x => x.MontagStunden)
            .HasColumnName("MontagStunden")
            .IsRequired();

        builder.Property(x => x.DienstagStunden)
            .HasColumnName("DienstagStunden")
            .IsRequired();

        builder.Property(x => x.MittwochStunden)
            .HasColumnName("MittwochStunden")
            .IsRequired();

        builder.Property(x => x.DonnerstagStunden)
            .HasColumnName("DonnerstagStunden")
            .IsRequired();

        builder.Property(x => x.FreitagStunden)
            .HasColumnName("FreitagStunden")
            .IsRequired();
    }
}
