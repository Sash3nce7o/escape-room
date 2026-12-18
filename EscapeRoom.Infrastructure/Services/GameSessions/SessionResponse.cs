using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.GameSessions
{
    public class SessionResponse
    {
        public string Id { get; set; } = string.Empty;

        public string GameId { get; set; } = string.Empty;

        public string GameTitle { get; set; } = string.Empty;

        public string GameStory { get; set; } = string.Empty;

        public SessionStatus Status { get; set; }

        public int CurrentPuzzleOrder { get; set; }

        public int TotalPuzzles { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        public DateTime? ExpiresAt { get; set; }

        public SessionPuzzleResponse? CurrentPuzzle { get; set; }

        public int? Score { get; set; }

        public int? HintsUsed { get; set; }

        public int? CompletionTimeSeconds { get; set; }
    }
}
