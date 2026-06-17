using TimeSheet.Domain.Enums;

namespace TimeSheet.Domain.Models;

public class Workday
{
    public DateOnly Date { get; set; }

    public DayStatus Status { get; set; }

    public double KvHours { get; set; }

    public double NkvHours { get; set; }
}
