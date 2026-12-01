using Microsoft.AspNetCore.Identity;

namespace EscapeRoom.Infrastructure.Data.Models
{
    public class User : IdentityUser
    {
        public virtual ICollection<TeamMember> TeamMemberships { get; set; } = new List<TeamMember>();

        public virtual ICollection<GameSession> Sessions { get; set; } = new List<GameSession>();
    }
}
