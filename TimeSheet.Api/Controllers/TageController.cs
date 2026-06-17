using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using TimeSheet.Api.Dtos;
using TimeSheet.Api.Mappings;
using TimeSheet.Api.Services;

namespace TimeSheet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TageController(ITagService tagService) : ControllerBase
{
    [HttpGet("{datum}")]
    public async Task<ActionResult<TagDto>> GetByDatum(string datum, CancellationToken cancellationToken)
    {
        if (!DateOnly.TryParseExact(datum, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDatum))
        {
            return BadRequest(new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                ["datum"] = ["datum must be a valid ISO date in the format yyyy-MM-dd."]
            }));
        }

        var tag = await tagService.GetByDatumAsync(parsedDatum, cancellationToken);

        return tag is null 
            ? NotFound() 
            : Ok(tag.MapToDto());
    }
}
