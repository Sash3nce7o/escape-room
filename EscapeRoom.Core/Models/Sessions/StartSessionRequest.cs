using System.ComponentModel.DataAnnotations;

namespace EscapeRoom.Core.Models.Sessions
{
    public class StartSessionRequest
    {
        [Required]
        [MaxLength(450)]
        public string GameId { get; set; } = string.Empty;

        [MaxLength(450)]
        public string? TeamId { get; set; }
    }
}
