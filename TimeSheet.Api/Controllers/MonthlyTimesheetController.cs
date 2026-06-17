using Microsoft.AspNetCore.Mvc;
using TimeSheet.Api.Dtos;
using TimeSheet.Api.Mappings;
using TimeSheet.Api.Services;

namespace TimeSheet.Api.Controllers;

[ApiController]
[Route("api/monthly-timesheet")]
public class MonthlyTimesheetController(IMonthlyTimesheetService monthlyTimesheetService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<MonthlyTimesheetDto>> Get([FromQuery] int year, [FromQuery] int month, CancellationToken cancellationToken)
    {
        if (year < 1 || month is < 1 or > 12)
        {
            return BadRequest("year and month must define a valid calendar month.");
        }

        var monthlyTimesheet = await monthlyTimesheetService.GetAsync(year, month, cancellationToken);
        return Ok(monthlyTimesheet.MapToDto());
    }
}
