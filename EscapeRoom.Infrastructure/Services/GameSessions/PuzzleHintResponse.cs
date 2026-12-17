using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.GameSessions
{
    public class PuzzleHintResponse
    {
        public string Id { get; set; } = string.Empty;

        public int Order { get; set; }

        public int PenaltyPoints { get; set; }

        public bool IsUsed { get; set; }
    }
}
