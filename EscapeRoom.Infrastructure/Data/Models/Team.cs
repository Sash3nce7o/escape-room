using System.ComponentModel.DataAnnotations;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Data.Models
{
    public class Team
    {
        public Team()
        {
            this.Id = Guid.NewGuid().ToString();
            this.CreatedAt = DateTime.UtcNow;
        }

        [Key]
        public string Id { get; set; }

        [Required]
        [MaxLength(TeamConstants.NameMaxLength)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(TeamConstants.JoinCodeMaxLength)]
        public string JoinCode { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public virtual ICollection<TeamMember> Members { get; set; } = new List<TeamMember>();

        public virtual ICollection<GameSession> Sessions { get; set; } = new List<GameSession>();
    }
}
