namespace TimeSheet.Api.Dtos;

public record MonthlySummaryDto
{
    public double TotalBillableHours { get; init; }

    public double TotalNonBillableHours { get; init; }

    public double BillablePercentage { get; init; }

    public double NonBillablePercentage { get; init; }

    public double MonthlyTargetHours { get; init; }

    public double MonthlyTargetBillableHours { get; init; }

    public double BonusHours { get; init; }
}
