using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace EscapeRoom.Infrastructure.Services.Categories
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext db;

        public CategoryService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public async Task<List<CategoryResponse>> GetCategoriesAsync()
        {
            return await db.Categories
                .AsNoTracking()
                .OrderBy(category => category.Name)
                .Select(category => new CategoryResponse
                {
                    Id = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                    GameCount = category.Games.Count(game => game.Status == GameStatus.Published)
                })
                .ToListAsync();
        }
    }
}
