using System.Text.Json.Serialization;

namespace TimeSheet.Api.Dtos;

public record WeeklyScheduleDto
{
    public int Id { get; init; }

    public DateOnly ValidFrom { get; init; }

    public DateOnly? ValidTo { get; init; }

    [JsonPropertyName("Mon")]
    public double MondayHours { get; init; }

    [JsonPropertyName("Tue")]
    public double TuesdayHours { get; init; }

    [JsonPropertyName("Wed")]
    public double WednesdayHours { get; init; }

    [JsonPropertyName("Thu")]
    public double ThursdayHours { get; init; }

    [JsonPropertyName("Fri")]
    public double FridayHours { get; init; }
}
