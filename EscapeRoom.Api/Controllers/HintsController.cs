using System.Security.Claims;
using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Services.Hints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscapeRoom.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Author,Admin")]
    [Route("api/[controller]")]
    public class HintsController : ControllerBase
    {
        private readonly IHintService hintService;

        public HintsController(IHintService hintService)
        {
            this.hintService = hintService;
        }

        [HttpGet("puzzle/{puzzleId}")]
        public async Task<IActionResult> GetForPuzzle(string puzzleId)
        {
            string? userId = GetUserId();
            bool isAdmin = User.IsInRole("Admin");

            var hints = await hintService.GetHintsForPuzzleAsync(puzzleId, userId ?? string.Empty, isAdmin);
            return Ok(hints);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] HintRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await hintService.CreateHintAsync(request.PuzzleId, request, userId, User.IsInRole("Admin"));

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] HintRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await hintService.UpdateHintAsync(id, request, userId, User.IsInRole("Admin"));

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

            var result = await hintService.DeleteHintAsync(id, userId, User.IsInRole("Admin"));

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
