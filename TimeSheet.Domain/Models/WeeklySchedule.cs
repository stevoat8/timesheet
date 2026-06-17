namespace TimeSheet.Domain.Models;

public class WeeklySchedule
{
    public int Id { get; set; }

    public DateOnly ValidFrom { get; set; }

    public DateOnly? ValidTo { get; set; }

    public double MondayHours { get; set; }

    public double TuesdayHours { get; set; }

    public double WednesdayHours { get; set; }

    public double ThursdayHours { get; set; }

    public double FridayHours { get; set; }

    public double? GetTargetHours(DayOfWeek dayOfWeek)
    {
        return dayOfWeek switch
        {
            DayOfWeek.Monday => MondayHours,
            DayOfWeek.Tuesday => TuesdayHours,
            DayOfWeek.Wednesday => WednesdayHours,
            DayOfWeek.Thursday => ThursdayHours,
            DayOfWeek.Friday => FridayHours,
            _ => null
        };
    }
}
