using EscapeRoom.Infrastructure.Services.Hints;

namespace EscapeRoom.Infrastructure.Services.Puzzles
{
    public class PuzzleResponse
    {
        public string Id { get; set; } = string.Empty;

        public string GameId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Question { get; set; } = string.Empty;

        public EscapeRoom.Infrastructure.Data.Enums.AnswerCheckType CheckType { get; set; }

        public int Points { get; set; }

        public int Order { get; set; }

        public List<HintResponse> Hints { get; set; } = new();
    }
}
