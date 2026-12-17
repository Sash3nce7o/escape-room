using EscapeRoom.Core.Models.Common;

namespace EscapeRoom.Infrastructure.Services.Puzzles
{
    public interface IPuzzleService
    {
        Task<List<PuzzleResponse>> GetPuzzlesForGameAsync(string gameId, string userId, bool isAdmin);

        Task<ServiceResult<PuzzleResponse>> CreatePuzzleAsync(string gameId, PuzzleRequest request, string userId, bool isAdmin);

        Task<ServiceResult<PuzzleResponse>> UpdatePuzzleAsync(string puzzleId, PuzzleRequest request, string userId, bool isAdmin);

        Task<ServiceResult<bool>> DeletePuzzleAsync(string puzzleId, string userId, bool isAdmin);
    }
}
