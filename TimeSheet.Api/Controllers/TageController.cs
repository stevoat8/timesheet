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
    [HttpGet("{date}")]
    public async Task<ActionResult<TagDto>> GetByDatum(string date, CancellationToken cancellationToken)
    {
        if (!DateValidationHelper.TryParseRequiredIsoDate(date, out var parsedDate))
        {
            return BadRequest(DateValidationHelper.CreateIsoDateValidationProblem(nameof(date)));
        }

        var tag = await tagService.GetByDatumAsync(parsedDate, cancellationToken);

        return tag is null 
            ? NotFound() 
            : Ok(tag.MapToDto());
    }
}
