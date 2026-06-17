using TimeSheet.Domain.Enums;

namespace TimeSheet.Domain.Models;

public class MonthlyTimesheetDay
{
    public DateOnly Date { get; set; }

    public WeekdayCode? Weekday { get; set; }

    public DayStatus Status { get; set; }

    public double TargetHours { get; set; }

    public double KvHours { get; set; }

    public double NkvHours { get; set; }
}
