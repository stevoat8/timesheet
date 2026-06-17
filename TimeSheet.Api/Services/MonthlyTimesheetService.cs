using TimeSheet.Domain.Enums;
using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Api.Services;

public interface IMonthlyTimesheetService
{
    Task<MonthlyTimesheet> GetAsync(int year, int month, CancellationToken cancellationToken);
}

internal class MonthlyTimesheetService(
    ITagRepository tagRepository,
    IWochenstundenRepository wochenstundenRepository,
    IMonthlyStatisticsCalculator monthlyStatisticsCalculator) : IMonthlyTimesheetService
{
    public async Task<MonthlyTimesheet> GetAsync(int year, int month, CancellationToken cancellationToken)
    {
        var monthStart = new DateOnly(year, month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var tags = await tagRepository.GetByRangeAsync(monthStart, monthEnd, cancellationToken);
        var wochenstunden = await wochenstundenRepository.GetByValidityRangeAsync(monthStart, monthEnd, cancellationToken);
        var tagLookup = tags.ToDictionary(x => x.Datum);

        var workdays = GetRelevantDates(monthStart, monthEnd)
            .Select(date => CreateWorkday(date, tagLookup))
            .ToArray();

        var summary = monthlyStatisticsCalculator.Calculate(workdays, wochenstunden);

        return new MonthlyTimesheet
        {
            Year = year,
            Month = month,
            Days = workdays,
            Summary = summary
        };
    }

    private static IReadOnlyCollection<DateOnly> GetRelevantDates(DateOnly monthStart, DateOnly monthEnd)
    {
        var dates = new List<DateOnly>();
        for (var date = monthStart; date <= monthEnd; date = date.AddDays(1))
        {
            if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                continue;
            }

            dates.Add(date);
        }

        return dates;
    }

    private static Workday CreateWorkday(DateOnly date, IReadOnlyDictionary<DateOnly, Tag> tagLookup)
    {
        if (tagLookup.TryGetValue(date, out var tag))
        {
            return new Workday
            {
                Date = date,
                Status = tag.Status,
                KvHours = tag.KvStunden,
                NkvHours = tag.NkvStunden
            };
        }

        return new Workday
        {
            Date = date,
            Status = DayStatus.NichtErfasst,
            KvHours = 0,
            NkvHours = 0
        };
    }
}
