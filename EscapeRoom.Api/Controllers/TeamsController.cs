using System.Security.Claims;
using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Services.Teams;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscapeRoom.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class TeamsController : ControllerBase
    {
        private readonly ITeamService teamService;

        public TeamsController(ITeamService teamService)
        {
            this.teamService = teamService;
        }

        [HttpGet("mine")]
        public async Task<IActionResult> GetMyTeams()
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var teams = await teamService.GetMyTeamsAsync(userId);
            return Ok(teams);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TeamRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await teamService.CreateTeamAsync(request, userId);

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        [HttpPost("join")]
        public async Task<IActionResult> Join([FromBody] TeamJoinRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await teamService.JoinTeamAsync(request.JoinCode, userId);

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Leave(string id)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await teamService.LeaveTeamAsync(id, userId);

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return NoContent();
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

    public class TeamJoinRequest
    {
        public string JoinCode { get; set; } = string.Empty;
    }
}
