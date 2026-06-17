using TimeSheet.Api.Dtos;
using TimeSheet.Domain.Models;

namespace TimeSheet.Api.Mappings;

public static class DomainToDtoMappings
{
    public static WorkdayDto MapToDto(this Workday workday) => new()
    {
        Date = workday.Date,
        Status = workday.Status.ToString(),
        BillableHours = workday.BillableHours,
        NonBillableHours = workday.NonBillableHours
    };

    public static WeeklyScheduleDto MapToDto(this WeeklySchedule weeklySchedule) => new()
    {
        Id = weeklySchedule.Id,
        ValidFrom = weeklySchedule.ValidFrom,
        ValidTo = weeklySchedule.ValidTo,
        MondayHours = weeklySchedule.MondayHours,
        TuesdayHours = weeklySchedule.TuesdayHours,
        WednesdayHours = weeklySchedule.WednesdayHours,
        ThursdayHours = weeklySchedule.ThursdayHours,
        FridayHours = weeklySchedule.FridayHours
    };

    public static MonthlySummaryDto MapToDto(this MonthlySummary summary) => new()
    {
        TotalBillableHours = summary.TotalBillableHours,
        TotalNonBillableHours = summary.TotalNonBillableHours,
        BillablePercentage = summary.BillablePercentage,
        NonBillablePercentage = summary.NonBillablePercentage,
        MonthlyTargetHours = summary.MonthlyTargetHours,
        MonthlyTargetBillableHours = summary.MonthlyTargetBillableHours,
        BonusHours = summary.BonusHours
    };

    public static MonthlyTimesheetDto MapToDto(this MonthlyTimesheet monthlyTimesheet) => new()
    {
        Year = monthlyTimesheet.Year,
        Month = monthlyTimesheet.Month,
        Days = monthlyTimesheet.Days.Select(day => day.MapToDto()).ToArray(),
        Summary = monthlyTimesheet.Summary.MapToDto()
    };
}
