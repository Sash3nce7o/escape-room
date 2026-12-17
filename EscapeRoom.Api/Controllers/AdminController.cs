using System.Security.Claims;
using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscapeRoom.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService adminService;

        public AdminController(IAdminService adminService)
        {
            this.adminService = adminService;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var stats = await adminService.GetStatsAsync();
            return Ok(stats);
        }

        [HttpGet("games")]
        public async Task<IActionResult> GetAllGames()
        {
            var games = await adminService.GetAllGamesAsync();
            return Ok(games);
        }

        [HttpPost("games/{id}/moderate")]
        public async Task<IActionResult> ModerateGame(string id, [FromBody] ModerateGameRequest request)
        {
            string? adminId = GetUserId();

            if (adminId == null)
            {
                return Unauthorized();
            }

            var result = await adminService.ModerateGameAsync(id, request.Status, adminId);

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await adminService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPost("users/{id}/role")]
        public async Task<IActionResult> UpdateUserRole(string id, [FromBody] UpdateUserRoleRequest request)
        {
            string? adminId = GetUserId();

            if (adminId == null)
            {
                return Unauthorized();
            }

            var result = await adminService.UpdateUserRoleAsync(id, request.Role, adminId);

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

    public class ModerateGameRequest
    {
        public EscapeRoom.Infrastructure.Data.Enums.GameStatus Status { get; set; }
    }

    public class UpdateUserRoleRequest
    {
        public string Role { get; set; } = string.Empty;
    }
}
