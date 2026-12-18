using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EscapeRoom.Infrastructure.Services.Admin
{
    public interface IAdminService
    {
        Task<AdminStatsDto> GetStatsAsync();

        Task<List<AdminGameDto>> GetAllGamesAsync();

        Task<ServiceResult<bool>> ModerateGameAsync(string gameId, GameStatus status, string adminId);

        Task<List<AdminUserDto>> GetAllUsersAsync();

        Task<ServiceResult<bool>> UpdateUserRoleAsync(string userId, string role, string adminId);
    }

    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext db;
        private readonly UserManager<User> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public AdminService(ApplicationDbContext db, UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.db = db;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        public async Task<AdminStatsDto> GetStatsAsync()
        {
            return new AdminStatsDto
            {
                TotalGames = await db.Games.CountAsync(),
                PublishedGames = await db.Games.CountAsync(g => g.Status == GameStatus.Published),
                TotalUsers = await db.Users.CountAsync(),
                TotalSessions = await db.GameSessions.CountAsync(),
                CompletedSessions = await db.GameSessions.CountAsync(s => s.Status == SessionStatus.Finished),
                OpenReports = await db.Reports.CountAsync(r => r.Status == ReportStatus.Open)
            };
        }

        public async Task<List<AdminGameDto>> GetAllGamesAsync()
        {
            return await db.Games
                .Include(g => g.Puzzles)
                .Select(g => new AdminGameDto
                {
                    Id = g.Id,
                    Title = g.Title,
                    Description = g.Description,
                    Story = g.Story,
                    Status = g.Status,
                    AuthorId = g.AuthorId,
                    AuthorEmail = g.Author.Email ?? string.Empty,
                    PuzzleCount = g.Puzzles.Count
                })
                .ToListAsync();
        }

        public async Task<ServiceResult<bool>> ModerateGameAsync(string gameId, GameStatus status, string adminId)
        {
            var game = await db.Games.FirstOrDefaultAsync(g => g.Id == gameId);

            if (game == null)
            {
                return ServiceResult<bool>.Failure("Game not found.");
            }

            game.Status = status;
            await db.SaveChangesAsync();

            return ServiceResult<bool>.Success(true);
        }

        public async Task<List<AdminUserDto>> GetAllUsersAsync()
        {
            var users = await db.Users.ToListAsync();
            var result = new List<AdminUserDto>();

            foreach (var user in users)
            {
                var roles = await userManager.GetRolesAsync(user);
                result.Add(new AdminUserDto
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    UserName = user.UserName ?? string.Empty,
                    Roles = roles.ToList()
                });
            }

            return result;
        }

        public async Task<ServiceResult<bool>> UpdateUserRoleAsync(string userId, string role, string adminId)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return ServiceResult<bool>.Failure("User not found.");
            }

            var currentRoles = await userManager.GetRolesAsync(user);

            if (currentRoles.Count > 0)
            {
                IdentityResult removeResult = await userManager.RemoveFromRolesAsync(user, currentRoles);

                if (!removeResult.Succeeded)
                {
                    return ServiceResult<bool>.Failure(removeResult.Errors.Select(e => e.Description).ToArray());
                }
            }

            if (!await roleManager.RoleExistsAsync(role))
            {
                return ServiceResult<bool>.Failure($"Role '{role}' does not exist.");
            }

            IdentityResult addResult = await userManager.AddToRoleAsync(user, role);

            if (!addResult.Succeeded)
            {
                return ServiceResult<bool>.Failure(addResult.Errors.Select(e => e.Description).ToArray());
            }

            return ServiceResult<bool>.Success(true);
        }
    }
}
