using System.ComponentModel.DataAnnotations;
using EscapeRoom.Infrastructure.Data.Enums;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Services.Games
{
    public class GameRequest
    {
        [Required]
        [MaxLength(GameConstants.TitleMaxLength)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(MaxDescriptionLength)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(MaxDescriptionLength)]
        public string? Story { get; set; }

        [MaxLength(GameConstants.CoverUrlMaxLength)]
        public string? CoverImageUrl { get; set; }

        [EnumDataType(typeof(Difficulty))]
        public Difficulty Difficulty { get; set; } = Difficulty.Easy;

        [EnumDataType(typeof(GameStatus))]
        public GameStatus Status { get; set; } = GameStatus.Draft;

        [Range(1, 1440)]
        public int TimeLimitMinutes { get; set; } = 15;

        [Required]
        public string CategoryId { get; set; } = string.Empty;
    }
}
