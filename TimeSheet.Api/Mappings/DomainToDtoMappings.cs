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

    public static WorkdayDto MapToDto(this Workday workday) => new()
    {
        Date = workday.Date,
        Status = workday.Status.ToString(),
        KvHours = workday.KvHours,
        NkvHours = workday.NkvHours
    };

    public static MonthlySummaryDto MapToDto(this MonthlySummary summary) => new()
    {
        TotalKvHours = summary.TotalKvHours,
        TotalNkvHours = summary.TotalNkvHours,
        KvPercentage = summary.KvPercentage,
        NkvPercentage = summary.NkvPercentage,
        MonthlyTargetHours = summary.MonthlyTargetHours,
        MonthlyTargetKvHours = summary.MonthlyTargetKvHours,
        BonusHours = summary.BonusHours
    };

    public static WochenstundenDto MapToDto(this Wochenstunden wochenstunden) => new()
    {
        Id = wochenstunden.Id,
        GueltigVon = wochenstunden.GueltigVon,
        GueltigBis = wochenstunden.GueltigBis,
        MontagStunden = wochenstunden.MontagStunden,
        DienstagStunden = wochenstunden.DienstagStunden,
        MittwochStunden = wochenstunden.MittwochStunden,
        DonnerstagStunden = wochenstunden.DonnerstagStunden,
        FreitagStunden = wochenstunden.FreitagStunden
    };
}
