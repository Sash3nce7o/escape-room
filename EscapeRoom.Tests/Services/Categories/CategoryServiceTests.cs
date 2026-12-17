using EscapeRoom.Infrastructure.Services.Categories;
using EscapeRoom.Tests.Helpers;

namespace EscapeRoom.Tests.Services.Categories
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task GetCategories_ReturnsPublishedGameCount()
        {
            using GameSessionTestContext context = new();
            CategoryService service = new(context.Db);

            List<CategoryResponse> categories = await service.GetCategoriesAsync();

            CategoryResponse category = Assert.Single(categories);
            Assert.Equal("category-1", category.Id);
            Assert.Equal("Mystery", category.Name);
            Assert.Equal("Mystery games", category.Description);
            Assert.Equal(2, category.GameCount);
        }

        [Fact]
        public async Task GetCategories_OrdersByName()
        {
            using GameSessionTestContext context = new();
            context.Db.Categories.Add(new EscapeRoom.Infrastructure.Data.Models.Category
            {
                Id = "category-2",
                Name = "Action",
                Description = "Action games"
            });
            await context.Db.SaveChangesAsync();
            CategoryService service = new(context.Db);

            List<CategoryResponse> categories = await service.GetCategoriesAsync();

            Assert.Equal(2, categories.Count);
            Assert.Equal("Action", categories[0].Name);
            Assert.Equal(0, categories[0].GameCount);
            Assert.Equal("Mystery", categories[1].Name);
            Assert.Equal(2, categories[1].GameCount);
        }
    }
}
