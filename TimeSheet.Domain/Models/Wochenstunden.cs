namespace TimeSheet.Domain.Models;

public class Wochenstunden
{
    public int Id { get; set; }

    public DateOnly GueltigVon { get; set; }

    public DateOnly? GueltigBis { get; set; }

    public double MontagStunden { get; set; }

    public double DienstagStunden { get; set; }

    public double MittwochStunden { get; set; }

    public double DonnerstagStunden { get; set; }

    public double FreitagStunden { get; set; }

    public double? GetSollstunden(DayOfWeek dayOfWeek)
    {
        return dayOfWeek switch
        {
            DayOfWeek.Monday => MontagStunden,
            DayOfWeek.Tuesday => DienstagStunden,
            DayOfWeek.Wednesday => MittwochStunden,
            DayOfWeek.Thursday => DonnerstagStunden,
            DayOfWeek.Friday => FreitagStunden,
            _ => null
        };
    }
}
