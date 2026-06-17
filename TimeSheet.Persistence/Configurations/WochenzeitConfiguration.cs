using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeSheet.Domain.Models;

namespace TimeSheet.Persistence.Configurations;

public class WochenzeitConfiguration : IEntityTypeConfiguration<Wochenzeit>
{
    public void Configure(EntityTypeBuilder<Wochenzeit> builder)
    {
        builder.ToTable("Wochenzeiten");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("Id");

        builder.Property(x => x.Wochentag)
            .HasColumnName("Wochentag")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.GueltigVon)
            .HasColumnName("GueltigVon")
            .IsRequired();

        builder.Property(x => x.GueltigBis)
            .HasColumnName("GueltigBis");

        builder.Property(x => x.Sollstunden)
            .HasColumnName("Sollstunden")
            .IsRequired();
    }
}
