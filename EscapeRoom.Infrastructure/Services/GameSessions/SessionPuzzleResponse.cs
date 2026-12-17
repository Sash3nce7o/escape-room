namespace EscapeRoom.Infrastructure.Services.GameSessions
{
    public class SessionPuzzleResponse
    {
        public string Id { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Question { get; set; } = string.Empty;

        public int Points { get; set; }

        public int Order { get; set; }

        public List<PuzzleHintResponse> Hints { get; set; } = new();
    }
}
