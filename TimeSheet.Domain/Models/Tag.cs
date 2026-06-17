using TimeSheet.Domain.Enums;

namespace TimeSheet.Domain.Models;

public class Tag
{
    public DateOnly Datum { get; set; }

    public DayStatus Status { get; set; }

    public double KvStunden { get; set; }

    public double NkvStunden { get; set; }
}
