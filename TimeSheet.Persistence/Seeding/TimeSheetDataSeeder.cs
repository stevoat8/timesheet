using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain.Enums;
using TimeSheet.Domain.Models;

namespace TimeSheet.Persistence.Seeding;

internal static class TimeSheetDataSeeder
{
    public static async Task SeedAsync(TimeSheetDbContext dbContext)
    {
        if (!await dbContext.Wochenstunden.AnyAsync())
        {
            dbContext.Wochenstunden.AddRange(
                new Wochenstunden
                {
                    Id = 1,
                    GueltigVon = new DateOnly(2025, 1, 1),
                    GueltigBis = new DateOnly(2026, 5, 31),
                    MontagStunden = 6,
                    DienstagStunden = 6,
                    MittwochStunden = 7,
                    DonnerstagStunden = 7,
                    FreitagStunden = 6
                },
                new Wochenstunden
                {
                    Id = 2,
                    GueltigVon = new DateOnly(2026, 6, 1),
                    GueltigBis = null,
                    MontagStunden = 8,
                    DienstagStunden = 6,
                    MittwochStunden = 8,
                    DonnerstagStunden = 8,
                    FreitagStunden = 6
                });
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
