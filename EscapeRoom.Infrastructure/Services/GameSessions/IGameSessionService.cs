using EscapeRoom.Core.Models.Common;

namespace EscapeRoom.Infrastructure.Services.GameSessions
{
    public interface IGameSessionService
    {
        Task<ServiceResult<SessionResponse>> StartSessionAsync(string gameId, string userId, string? teamId = null);

        Task<ServiceResult<SessionResponse>> GetSessionAsync(string sessionId, string userId);

        Task<ServiceResult<HintResponse>> RevealHintAsync(string sessionId, string hintId, string userId);

        Task<ServiceResult<AnswerResponse>> SubmitAnswerAsync(string sessionId, string userId, string submittedAnswer);
    }
}
