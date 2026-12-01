using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Data.Models
{
    public class PuzzleAttempt
    {
        public PuzzleAttempt()
        {
            this.Id = Guid.NewGuid().ToString();
            this.AttemptedAt = DateTime.UtcNow;
        }

        [Key]
        public string Id { get; set; }

        [Required]
        public string GameSessionId { get; set; } = string.Empty;
        [ForeignKey(nameof(GameSessionId))]
        public virtual GameSession GameSession { get; set; } = null!;

        [Required]
        public string PuzzleId { get; set; } = string.Empty;
        [ForeignKey(nameof(PuzzleId))]
        public virtual Puzzle Puzzle { get; set; } = null!;

        [Required]
        [MaxLength(PuzzleAttemptConstants.SubmittedAnswerMaxLength)]
        public string SubmittedAnswer { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }

        public DateTime AttemptedAt { get; set; }
    }
}
