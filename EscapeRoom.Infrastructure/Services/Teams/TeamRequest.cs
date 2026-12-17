using System.ComponentModel.DataAnnotations;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Services.Teams
{
    public class TeamRequest
    {
        [Required]
        [MaxLength(TeamConstants.NameMaxLength)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(TeamConstants.JoinCodeMaxLength)]
        public string JoinCode { get; set; } = string.Empty;
    }
}
