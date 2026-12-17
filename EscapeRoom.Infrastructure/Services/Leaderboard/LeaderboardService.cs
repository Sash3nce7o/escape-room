using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EscapeRoom.Infrastructure.Services.Leaderboard
{
    public interface ILeaderboardService
    {
        Task<List<LeaderboardEntry>> GetGlobalLeaderboardAsync();

        Task<List<LeaderboardEntry>> GetGameLeaderboardAsync(string gameId);
    }

    public class LeaderboardService : ILeaderboardService
    {
        private readonly ApplicationDbContext db;

        public LeaderboardService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public async Task<List<LeaderboardEntry>> GetGlobalLeaderboardAsync()
        {
            return await db.GameResults
                .Include(r => r.GameSession).ThenInclude(s => s.Player)
                .Where(r => r.GameSession.PlayerId != null)
                .GroupBy(r => r.GameSession.PlayerId)
                .Select(g => new LeaderboardEntry
                {
                    UserId = g.Key!,
                    UserName = g.First().GameSession.Player!.UserName ?? g.First().GameSession.Player!.Email ?? string.Empty,
                    Email = g.First().GameSession.Player!.Email ?? string.Empty,
                    TotalScore = g.Sum(r => r.Score),
                    GamesCompleted = g.Count()
                })
                .OrderByDescending(e => e.TotalScore)
                .ThenByDescending(e => e.GamesCompleted)
                .ToListAsync();
        }

        public async Task<List<LeaderboardEntry>> GetGameLeaderboardAsync(string gameId)
        {
            return await db.GameResults
                .Include(r => r.GameSession).ThenInclude(s => s.Player)
                .Where(r => r.GameSession.GameId == gameId && r.GameSession.PlayerId != null)
                .GroupBy(r => r.GameSession.PlayerId)
                .Select(g => new LeaderboardEntry
                {
                    UserId = g.Key!,
                    UserName = g.First().GameSession.Player!.UserName ?? g.First().GameSession.Player!.Email ?? string.Empty,
                    Email = g.First().GameSession.Player!.Email ?? string.Empty,
                    TotalScore = g.Sum(r => r.Score),
                    GamesCompleted = g.Count()
                })
                .OrderByDescending(e => e.TotalScore)
                .ThenByDescending(e => e.GamesCompleted)
                .ToListAsync();
        }
    }
}
