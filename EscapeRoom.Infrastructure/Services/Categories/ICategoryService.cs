namespace EscapeRoom.Infrastructure.Services.Categories
{
    public interface ICategoryService
    {
        Task<List<CategoryResponse>> GetCategoriesAsync();
    }
}
