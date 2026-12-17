using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EscapeRoom.Infrastructure.Data.Models
{
    public class HintUsage
    {
        public HintUsage()
        {
            this.Id = Guid.NewGuid().ToString();
            this.UsedAt = DateTime.UtcNow;
        }

        [Key]
        public string Id { get; set; }

        [Required]
        public string GameSessionId { get; set; } = string.Empty;
        [ForeignKey(nameof(GameSessionId))]
        public virtual GameSession GameSession { get; set; } = null!;

        [Required]
        public string HintId { get; set; } = string.Empty;
        [ForeignKey(nameof(HintId))]
        public virtual Hint Hint { get; set; } = null!;

        public DateTime UsedAt { get; set; }
    }
}
