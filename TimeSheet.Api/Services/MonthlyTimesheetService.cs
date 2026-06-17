using TimeSheet.Domain.Enums;
using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Api.Services;

public interface IMonthlyTimesheetService
{
    Task<MonthlyTimesheet> GetAsync(int year, int month, CancellationToken cancellationToken);
}

internal class MonthlyTimesheetService(ITagRepository tagRepository, IWochenzeitRepository wochenzeitRepository) : IMonthlyTimesheetService
{
    public async Task<MonthlyTimesheet> GetAsync(int year, int month, CancellationToken cancellationToken)
    {
        var monthStart = new DateOnly(year, month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var tage = await tagRepository.GetByRangeAsync(monthStart, monthEnd, cancellationToken);

        var wochenzeiten = await wochenzeitRepository.GetByValidityRangeAsync(monthStart, monthEnd, cancellationToken);

        var days = tage
            .Select(tag => MapDay(tag, wochenzeiten))
            .ToList();

        var summary = new MonthlySummary
        {
            TargetHours = RoundHours(days.Sum(x => x.TargetHours)),
            KvHours = RoundHours(days.Sum(x => x.KvHours)),
            NkvHours = RoundHours(days.Sum(x => x.NkvHours))
        };

        summary.BonusThreshold = RoundHours(summary.TargetHours * 0.95);
        summary.BonusEligibleKvHours = RoundHours(Math.Max(0, summary.KvHours - summary.BonusThreshold));

        return new MonthlyTimesheet
        {
            Year = year,
            Month = month,
            Days = days,
            Summary = summary
        };
    }

    private static MonthlyTimesheetDay MapDay(Tag tag, IReadOnlyCollection<Wochenzeit> wochenzeiten)
    {
        var weekday = ToWeekdayCode(tag.Datum.DayOfWeek);

        return new MonthlyTimesheetDay
        {
            Date = tag.Datum,
            Weekday = weekday,
            Status = tag.Status,
            TargetHours = CalculateTargetHours(tag, weekday, wochenzeiten),
            KvHours = tag.KvStunden,
            NkvHours = tag.NkvStunden
        };
    }

    private static double CalculateTargetHours(Tag tag, WeekdayCode? weekday, IReadOnlyCollection<Wochenzeit> wochenzeiten)
    {
        if (tag.Status is DayStatus.Urlaub or DayStatus.Feiertag or DayStatus.Frei)
        {
            return 0;
        }

        if (weekday is null)
        {
            return 0;
        }

        var regel = wochenzeiten.FirstOrDefault(x =>
            x.Wochentag == weekday &&
            x.GueltigVon <= tag.Datum &&
            (x.GueltigBis == null || x.GueltigBis >= tag.Datum));

        if (regel is null)
        {
            throw new InvalidOperationException($"Keine Wochenzeit-Regel fuer {weekday} am {tag.Datum:yyyy-MM-dd} gefunden.");
        }

        return regel.Sollstunden;
    }

    private static WeekdayCode? ToWeekdayCode(DayOfWeek dayOfWeek)
    {
        return dayOfWeek switch
        {
            DayOfWeek.Monday => WeekdayCode.Mo,
            DayOfWeek.Tuesday => WeekdayCode.Di,
            DayOfWeek.Wednesday => WeekdayCode.Mi,
            DayOfWeek.Thursday => WeekdayCode.Do,
            DayOfWeek.Friday => WeekdayCode.Fr,
            _ => null
        };
    }

    private static double RoundHours(double value)
    {
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
