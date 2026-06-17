using TimeSheet.Domain.Models;

namespace TimeSheet.Domain.Repositories;

public interface IWochenstundenRepository
{
    Task<IReadOnlyCollection<Wochenstunden>> GetAllAsync(DateOnly? datum, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Wochenstunden>> GetByValidityRangeAsync(DateOnly von, DateOnly bis, CancellationToken cancellationToken);
}
