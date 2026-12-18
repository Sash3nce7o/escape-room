using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.Admin
{
    public class AdminGameDto
    {
        public string Id { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? Story { get; set; }

        public GameStatus Status { get; set; }

        public string AuthorId { get; set; } = string.Empty;

        public string AuthorEmail { get; set; } = string.Empty;

        public int PuzzleCount { get; set; }
    }

    public class AdminUserDto
    {
        public string Id { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public List<string> Roles { get; set; } = new();
    }

    public class AdminStatsDto
    {
        public int TotalGames { get; set; }

        public int PublishedGames { get; set; }

        public int TotalUsers { get; set; }

        public int TotalSessions { get; set; }

        public int CompletedSessions { get; set; }

        public int OpenReports { get; set; }
    }
}
