using Microsoft.AspNetCore.Mvc;
using TimeSheet.Api.Dtos;
using TimeSheet.Api.Helpers;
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
        if (!DateValidationHelper.TryParseRequiredIsoDate(datum, out var parsedDatum))
        {
            return BadRequest(DateValidationHelper.CreateIsoDateValidationProblem(nameof(datum)));
        }

        var tag = await tagService.GetByDatumAsync(parsedDatum, cancellationToken);

        return tag is null
            ? NotFound()
            : Ok(tag.MapToDto());
    }
}
