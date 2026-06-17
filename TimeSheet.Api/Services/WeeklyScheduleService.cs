using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Api.Services;

public interface IWeeklyScheduleService
{
    Task<IReadOnlyCollection<WeeklySchedule>> GetAsync(DateOnly? date, CancellationToken cancellationToken);
}

internal class WeeklyScheduleService(IWeeklyScheduleRepository weeklyScheduleRepository) : IWeeklyScheduleService
{
    public Task<IReadOnlyCollection<WeeklySchedule>> GetAsync(DateOnly? date, CancellationToken cancellationToken)
    {
        return weeklyScheduleRepository.GetAllAsync(date, cancellationToken);
    }
}
