using System.ComponentModel.DataAnnotations;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Services.Hints
{
    public class HintRequest
    {
        [Required]
        public string PuzzleId { get; set; } = string.Empty;

        [Required]
        [MaxLength(HintConstants.TextMaxLength)]
        public string Text { get; set; } = string.Empty;

        [Range(0, 1000)]
        public int PenaltyPoints { get; set; } = 10;

        [Range(1, 1000)]
        public int Order { get; set; } = 1;
    }
}
