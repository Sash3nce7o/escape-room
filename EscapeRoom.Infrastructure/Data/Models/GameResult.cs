using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EscapeRoom.Infrastructure.Data.Models
{
    public class GameResult
    {
        public GameResult()
        {
            this.Id = Guid.NewGuid().ToString();
            this.FinishedAt = DateTime.UtcNow;
        }

        [Key]
        public string Id { get; set; }

        [Required]
        public string GameSessionId { get; set; } = string.Empty;
        [ForeignKey(nameof(GameSessionId))]
        public virtual GameSession GameSession { get; set; } = null!;

        public int Score { get; set; }

        public int HintsUsed { get; set; }

        public int CompletionTimeSeconds { get; set; }

        public DateTime FinishedAt { get; set; }
    }
}
