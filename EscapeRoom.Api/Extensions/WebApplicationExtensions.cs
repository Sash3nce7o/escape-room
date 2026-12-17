using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.DTOs;
using EscapeRoom.Infrastructure.Data.Models;
using EscapeRoom.Infrastructure.Data.Seed;
using Microsoft.AspNetCore.Identity;

namespace EscapeRoom.Api.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task SeedDatabaseAsync(this WebApplication application)
        {
            using IServiceScope scope = application.Services.CreateScope();
            IServiceProvider services = scope.ServiceProvider;

            ApplicationDbContext db = services.GetRequiredService<ApplicationDbContext>();
            UserManager<User> userManager = services.GetRequiredService<UserManager<User>>();
            RoleManager<IdentityRole> roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (string roleName in SeedDataProvider.GetRoles())
            {
                if (await roleManager.FindByNameAsync(roleName) == null)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            foreach (UserSeedDTO dto in SeedDataProvider.GetUsers())
            {
                User? user = await userManager.FindByEmailAsync(dto.Email);

                if (user == null)
                {
                    user = new User
                    {
                        Id = dto.Id,
                        Email = dto.Email,
                        UserName = dto.Email,
                        EmailConfirmed = true
                    };

                    IdentityResult result = await userManager.CreateAsync(user, dto.Password);

                    if (!result.Succeeded)
                    {
                        continue;
                    }
                }

                if (!await userManager.IsInRoleAsync(user, dto.Role))
                {
                    await userManager.AddToRoleAsync(user, dto.Role);
                }
            }

            foreach (CategorySeedDTO dto in SeedDataProvider.GetCategories())
            {
                if (!db.Categories.Any(c => c.Id == dto.Id))
                {
                    db.Categories.Add(new Category
                    {
                        Id = dto.Id,
                        Name = dto.Name,
                        Description = dto.Description
                    });
                }
            }

            await db.SaveChangesAsync();

            foreach (GameSeedDTO dto in SeedDataProvider.GetGames())
            {
                if (!db.Games.Any(g => g.Id == dto.Id))
                {
                    db.Games.Add(new Game
                    {
                        Id = dto.Id,
                        Title = dto.Title,
                        Description = dto.Description,
                        CoverImageUrl = dto.CoverImageUrl,
                        Difficulty = dto.Difficulty,
                        Status = dto.Status,
                        TimeLimitMinutes = dto.TimeLimitMinutes,
                        CategoryId = dto.CategoryId,
                        AuthorId = dto.AuthorId,
                        CreatedAt = dto.CreatedAt
                    });
                }
            }

            await db.SaveChangesAsync();

            foreach (PuzzleSeedDTO dto in SeedDataProvider.GetPuzzles())
            {
                if (!db.Puzzles.Any(p => p.Id == dto.Id))
                {
                    db.Puzzles.Add(new Puzzle
                    {
                        Id = dto.Id,
                        GameId = dto.GameId,
                        Title = dto.Title,
                        Question = dto.Question,
                        AnswerHash = SeedDataProvider.HashAnswer(dto.Answer, dto.CheckType),
                        CheckType = dto.CheckType,
                        Points = dto.Points,
                        Order = dto.Order
                    });
                }
            }

            await db.SaveChangesAsync();

            foreach (HintSeedDTO dto in SeedDataProvider.GetHints())
            {
                if (!db.Hints.Any(h => h.Id == dto.Id))
                {
                    db.Hints.Add(new Hint
                    {
                        Id = dto.Id,
                        PuzzleId = dto.PuzzleId,
                        Text = dto.Text,
                        PenaltyPoints = dto.PenaltyPoints,
                        Order = dto.Order
                    });
                }
            }

            await db.SaveChangesAsync();
        }
    }
}
