using TimeSheet.Domain.Models;

namespace TimeSheet.Domain.Repositories;

public interface IWorkdayRepository
{
    Task<Workday?> GetByDateAsync(DateOnly date, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Workday>> GetByRangeAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken);
}
