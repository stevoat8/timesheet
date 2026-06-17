using Microsoft.AspNetCore.Mvc;
using TimeSheet.Api.Dtos;
using TimeSheet.Api.Helpers;
using TimeSheet.Api.Mappings;
using TimeSheet.Api.Services;

namespace TimeSheet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WochenstundenController(IWochenstundenService wochenstundenService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<WochenstundenDto>>> Get([FromQuery] string? datum, CancellationToken cancellationToken)
    {
        if (!DateValidationHelper.TryParseIsoDate(datum, out var parsedDatum))
        {
            return BadRequest(DateValidationHelper.CreateIsoDateValidationProblem(nameof(datum)));
        }

        var wochenstunden = await wochenstundenService.GetAsync(parsedDatum, cancellationToken);
        return Ok(wochenstunden.Select(x => x.MapToDto()).ToArray());
    }
}
