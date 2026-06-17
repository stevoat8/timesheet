namespace TimeSheet.Domain.Models;

public class MonthlySummary
{
    public double TargetHours { get; set; }

    public double BonusThreshold { get; set; }

    public double KvHours { get; set; }

    public double NkvHours { get; set; }

    public double BonusEligibleKvHours { get; set; }
}
