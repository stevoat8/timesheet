using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain.Models;
using TimeSheet.Persistence.Configurations;

namespace TimeSheet.Persistence;

internal class TimeSheetDbContext(DbContextOptions<TimeSheetDbContext> options) : DbContext(options)
{
    public DbSet<Tag> Tage => Set<Tag>();

    public DbSet<Wochenzeit> Wochenzeiten => Set<Wochenzeit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new TagConfiguration());
        modelBuilder.ApplyConfiguration(new WochenzeitConfiguration());
    }
}
