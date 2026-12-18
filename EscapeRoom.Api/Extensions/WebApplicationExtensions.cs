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
                Game? game = await db.Games.FindAsync(dto.Id);

                if (game == null)
                {
                    db.Games.Add(new Game
                    {
                        Id = dto.Id,
                        Title = dto.Title,
                        Description = dto.Description,
                        Story = dto.Story,
                        CoverImageUrl = dto.CoverImageUrl,
                        Difficulty = dto.Difficulty,
                        Status = dto.Status,
                        TimeLimitMinutes = dto.TimeLimitMinutes,
                        CategoryId = dto.CategoryId,
                        AuthorId = dto.AuthorId,
                        CreatedAt = dto.CreatedAt
                    });
                }
                else
                {
                    // Keep the story of seeded games in sync with games.json.
                    game.Story = dto.Story;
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
                Hint? hint = await db.Hints.FindAsync(dto.Id);

                if (hint == null)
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
                else
                {
                    // Keep seeded hint text in sync so hints point back to the story.
                    hint.Text = dto.Text;
                    hint.PenaltyPoints = dto.PenaltyPoints;
                    hint.Order = dto.Order;
                }
            }

            await db.SaveChangesAsync();
        }
    }
}
