namespace TimeSheet.Api.Dtos;

public record MonthlySummaryDto
{
    public double TotalKvHours { get; init; }

    public double TotalNkvHours { get; init; }

    public double KvPercentage { get; init; }

    public double NkvPercentage { get; init; }

    public double MonthlyTargetHours { get; init; }

    public double MonthlyTargetKvHours { get; init; }

    public double BonusHours { get; init; }
}
