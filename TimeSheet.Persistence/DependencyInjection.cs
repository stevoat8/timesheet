using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TimeSheet.Domain.Repositories;
using TimeSheet.Persistence.Repositories;

namespace TimeSheet.Persistence;

public static class DependencyInjection
{
    public static void AddPersistence(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TimeSheetDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<IWochenstundenRepository, WochenstundenRepository>();
    }
}
