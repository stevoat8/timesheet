using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain.Enums;
using TimeSheet.Domain.Models;

namespace TimeSheet.Persistence.Seeding;

internal static class TimeSheetDataSeeder
{
    public static async Task SeedAsync(TimeSheetDbContext dbContext)
    {
        if (!await dbContext.WeeklySchedules.AnyAsync())
        {
            dbContext.WeeklySchedules.AddRange(
                new WeeklySchedule
                {
                    Id = 1,
                    ValidFrom = new DateOnly(2025, 1, 1),
                    ValidTo = new DateOnly(2026, 5, 31),
                    MondayHours = 6,
                    TuesdayHours = 6,
                    WednesdayHours = 7,
                    ThursdayHours = 7,
                    FridayHours = 6
                },
                new WeeklySchedule
                {
                    Id = 2,
                    ValidFrom = new DateOnly(2026, 6, 1),
                    ValidTo = null,
                    MondayHours = 8,
                    TuesdayHours = 6,
                    WednesdayHours = 8,
                    ThursdayHours = 8,
                    FridayHours = 6
                });
        }

        if (!await dbContext.Workdays.AnyAsync())
        {
            dbContext.Workdays.Add(new Workday
            {
                Date = new DateOnly(2026, 6, 1),
                Status = WorkdayStatus.Work,
                BillableHours = 8,
                NonBillableHours = 0
            });
        }

        await dbContext.SaveChangesAsync();
    }
}
