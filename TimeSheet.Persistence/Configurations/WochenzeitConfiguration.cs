using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimeSheet.Domain.Enums;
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

        builder.HasData(
            new Wochenzeit { Id = 1, Wochentag = WeekdayCode.Mo, GueltigVon = new DateOnly(2025, 1, 1), GueltigBis = new DateOnly(2026, 5, 31), Sollstunden = 6 },
            new Wochenzeit { Id = 2, Wochentag = WeekdayCode.Di, GueltigVon = new DateOnly(2025, 1, 1), GueltigBis = new DateOnly(2026, 5, 31), Sollstunden = 6 },
            new Wochenzeit { Id = 3, Wochentag = WeekdayCode.Mi, GueltigVon = new DateOnly(2025, 1, 1), GueltigBis = new DateOnly(2026, 5, 31), Sollstunden = 7 },
            new Wochenzeit { Id = 4, Wochentag = WeekdayCode.Do, GueltigVon = new DateOnly(2025, 1, 1), GueltigBis = new DateOnly(2026, 5, 31), Sollstunden = 7 },
            new Wochenzeit { Id = 5, Wochentag = WeekdayCode.Fr, GueltigVon = new DateOnly(2025, 1, 1), GueltigBis = new DateOnly(2026, 5, 31), Sollstunden = 6 },
            new Wochenzeit { Id = 6, Wochentag = WeekdayCode.Mo, GueltigVon = new DateOnly(2026, 6, 1), GueltigBis = null, Sollstunden = 8 },
            new Wochenzeit { Id = 7, Wochentag = WeekdayCode.Di, GueltigVon = new DateOnly(2026, 6, 1), GueltigBis = null, Sollstunden = 6 },
            new Wochenzeit { Id = 8, Wochentag = WeekdayCode.Mi, GueltigVon = new DateOnly(2026, 6, 1), GueltigBis = null, Sollstunden = 8 },
            new Wochenzeit { Id = 9, Wochentag = WeekdayCode.Do, GueltigVon = new DateOnly(2026, 6, 1), GueltigBis = null, Sollstunden = 8 },
            new Wochenzeit { Id = 10, Wochentag = WeekdayCode.Fr, GueltigVon = new DateOnly(2026, 6, 1), GueltigBis = null, Sollstunden = 6 });
    }
}
