using System.ComponentModel.DataAnnotations;
using HospitalApi.Services.Interfaces;
using HospitalApi.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalApi.Controllers;

[ApiController]

[Authorize]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [Authorize(Roles = Roles.Admin)]

    [HttpGet("daily-summary")]
    public async Task<IActionResult> GetDailySummary(
        [FromQuery, Required] DateOnly? date)
    {
        var summary = await _reportService.GetDailySummaryAsync(date!.Value);

        return Ok(summary);
    }
}