using TimeSheet.Domain.Models;

namespace TimeSheet.Domain.Repositories;

public interface IWeeklyScheduleRepository
{
    Task<IReadOnlyCollection<WeeklySchedule>> GetAllAsync(DateOnly? date, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<WeeklySchedule>> GetByValidityRangeAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken);
}
