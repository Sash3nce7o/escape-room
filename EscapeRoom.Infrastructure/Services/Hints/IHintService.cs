using EscapeRoom.Core.Models.Common;

namespace EscapeRoom.Infrastructure.Services.Hints
{
    public interface IHintService
    {
        Task<List<HintResponse>> GetHintsForPuzzleAsync(string puzzleId, string userId, bool isAdmin);

        Task<ServiceResult<HintResponse>> CreateHintAsync(string puzzleId, HintRequest request, string userId, bool isAdmin);

        Task<ServiceResult<HintResponse>> UpdateHintAsync(string hintId, HintRequest request, string userId, bool isAdmin);

        Task<ServiceResult<bool>> DeleteHintAsync(string hintId, string userId, bool isAdmin);
    }
}
