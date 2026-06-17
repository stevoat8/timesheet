using Microsoft.AspNetCore.Mvc;
using TimeSheet.Api.Dtos;
using TimeSheet.Api.Helpers;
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
        if (!DateValidationHelper.TryParseIsoDate(datum, out var parsedDatum))
        {
            return BadRequest(DateValidationHelper.CreateIsoDateValidationProblem(nameof(datum)));
        }

        var wochenzeiten = await wochenzeitService.GetAsync(parsedDatum, cancellationToken);
        return Ok(wochenzeiten.Select(x => x.MapToDto()).ToArray());
    }
}
