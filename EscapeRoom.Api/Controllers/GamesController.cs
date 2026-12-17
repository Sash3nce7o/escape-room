using System.Security.Claims;
using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Services.Games;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscapeRoom.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly IGameService gameService;

        public GamesController(IGameService gameService)
        {
            this.gameService = gameService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPublished([FromQuery] string? search, [FromQuery] string? categoryId, [FromQuery] string? difficulty)
        {
            List<GameSummaryResponse> games = await gameService.GetPublishedGamesAsync(search, categoryId, difficulty);
            return Ok(games);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            string? userId = GetUserId();
            bool isAdmin = User.IsInRole("Admin");

            GameSummaryResponse? game = await gameService.GetGameAsync(id, userId ?? string.Empty, isAdmin);
            return game == null ? NotFound() : Ok(game);
        }

        [Authorize(Roles = "Author,Admin")]
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine()
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            List<GameSummaryResponse> games = await gameService.GetGamesByAuthorAsync(userId);
            return Ok(games);
        }

        [Authorize(Roles = "Author,Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GameRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            ServiceResult<GameSummaryResponse> result = await gameService.CreateGameAsync(request, userId);

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
        }

        [Authorize(Roles = "Author,Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] GameRequest request)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            ServiceResult<GameSummaryResponse> result = await gameService.UpdateGameAsync(id, request, userId, User.IsInRole("Admin"));

            if (!result.Succeeded)
            {
                return ToErrorResult(result.Errors);
            }

            return Ok(result.Data);
        }

        [Authorize(Roles = "Author,Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            string? userId = GetUserId();

            if (userId == null)
            {
                return Unauthorized();
            }

            ServiceResult<bool> result = await gameService.DeleteGameAsync(id, userId, User.IsInRole("Admin"));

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
            if (errors.Any(error => error.Contains("not found", StringComparison.OrdinalIgnoreCase)))
            {
                return NotFound(new { errors });
            }

            if (errors.Any(error => error.Contains("own games", StringComparison.OrdinalIgnoreCase)))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { errors });
            }

            return BadRequest(new { errors });
        }
    }
}
