using EscapeRoom.Infrastructure.Services.Leaderboard;
using Microsoft.AspNetCore.Mvc;

namespace EscapeRoom.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaderboardController : ControllerBase
    {
        private readonly ILeaderboardService leaderboardService;

        public LeaderboardController(ILeaderboardService leaderboardService)
        {
            this.leaderboardService = leaderboardService;
        }

        [HttpGet("global")]
        public async Task<IActionResult> GetGlobal()
        {
            var entries = await leaderboardService.GetGlobalLeaderboardAsync();
            return Ok(entries);
        }

        [HttpGet("game/{gameId}")]
        public async Task<IActionResult> GetGame(string gameId)
        {
            var entries = await leaderboardService.GetGameLeaderboardAsync(gameId);
            return Ok(entries);
        }
    }
}
