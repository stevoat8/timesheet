using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Api.Services;

public interface IWorkdayService
{
    Task<Workday?> GetByDateAsync(DateOnly date, CancellationToken cancellationToken);
}

internal class WorkdayService(IWorkdayRepository workdayRepository) : IWorkdayService
{
    public Task<Workday?> GetByDateAsync(DateOnly date, CancellationToken cancellationToken)
    {
        return workdayRepository.GetByDateAsync(date, cancellationToken);
    }
}
