using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeSheet.Domain.Enums;
using TimeSheet.Domain.Models;

namespace TimeSheet.Persistence.Configurations;

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("Tage");

        builder.HasKey(x => x.Datum);

        builder.Property(x => x.Datum)
            .HasColumnName("Datum");

        builder.Property(x => x.Status)
            .HasColumnName("Status")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.KvStunden)
            .HasColumnName("KvStunden")
            .IsRequired();

        builder.Property(x => x.NkvStunden)
            .HasColumnName("NkvStunden")
            .IsRequired();

        builder.HasData(
            new Tag
            {
                Datum = new DateOnly(2026, 6, 1),
                Status = DayStatus.Arbeit,
                KvStunden = 8,
                NkvStunden = 0
            });
    }
}
