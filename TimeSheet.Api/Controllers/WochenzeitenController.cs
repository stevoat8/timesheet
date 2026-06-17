using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using TimeSheet.Api.Dtos;
using TimeSheet.Api.Mappings;
using TimeSheet.Api.Services;

namespace TimeSheet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WochenzeitenController(IWochenzeitService wochenzeitService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<WochenzeitDto>>> Get([FromQuery] string? datum, CancellationToken cancellationToken)
    {
        if (!TryParseIsoDate(datum, out var parsedDatum))
        {
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["datum"] = ["datum must be a valid ISO date in the format yyyy-MM-dd."]
            }));
        }

        var wochenzeiten = await wochenzeitService.GetAsync(parsedDatum, cancellationToken);
        return Ok(wochenzeiten.Select(x => x.MapToDto()).ToArray());
    }

    private static bool TryParseIsoDate(string? value, out DateOnly? date)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            date = null;
            return true;
        }

        var isValid = DateOnly.TryParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var parsedDate);

        date = isValid ? parsedDate : null;
        return isValid;
    }
}
