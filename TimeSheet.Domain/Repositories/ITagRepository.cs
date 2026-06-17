using TimeSheet.Domain.Models;

namespace TimeSheet.Domain.Repositories;

public interface ITagRepository
{
    Task<Tag?> GetByDatumAsync(DateOnly datum, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Tag>> GetByRangeAsync(DateOnly von, DateOnly bis, CancellationToken cancellationToken);
}
