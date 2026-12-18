using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.Games
{
    public class GameSummaryResponse
    {
        public string Id { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? Story { get; set; }

        public string? CoverImageUrl { get; set; }

        public Difficulty Difficulty { get; set; }

        public GameStatus Status { get; set; }

        public int TimeLimitMinutes { get; set; }

        public string CategoryId { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string AuthorId { get; set; } = string.Empty;

        public string AuthorName { get; set; } = string.Empty;

        public int PuzzleCount { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
