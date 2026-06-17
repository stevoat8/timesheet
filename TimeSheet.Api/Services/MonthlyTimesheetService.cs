using TimeSheet.Domain.Enums;
using TimeSheet.Domain.Models;
using TimeSheet.Domain.Repositories;

namespace TimeSheet.Api.Services;

public interface IMonthlyTimesheetService
{
    Task<MonthlyTimesheet> GetAsync(int year, int month, CancellationToken cancellationToken);
}

internal class MonthlyTimesheetService(
    IWorkdayRepository workdayRepository,
    IWeeklyScheduleRepository weeklyScheduleRepository,
    IMonthlyStatisticsCalculator monthlyStatisticsCalculator) : IMonthlyTimesheetService
{
    public async Task<MonthlyTimesheet> GetAsync(int year, int month, CancellationToken cancellationToken)
    {
        var monthStart = new DateOnly(year, month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var workdays = await workdayRepository.GetByRangeAsync(monthStart, monthEnd, cancellationToken);
        var weeklySchedules = await weeklyScheduleRepository.GetByValidityRangeAsync(monthStart, monthEnd, cancellationToken);
        var workdayLookup = workdays.ToDictionary(x => x.Date);

        var monthlyWorkdays = GetRelevantDates(monthStart, monthEnd)
            .Select(date => CreateWorkday(date, workdayLookup))
            .ToArray();

        var summary = monthlyStatisticsCalculator.Calculate(monthlyWorkdays, weeklySchedules);

        return new MonthlyTimesheet
        {
            Year = year,
            Month = month,
            Days = monthlyWorkdays,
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

    private static Workday CreateWorkday(DateOnly date, IReadOnlyDictionary<DateOnly, Workday> workdayLookup)
    {
        if (workdayLookup.TryGetValue(date, out var workday))
        {
            return workday;
        }

        return new Workday
        {
            Date = date,
            Status = WorkdayStatus.NotRecorded,
            BillableHours = 0,
            NonBillableHours = 0
        };
    }
}
