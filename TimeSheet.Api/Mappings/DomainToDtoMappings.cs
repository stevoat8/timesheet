using TimeSheet.Api.Dtos;
using TimeSheet.Domain.Models;

namespace TimeSheet.Api.Mappings;

public static class DomainToDtoMappings
{
    public static TagDto MapToDto(this Tag tag) => new()
    {
        Datum = tag.Datum,
        Status = tag.Status.ToString(),
        KvStunden = tag.KvStunden,
        NkvStunden = tag.NkvStunden
    };

    public static MonthlyTimesheetDto MapToDto(this MonthlyTimesheet monthlyTimesheet) => new()
    {
        Year = monthlyTimesheet.Year,
        Month = monthlyTimesheet.Month,
        Days = monthlyTimesheet.Days
            .Select(day => day.MapToDto())
            .ToArray(),
        Summary = monthlyTimesheet.Summary.MapToDto()
    };

    public static MonthlyTimesheetDayDto MapToDto(this MonthlyTimesheetDay day) => new()
    {
        Date = day.Date,
        Weekday = day.Weekday?.ToString() ?? string.Empty,
        Status = day.Status.ToString(),
        TargetHours = day.TargetHours,
        KvHours = day.KvHours,
        NkvHours = day.NkvHours
    };

    public static MonthlySummaryDto MapToDto(this MonthlySummary summary) => new()
    {
        TargetHours = summary.TargetHours,
        BonusThreshold = summary.BonusThreshold,
        KvHours = summary.KvHours,
        NkvHours = summary.NkvHours,
        BonusEligibleKvHours = summary.BonusEligibleKvHours
    };

    public static WochenzeitDto MapToDto(this Wochenzeit wochenzeit) => new()
    {
        Id = wochenzeit.Id,
        Wochentag = wochenzeit.Wochentag.ToString(),
        GueltigVon = wochenzeit.GueltigVon,
        GueltigBis = wochenzeit.GueltigBis,
        Sollstunden = wochenzeit.Sollstunden
    };
}