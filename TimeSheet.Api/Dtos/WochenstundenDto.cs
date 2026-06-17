namespace TimeSheet.Api.Dtos;

public record WochenstundenDto
{
    public int Id { get; init; }

    public DateOnly GueltigVon { get; init; }

    public DateOnly? GueltigBis { get; init; }

    public double MontagStunden { get; init; }

    public double DienstagStunden { get; init; }

    public double MittwochStunden { get; init; }

    public double DonnerstagStunden { get; init; }

    public double FreitagStunden { get; init; }
}
