namespace TimeSheet.Domain.Models;

public class MonthlyTimesheet
{
    public int Year { get; set; }

    public int Month { get; set; }

    public IReadOnlyCollection<MonthlyTimesheetDay> Days { get; set; } = [];

    public MonthlySummary Summary { get; set; } = new();
}
