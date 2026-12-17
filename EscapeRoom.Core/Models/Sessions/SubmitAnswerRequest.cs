using System.ComponentModel.DataAnnotations;

namespace EscapeRoom.Core.Models.Sessions
{
    public class SubmitAnswerRequest
    {
        [Required]
        [MaxLength(500)]
        public string Answer { get; set; } = string.Empty;
    }
}
