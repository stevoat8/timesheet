using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Api.Services;

public interface IWochenzeitService
{
    Task<IReadOnlyCollection<Wochenzeit>> GetAsync(DateOnly? datum, CancellationToken cancellationToken);
}

public class WochenzeitService(IWochenzeitRepository wochenzeitRepository) : IWochenzeitService
{
    public Task<IReadOnlyCollection<Wochenzeit>> GetAsync(DateOnly? datum, CancellationToken cancellationToken)
    {
        return wochenzeitRepository.GetAllAsync(datum, cancellationToken);
    }
}
