using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Api.Services;

public interface ITagService
{
    Task<Tag?> GetByDatumAsync(DateOnly datum, CancellationToken cancellationToken);
}

internal class TagService(ITagRepository tagRepository) : ITagService
{
    public Task<Tag?> GetByDatumAsync(DateOnly datum, CancellationToken cancellationToken)
    {
        return tagRepository.GetByDatumAsync(datum, cancellationToken);
    }
}
