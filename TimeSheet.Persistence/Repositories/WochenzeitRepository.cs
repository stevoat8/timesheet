using Microsoft.EntityFrameworkCore;
using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Persistence.Repositories;

internal class WochenzeitRepository(TimeSheetDbContext dbContext) : IWochenzeitRepository
{
    public async Task<IReadOnlyCollection<Wochenzeit>> GetAllAsync(DateOnly? datum, CancellationToken cancellationToken)
    {
        var query = dbContext.Wochenzeiten
            .AsNoTracking()
            .OrderBy(x => x.GueltigVon)
            .ThenBy(x => x.Wochentag)
            .AsQueryable();

        if (datum is not null)
        {
            query = query.Where(x => x.GueltigVon <= datum && (x.GueltigBis == null || x.GueltigBis >= datum));
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Wochenzeit>> GetByValidityRangeAsync(DateOnly von, DateOnly bis, CancellationToken cancellationToken)
    {
        return await dbContext.Wochenzeiten
            .AsNoTracking()
            .Where(x => x.GueltigVon <= bis && (x.GueltigBis == null || x.GueltigBis >= von))
            .OrderByDescending(x => x.GueltigVon)
            .ToListAsync(cancellationToken);
    }
}
