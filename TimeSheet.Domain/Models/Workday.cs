using TimeSheet.Domain.Enums;

namespace TimeSheet.Domain.Models;

public class Workday
{
    public DateOnly Date { get; set; }

    public WorkdayStatus Status { get; set; }

    public double BillableHours { get; set; }

    public double NonBillableHours { get; set; }
}
