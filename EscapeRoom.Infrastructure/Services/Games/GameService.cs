using System.Linq.Expressions;
using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EscapeRoom.Infrastructure.Services.Games
{
    public class GameService : IGameService
    {
        private static readonly Expression<Func<Game, GameSummaryResponse>> SummaryProjection = game => new GameSummaryResponse
        {
            Id = game.Id,
            Title = game.Title,
            Description = game.Description,
            Story = game.Story,
            CoverImageUrl = game.CoverImageUrl,
            Difficulty = game.Difficulty,
            Status = game.Status,
            TimeLimitMinutes = game.TimeLimitMinutes,
            CategoryId = game.CategoryId,
            CategoryName = game.Category.Name,
            AuthorId = game.AuthorId,
            AuthorName = game.Author.UserName ?? game.Author.Email ?? string.Empty,
            PuzzleCount = game.Puzzles.Count,
            CreatedAt = game.CreatedAt
        };

        private readonly ApplicationDbContext db;
        private readonly TimeProvider timeProvider;

        public GameService(ApplicationDbContext db, TimeProvider timeProvider)
        {
            this.db = db;
            this.timeProvider = timeProvider;
        }

        private DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;

        public async Task<List<GameSummaryResponse>> GetPublishedGamesAsync(string? search = null, string? categoryId = null, string? difficulty = null)
        {
            IQueryable<Game> query = db.Games
                .AsNoTracking()
                .Where(game => game.Status == GameStatus.Published);

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim().ToLowerInvariant();
                query = query.Where(game => game.Title.ToLower().Contains(term) || game.Description.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(categoryId))
            {
                query = query.Where(game => game.CategoryId == categoryId);
            }

            if (Enum.TryParse<Difficulty>(difficulty, true, out Difficulty difficultyValue))
            {
                query = query.Where(game => game.Difficulty == difficultyValue);
            }

            return await query
                .OrderByDescending(game => game.CreatedAt)
                .Select(SummaryProjection)
                .ToListAsync();
        }

        public async Task<GameSummaryResponse?> GetPublishedGameAsync(string gameId)
        {
            return await db.Games
                .AsNoTracking()
                .Where(game => game.Id == gameId && game.Status == GameStatus.Published)
                .Select(SummaryProjection)
                .FirstOrDefaultAsync();
        }

        public async Task<GameSummaryResponse?> GetGameAsync(string gameId, string userId, bool isAdmin)
        {
            return await db.Games
                .AsNoTracking()
                .Where(game => game.Id == gameId &&
                    (game.Status == GameStatus.Published || isAdmin || game.AuthorId == userId))
                .Select(SummaryProjection)
                .FirstOrDefaultAsync();
        }

        public async Task<List<GameSummaryResponse>> GetGamesByAuthorAsync(string authorId)
        {
            return await db.Games
                .AsNoTracking()
                .Where(game => game.AuthorId == authorId)
                .OrderByDescending(game => game.CreatedAt)
                .Select(SummaryProjection)
                .ToListAsync();
        }

        public async Task<ServiceResult<GameSummaryResponse>> CreateGameAsync(GameRequest request, string authorId)
        {
            string? validationError = ValidateRequest(request);

            if (validationError != null)
            {
                return ServiceResult<GameSummaryResponse>.Failure(validationError);
            }

            if (!await db.Categories.AnyAsync(category => category.Id == request.CategoryId))
            {
                return ServiceResult<GameSummaryResponse>.Failure("Category not found.");
            }

            if (!await db.Users.AnyAsync(user => user.Id == authorId))
            {
                return ServiceResult<GameSummaryResponse>.Failure("Author not found.");
            }

            Game game = new()
            {
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),
                Story = string.IsNullOrWhiteSpace(request.Story) ? null : request.Story.Trim(),
                CoverImageUrl = string.IsNullOrWhiteSpace(request.CoverImageUrl) ? null : request.CoverImageUrl.Trim(),
                Difficulty = request.Difficulty,
                Status = request.Status,
                TimeLimitMinutes = request.TimeLimitMinutes,
                CategoryId = request.CategoryId,
                AuthorId = authorId,
                CreatedAt = UtcNow
            };

            db.Games.Add(game);
            await db.SaveChangesAsync();

            GameSummaryResponse? summary = await FindSummaryAsync(game.Id);
            return ServiceResult<GameSummaryResponse>.Success(summary!);
        }

        public async Task<ServiceResult<GameSummaryResponse>> UpdateGameAsync(string gameId, GameRequest request, string userId, bool isAdmin)
        {
            Game? game = await db.Games.FirstOrDefaultAsync(game => game.Id == gameId);

            if (game == null)
            {
                return ServiceResult<GameSummaryResponse>.Failure("Game not found.");
            }

            if (!isAdmin && game.AuthorId != userId)
            {
                return ServiceResult<GameSummaryResponse>.Failure("You can only manage your own games.");
            }

            string? validationError = ValidateRequest(request);

            if (validationError != null)
            {
                return ServiceResult<GameSummaryResponse>.Failure(validationError);
            }

            if (!await db.Categories.AnyAsync(category => category.Id == request.CategoryId))
            {
                return ServiceResult<GameSummaryResponse>.Failure("Category not found.");
            }

            game.Title = request.Title.Trim();
            game.Description = request.Description.Trim();
            game.Story = string.IsNullOrWhiteSpace(request.Story) ? null : request.Story.Trim();
            game.CoverImageUrl = string.IsNullOrWhiteSpace(request.CoverImageUrl) ? null : request.CoverImageUrl.Trim();
            game.Difficulty = request.Difficulty;
            game.Status = request.Status;
            game.TimeLimitMinutes = request.TimeLimitMinutes;
            game.CategoryId = request.CategoryId;

            await db.SaveChangesAsync();

            GameSummaryResponse? summary = await FindSummaryAsync(game.Id);
            return ServiceResult<GameSummaryResponse>.Success(summary!);
        }

        public async Task<ServiceResult<bool>> DeleteGameAsync(string gameId, string userId, bool isAdmin)
        {
            Game? game = await db.Games.FirstOrDefaultAsync(game => game.Id == gameId);

            if (game == null)
            {
                return ServiceResult<bool>.Failure("Game not found.");
            }

            if (!isAdmin && game.AuthorId != userId)
            {
                return ServiceResult<bool>.Failure("You can only manage your own games.");
            }

            if (await db.GameSessions.AnyAsync(session => session.GameId == gameId))
            {
                return ServiceResult<bool>.Failure("Game cannot be deleted because it has sessions.");
            }

            db.Games.Remove(game);
            await db.SaveChangesAsync();

            return ServiceResult<bool>.Success(true);
        }

        private async Task<GameSummaryResponse?> FindSummaryAsync(string gameId)
        {
            return await db.Games
                .AsNoTracking()
                .Where(game => game.Id == gameId)
                .Select(SummaryProjection)
                .FirstOrDefaultAsync();
        }

        private static string? ValidateRequest(GameRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
            {
                return "Title is required.";
            }

            if (string.IsNullOrWhiteSpace(request.Description))
            {
                return "Description is required.";
            }

            if (!Enum.IsDefined(request.Difficulty))
            {
                return "Invalid difficulty.";
            }

            if (request.Status != GameStatus.Draft && request.Status != GameStatus.Published)
            {
                return "Status must be Draft or Published.";
            }

            if (request.TimeLimitMinutes < 1 || request.TimeLimitMinutes > 1440)
            {
                return "Time limit must be between 1 and 1440 minutes.";
            }

            return null;
        }
    }
}
