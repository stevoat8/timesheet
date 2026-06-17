namespace TimeSheet.Api.Dtos;

public record MonthlyTimesheetDto
{
    public int Year { get; init; }

    public int Month { get; init; }

    public IReadOnlyCollection<MonthlyTimesheetDayDto> Days { get; init; } = [];

    public MonthlySummaryDto Summary { get; init; } = new();
}
