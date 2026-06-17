using TimeSheet.Domain.Enums;

namespace TimeSheet.Domain.Models;

public class Wochenzeit
{
    public int Id { get; set; }

    public WeekdayCode Wochentag { get; set; }

    public DateOnly GueltigVon { get; set; }

    public DateOnly? GueltigBis { get; set; }

    public double Sollstunden { get; set; }
}
