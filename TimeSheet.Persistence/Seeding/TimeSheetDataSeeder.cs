using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain.Enums;
using TimeSheet.Domain.Models;

namespace TimeSheet.Persistence.Seeding;

internal static class TimeSheetDataSeeder
{
    public static async Task SeedAsync(TimeSheetDbContext dbContext)
    {
        if (!await dbContext.Wochenzeiten.AnyAsync())
        {
            dbContext.Wochenzeiten.AddRange(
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

        if (!await dbContext.Tage.AnyAsync())
        {
            dbContext.Tage.Add(new Tag
            {
                Datum = new DateOnly(2026, 6, 1),
                Status = DayStatus.Arbeit,
                KvStunden = 8,
                NkvStunden = 0
            });
        }

        await dbContext.SaveChangesAsync();
    }
}
