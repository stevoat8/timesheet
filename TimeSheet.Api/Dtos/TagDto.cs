namespace TimeSheet.Api.Dtos;

public record TagDto
{
    public DateOnly Datum { get; init; }

    public string Status { get; init; } = string.Empty;

    public double KvStunden { get; init; }

    public double NkvStunden { get; init; }
}
