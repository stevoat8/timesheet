namespace TimeSheet.Domain.Models;

public class MonthlySummary
{
    public double TotalBillableHours { get; set; }

    public double TotalNonBillableHours { get; set; }

    public double BillablePercentage { get; set; }

    public double NonBillablePercentage { get; set; }

    public double MonthlyTargetHours { get; set; }

    public double MonthlyTargetBillableHours { get; set; }

    public double BonusHours { get; set; }
}
