using TimeSheet.Domain.Models;

namespace TimeSheet.Domain.Repositories;

public interface IWochenzeitRepository
{
    Task<IReadOnlyCollection<Wochenzeit>> GetAllAsync(DateOnly? datum, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Wochenzeit>> GetByValidityRangeAsync(DateOnly von, DateOnly bis, CancellationToken cancellationToken);
}
