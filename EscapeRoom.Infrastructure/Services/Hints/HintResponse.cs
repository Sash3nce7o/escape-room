namespace EscapeRoom.Infrastructure.Services.Hints
{
    public class HintResponse
    {
        public string Id { get; set; } = string.Empty;

        public string PuzzleId { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public int PenaltyPoints { get; set; }

        public int Order { get; set; }
    }
}
