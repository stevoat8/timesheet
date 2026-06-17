namespace TimeSheet.Domain.Models;

public class MonthlySummary
{
    public double TotalKvHours { get; set; }

    public double TotalNkvHours { get; set; }

    public double KvPercentage { get; set; }

    public double NkvPercentage { get; set; }

    public double MonthlyTargetHours { get; set; }

    public double MonthlyTargetKvHours { get; set; }

    public double BonusHours { get; set; }
}
