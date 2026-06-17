namespace TimeSheet.Api.Dtos;

public record MonthlySummaryDto
{
    public double TargetHours { get; init; }

    public double BonusThreshold { get; init; }

    public double KvHours { get; init; }

    public double NkvHours { get; init; }

    public double BonusEligibleKvHours { get; init; }
}
