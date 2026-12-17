using EscapeRoom.Core.Models.Common;

namespace EscapeRoom.Infrastructure.Services.Games
{
    public interface IGameService
    {
        Task<List<GameSummaryResponse>> GetPublishedGamesAsync(string? search = null, string? categoryId = null, string? difficulty = null);

        Task<GameSummaryResponse?> GetPublishedGameAsync(string gameId);

        Task<GameSummaryResponse?> GetGameAsync(string gameId, string userId, bool isAdmin);

        Task<List<GameSummaryResponse>> GetGamesByAuthorAsync(string authorId);

        Task<ServiceResult<GameSummaryResponse>> CreateGameAsync(GameRequest request, string authorId);

        Task<ServiceResult<GameSummaryResponse>> UpdateGameAsync(string gameId, GameRequest request, string userId, bool isAdmin);

        Task<ServiceResult<bool>> DeleteGameAsync(string gameId, string userId, bool isAdmin);
    }
}
