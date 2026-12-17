using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Data.Models
{
    public class GameSession
    {
        public GameSession()
        {
            this.Id = Guid.NewGuid().ToString();
            this.StartedAt = DateTime.UtcNow;
        }

        [Key]
        public string Id { get; set; }

        [Required]
        public string GameId { get; set; } = string.Empty;
        [ForeignKey(nameof(GameId))]
        public virtual Game Game { get; set; } = null!;

        public string? PlayerId { get; set; }
        [ForeignKey(nameof(PlayerId))]
        public virtual User? Player { get; set; }

        public string? TeamId { get; set; }
        [ForeignKey(nameof(TeamId))]
        public virtual Team? Team { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? FinishedAt { get; set; }

        public SessionStatus Status { get; set; } = SessionStatus.Active;

        public int CurrentPuzzleOrder { get; set; } = 1;

        public virtual ICollection<PuzzleAttempt> Attempts { get; set; } = new List<PuzzleAttempt>();

        public virtual ICollection<HintUsage> HintUsages { get; set; } = new List<HintUsage>();

        public virtual GameResult? Result { get; set; }
    }
}
