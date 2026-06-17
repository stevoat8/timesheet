using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Persistence.Repositories;

internal class WorkdayRepository(TimeSheetDbContext dbContext) : IWorkdayRepository
{
    public Task<Workday?> GetByDateAsync(DateOnly date, CancellationToken cancellationToken)
    {
        return dbContext.Workdays
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Date == date, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Workday>> GetByRangeAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        return await dbContext.Workdays
            .AsNoTracking()
            .Where(x => x.Date >= from && x.Date <= to)
            .OrderBy(x => x.Date)
            .ToListAsync(cancellationToken);
    }
}
