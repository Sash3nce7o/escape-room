namespace EscapeRoom.Infrastructure.Services.Categories
{
    public class CategoryResponse
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int GameCount { get; set; }
    }
}
