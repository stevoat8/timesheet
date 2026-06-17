namespace TimeSheet.Api.Dtos;

public record WorkdayDto
{
    public DateOnly Date { get; init; }

    public string Status { get; init; } = string.Empty;

    public double KvHours { get; init; }

    public double NkvHours { get; init; }
}
