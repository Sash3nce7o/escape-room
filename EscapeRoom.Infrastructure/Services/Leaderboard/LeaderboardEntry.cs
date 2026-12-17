namespace EscapeRoom.Infrastructure.Services.Leaderboard
{
    public class LeaderboardEntry
    {
        public string UserId { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int TotalScore { get; set; }

        public int GamesCompleted { get; set; }
    }
}
