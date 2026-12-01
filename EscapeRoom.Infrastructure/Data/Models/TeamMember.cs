using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EscapeRoom.Infrastructure.Data.Models
{
    public class TeamMember
    {
        public TeamMember()
        {
            this.Id = Guid.NewGuid().ToString();
            this.JoinedAt = DateTime.UtcNow;
        }

        [Key]
        public string Id { get; set; }

        [Required]
        public string TeamId { get; set; } = string.Empty;
        [ForeignKey(nameof(TeamId))]
        public virtual Team Team { get; set; } = null!;

        [Required]
        public string UserId { get; set; } = string.Empty;
        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; } = null!;

        public DateTime JoinedAt { get; set; }
    }
}
