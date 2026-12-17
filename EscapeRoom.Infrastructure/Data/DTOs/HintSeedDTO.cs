using System.Text.Json.Serialization;

namespace EscapeRoom.Infrastructure.Data.DTOs
{
    public class HintSeedDTO
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("puzzleId")]
        public string PuzzleId { get; set; } = string.Empty;

        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;

        [JsonPropertyName("penaltyPoints")]
        public int PenaltyPoints { get; set; }

        [JsonPropertyName("order")]
        public int Order { get; set; }
    }
}
