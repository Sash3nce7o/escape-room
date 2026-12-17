namespace EscapeRoom.Infrastructure.Services.GameSessions
{
    public class HintResponse
    {
        public string HintId { get; set; } = string.Empty;

        public string PuzzleId { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public int PenaltyPoints { get; set; }

        public bool AlreadyUsed { get; set; }
    }
}
