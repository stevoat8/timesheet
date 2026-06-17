using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TimeSheet.Persistence.Seeding;

namespace TimeSheet.Persistence;

public static class MigrationExtensions
{
    public static async Task ApplyMigrationsAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TimeSheetDbContext>();
        await dbContext.Database.MigrateAsync();
        await TimeSheetDataSeeder.SeedAsync(dbContext);
    }
}
