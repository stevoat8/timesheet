namespace TimeSheet.Api.Dtos;

public record MonthlyTimesheetDayDto
{
    public DateOnly Date { get; init; }

    public string Weekday { get; init; } = string.Empty;

    public string Status { get; init; } = string.Empty;

    public double TargetHours { get; init; }

    public double KvHours { get; init; }

    public double NkvHours { get; init; }
}
