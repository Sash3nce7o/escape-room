using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Data.Models
{
    public class Hint
    {
        public Hint()
        {
            this.Id = Guid.NewGuid().ToString();
        }

        [Key]
        public string Id { get; set; }

        [Required]
        public string PuzzleId { get; set; } = string.Empty;
        [ForeignKey(nameof(PuzzleId))]
        public virtual Puzzle Puzzle { get; set; } = null!;

        [Required]
        [MaxLength(HintConstants.TextMaxLength)]
        public string Text { get; set; } = string.Empty;

        public int PenaltyPoints { get; set; } = 10;

        public int Order { get; set; }

        public virtual ICollection<HintUsage> HintUsages { get; set; } = new List<HintUsage>();
    }
}
