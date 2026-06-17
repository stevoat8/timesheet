using TimeSheet.Domain.Enums;
using TimeSheet.Domain.Models;

namespace TimeSheet.Api.Services;

public interface IMonthlyStatisticsCalculator
{
    MonthlySummary Calculate(IReadOnlyCollection<Workday> workdays, IReadOnlyCollection<Wochenstunden> wochenstunden);
}

internal class MonthlyStatisticsCalculator : IMonthlyStatisticsCalculator
{
    public MonthlySummary Calculate(IReadOnlyCollection<Workday> workdays, IReadOnlyCollection<Wochenstunden> wochenstunden)
    {
        var totalKvHours = RoundHours(workdays.Sum(x => x.KvHours));
        var totalNkvHours = RoundHours(workdays.Sum(x => x.NkvHours));
        var totalWorkedHours = totalKvHours + totalNkvHours;
        var monthlyTargetHours = RoundHours(workdays.Sum(x => ResolveTargetHours(x, wochenstunden)));
        var monthlyTargetKvHours = RoundHours(monthlyTargetHours * 0.95);

        return new MonthlySummary
        {
            TotalKvHours = totalKvHours,
            TotalNkvHours = totalNkvHours,
            KvPercentage = totalWorkedHours == 0 ? 0 : RoundHours(totalKvHours / totalWorkedHours * 100),
            NkvPercentage = totalWorkedHours == 0 ? 0 : RoundHours(totalNkvHours / totalWorkedHours * 100),
            MonthlyTargetHours = monthlyTargetHours,
            MonthlyTargetKvHours = monthlyTargetKvHours,
            BonusHours = RoundHours(Math.Max(0, totalKvHours - monthlyTargetKvHours))
        };
    }

    private static double ResolveTargetHours(Workday workday, IReadOnlyCollection<Wochenstunden> wochenstunden)
    {
        if (workday.Status is DayStatus.Urlaub or DayStatus.Feiertag or DayStatus.Frei)
        {
            return 0;
        }

        var plan = wochenstunden.FirstOrDefault(x =>
            x.GueltigVon <= workday.Date &&
            (x.GueltigBis == null || x.GueltigBis >= workday.Date));

        if (plan is null)
        {
            throw new InvalidOperationException($"Kein Wochenstunden-Datensatz fuer {workday.Date:yyyy-MM-dd} gefunden.");
        }

        var hours = plan.GetSollstunden(workday.Date.DayOfWeek);
        if (hours is null)
        {
            return 0;
        }

        return hours.Value;
    }

    private static double RoundHours(double value)
    {
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
