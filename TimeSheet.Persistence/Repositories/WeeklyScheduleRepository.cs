using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Persistence.Repositories;

internal class WeeklyScheduleRepository(TimeSheetDbContext dbContext) : IWeeklyScheduleRepository
{
    public async Task<IReadOnlyCollection<WeeklySchedule>> GetAllAsync(DateOnly? date, CancellationToken cancellationToken)
    {
        var query = dbContext.WeeklySchedules
            .AsNoTracking()
            .OrderBy(x => x.ValidFrom)
            .AsQueryable();

        if (date is not null)
        {
            query = query.Where(x => x.ValidFrom <= date && (x.ValidTo == null || x.ValidTo >= date));
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<WeeklySchedule>> GetByValidityRangeAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        return await dbContext.WeeklySchedules
            .AsNoTracking()
            .Where(x => x.ValidFrom <= to && (x.ValidTo == null || x.ValidTo >= from))
            .OrderByDescending(x => x.ValidFrom)
            .ToListAsync(cancellationToken);
    }
}
