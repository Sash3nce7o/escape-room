using System.ComponentModel.DataAnnotations;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Services.Puzzles
{
    public class PuzzleRequest
    {
        [Required]
        public string GameId { get; set; } = string.Empty;

        [Required]
        [MaxLength(PuzzleConstants.TitleMaxLength)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(PuzzleConstants.QuestionMaxLength)]
        public string Question { get; set; } = string.Empty;

        [MaxLength(PuzzleConstants.AnswerHashMaxLength)]
        public string? Answer { get; set; }

        [EnumDataType(typeof(EscapeRoom.Infrastructure.Data.Enums.AnswerCheckType))]
        public EscapeRoom.Infrastructure.Data.Enums.AnswerCheckType CheckType { get; set; }

        [Range(1, 10000)]
        public int Points { get; set; } = 100;

        [Range(1, 1000)]
        public int Order { get; set; } = 1;
    }
}
