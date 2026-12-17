using System.Security.Claims;
using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Services.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscapeRoom.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService reportService;

        public ReportsController(IReportService reportService)
        {
            this.reportService = reportService;
        }

        [HttpGet("mine")]
        public async Task<IActionResult> GetMyReports()
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var reports = await reportService.GetMyReportsAsync(userId);
            return Ok(reports);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ReportRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await reportService.CreateReportAsync(request, userId);

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var reports = await reportService.GetAllReportsAsync();
            return Ok(reports);
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(string id, [FromBody] UpdateReportStatusRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await reportService.UpdateReportStatusAsync(id, request.Status, userId);

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        private string? GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        private IActionResult ToErrorResult(List<string> errors)
        {
            if (errors.Any(e => e.Contains("not found", StringComparison.OrdinalIgnoreCase)))
            {
                return NotFound(new { errors });
            }

            return BadRequest(new { errors });
        }
    }

    public class UpdateReportStatusRequest
    {
        public EscapeRoom.Infrastructure.Data.Enums.ReportStatus Status { get; set; }
    }
}
