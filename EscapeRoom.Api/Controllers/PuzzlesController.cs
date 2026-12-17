using System.Security.Claims;
using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Services.Puzzles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscapeRoom.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Author,Admin")]
    [Route("api/[controller]")]
    public class PuzzlesController : ControllerBase
    {
        private readonly IPuzzleService puzzleService;

        public PuzzlesController(IPuzzleService puzzleService)
        {
            this.puzzleService = puzzleService;
        }

        [HttpGet("game/{gameId}")]
        public async Task<IActionResult> GetForGame(string gameId)
        {
            string? userId = GetUserId();
            bool isAdmin = User.IsInRole("Admin");

            var puzzles = await puzzleService.GetPuzzlesForGameAsync(gameId, userId ?? string.Empty, isAdmin);
            return Ok(puzzles);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PuzzleRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await puzzleService.CreatePuzzleAsync(request.GameId, request, userId, User.IsInRole("Admin"));

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] PuzzleRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await puzzleService.UpdatePuzzleAsync(id, request, userId, User.IsInRole("Admin"));

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await puzzleService.DeletePuzzleAsync(id, userId, User.IsInRole("Admin"));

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

            if (errors.Any(e => e.Contains("own games", StringComparison.OrdinalIgnoreCase)))
            {
                return StatusCode(403, new { errors });
            }

            return BadRequest(new { errors });
        }
    }
}
