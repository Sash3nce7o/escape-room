using System.Text.Json.Serialization;
using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Data.DTOs
{
    public class PuzzleSeedDTO
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("gameId")]
        public string GameId { get; set; } = string.Empty;

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;

        [JsonPropertyName("answer")]
        public string Answer { get; set; } = string.Empty;

        [JsonPropertyName("checkType")]
        public AnswerCheckType CheckType { get; set; }

        [JsonPropertyName("points")]
        public int Points { get; set; }

        [JsonPropertyName("order")]
        public int Order { get; set; }
    }
}
