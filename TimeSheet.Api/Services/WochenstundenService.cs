using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Api.Services;

public interface IWochenstundenService
{
    Task<IReadOnlyCollection<Wochenstunden>> GetAsync(DateOnly? datum, CancellationToken cancellationToken);
}

internal class WochenstundenService(IWochenstundenRepository wochenstundenRepository) : IWochenstundenService
{
    public Task<IReadOnlyCollection<Wochenstunden>> GetAsync(DateOnly? datum, CancellationToken cancellationToken)
    {
        return wochenstundenRepository.GetAllAsync(datum, cancellationToken);
    }
}
