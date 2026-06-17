using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TimeSheet.Persistence;

internal class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TimeSheetDbContext>
{
    TimeSheetDbContext IDesignTimeDbContextFactory<TimeSheetDbContext>.CreateDbContext(string[] args)
    {
        var dbPath = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..",
            "..",
            "..",
            "..",
            "TimeSheet.Api",
            "Data",
            "timesheet.db"));

        var optionsBuilder = new DbContextOptionsBuilder<TimeSheetDbContext>();
        optionsBuilder.UseSqlite($"Data Source={dbPath}");

        return new TimeSheetDbContext(optionsBuilder.Options);
    }
}
