using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Persistence.Repositories;

internal class WochenstundenRepository(TimeSheetDbContext dbContext) : IWochenstundenRepository
{
    public async Task<IReadOnlyCollection<Wochenstunden>> GetAllAsync(DateOnly? datum, CancellationToken cancellationToken)
    {
        var query = dbContext.Wochenstunden
            .AsNoTracking()
            .OrderBy(x => x.GueltigVon)
            .AsQueryable();

        if (datum is not null)
        {
            query = query.Where(x => x.GueltigVon <= datum && (x.GueltigBis == null || x.GueltigBis >= datum));
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Wochenstunden>> GetByValidityRangeAsync(DateOnly von, DateOnly bis, CancellationToken cancellationToken)
    {
        return await dbContext.Wochenstunden
            .AsNoTracking()
            .Where(x => x.GueltigVon <= bis && (x.GueltigBis == null || x.GueltigBis >= von))
            .OrderByDescending(x => x.GueltigVon)
            .ToListAsync(cancellationToken);
    }
}
