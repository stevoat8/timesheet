using TimeSheet.Domain.Enums;
using TimeSheet.Domain.Models;

namespace TimeSheet.Api.Services;

public interface IMonthlyStatisticsCalculator
{
    MonthlySummary Calculate(IReadOnlyCollection<Workday> workdays, IReadOnlyCollection<WeeklySchedule> weeklySchedules);
}

internal class MonthlyStatisticsCalculator : IMonthlyStatisticsCalculator
{
    public MonthlySummary Calculate(IReadOnlyCollection<Workday> workdays, IReadOnlyCollection<WeeklySchedule> weeklySchedules)
    {
        var totalBillableHours = RoundHours(workdays.Sum(x => x.BillableHours));
        var totalNonBillableHours = RoundHours(workdays.Sum(x => x.NonBillableHours));
        var totalWorkedHours = totalBillableHours + totalNonBillableHours;
        var monthlyTargetHours = RoundHours(workdays.Sum(x => ResolveTargetHours(x, weeklySchedules)));
        var monthlyTargetBillableHours = RoundHours(monthlyTargetHours * 0.95);

        return new MonthlySummary
        {
            TotalBillableHours = totalBillableHours,
            TotalNonBillableHours = totalNonBillableHours,
            BillablePercentage = totalWorkedHours == 0 ? 0 : RoundHours(totalBillableHours / totalWorkedHours * 100),
            NonBillablePercentage = totalWorkedHours == 0 ? 0 : RoundHours(totalNonBillableHours / totalWorkedHours * 100),
            MonthlyTargetHours = monthlyTargetHours,
            MonthlyTargetBillableHours = monthlyTargetBillableHours,
            BonusHours = RoundHours(Math.Max(0, totalBillableHours - monthlyTargetBillableHours))
        };
    }

    private static double ResolveTargetHours(Workday workday, IReadOnlyCollection<WeeklySchedule> weeklySchedules)
    {
        if (workday.Status is WorkdayStatus.Vacation or WorkdayStatus.PublicHoliday or WorkdayStatus.Off)
        {
            return 0;
        }

        var schedule = weeklySchedules.FirstOrDefault(x =>
            x.ValidFrom <= workday.Date &&
            (x.ValidTo == null || x.ValidTo >= workday.Date));

        if (schedule is null)
        {
            throw new InvalidOperationException($"No weekly schedule found for {workday.Date:yyyy-MM-dd}.");
        }

        var hours = schedule.GetTargetHours(workday.Date.DayOfWeek);
        return hours ?? 0;
    }

    private static double RoundHours(double value)
    {
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
