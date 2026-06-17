using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Persistence.Repositories;

internal class TagRepository(TimeSheetDbContext dbContext) : ITagRepository
{
    public Task<Tag?> GetByDatumAsync(DateOnly datum, CancellationToken cancellationToken)
    {
        return dbContext.Tage
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Datum == datum, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Tag>> GetByRangeAsync(DateOnly von, DateOnly bis, CancellationToken cancellationToken)
    {
        return await dbContext.Tage
            .AsNoTracking()
            .Where(x => x.Datum >= von && x.Datum <= bis)
            .OrderBy(x => x.Datum)
            .ToListAsync(cancellationToken);
    }
}
