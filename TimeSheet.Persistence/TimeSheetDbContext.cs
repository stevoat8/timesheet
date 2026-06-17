using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain.Models;
using TimeSheet.Persistence.Configurations;

namespace TimeSheet.Persistence;

internal class TimeSheetDbContext(DbContextOptions<TimeSheetDbContext> options) : DbContext(options)
{
    public DbSet<Workday> Workdays => Set<Workday>();

    public DbSet<WeeklySchedule> WeeklySchedules => Set<WeeklySchedule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new WorkdayConfiguration());
        modelBuilder.ApplyConfiguration(new WeeklyScheduleConfiguration());
    }
}
