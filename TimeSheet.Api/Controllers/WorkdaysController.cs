using Microsoft.AspNetCore.Mvc;
using TimeSheet.Api.Dtos;
using TimeSheet.Api.Helpers;
using TimeSheet.Api.Mappings;
using TimeSheet.Api.Services;

namespace TimeSheet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkdaysController(IWorkdayService workdayService) : ControllerBase
{
    [HttpGet("{date}")]
    public async Task<ActionResult<WorkdayDto>> GetByDate(string date, CancellationToken cancellationToken)
    {
        if (!DateValidationHelper.TryParseRequiredIsoDate(date, out var parsedDate))
        {
            return BadRequest(DateValidationHelper.CreateIsoDateValidationProblem(nameof(date)));
        }

        var workday = await workdayService.GetByDateAsync(parsedDate, cancellationToken);

        return workday is null
            ? NotFound()
            : Ok(workday.MapToDto());
    }
}
