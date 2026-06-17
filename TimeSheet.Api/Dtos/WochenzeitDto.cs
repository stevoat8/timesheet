namespace TimeSheet.Api.Dtos;

public record WochenzeitDto
{
    public int Id { get; init; }

    public string Wochentag { get; init; } = string.Empty;

    public DateOnly GueltigVon { get; init; }

    public DateOnly? GueltigBis { get; init; }

    public double Sollstunden { get; init; }
}
