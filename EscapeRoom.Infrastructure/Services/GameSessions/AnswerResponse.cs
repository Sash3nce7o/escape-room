using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.GameSessions
{
    public class AnswerResponse
    {
        public string SessionId { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }

        public bool SessionCompleted { get; set; }

        public SessionStatus Status { get; set; }

        public int CurrentPuzzleOrder { get; set; }

        public int? Score { get; set; }

        public int? HintsUsed { get; set; }

        public int? CompletionTimeSeconds { get; set; }
    }
}
