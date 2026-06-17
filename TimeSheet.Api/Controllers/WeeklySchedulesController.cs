using Microsoft.AspNetCore.Mvc;
using TimeSheet.Api.Dtos;
using TimeSheet.Api.Helpers;
using TimeSheet.Api.Mappings;
using TimeSheet.Api.Services;

namespace TimeSheet.Api.Controllers;

[ApiController]
[Route("api/weekly-schedules")]
public class WeeklySchedulesController(IWeeklyScheduleService weeklyScheduleService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<WeeklyScheduleDto>>> Get([FromQuery] string? date, CancellationToken cancellationToken)
    {
        if (!DateValidationHelper.TryParseIsoDate(date, out var parsedDate))
        {
            return BadRequest(DateValidationHelper.CreateIsoDateValidationProblem(nameof(date)));
        }

        var weeklySchedules = await weeklyScheduleService.GetAsync(parsedDate, cancellationToken);
        return Ok(weeklySchedules.Select(x => x.MapToDto()).ToArray());
    }
}
