using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Data.Models;
using EscapeRoom.Infrastructure.Services.Games;
using EscapeRoom.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace EscapeRoom.Tests.Services.Games
{
    public class GameServiceTests
    {
        private static GameService CreateService(GameSessionTestContext context)
        {
            return new GameService(context.Db, context.TimeProvider);
        }

        private static GameRequest NewRequest(
            string title = "New Game",
            string description = "New game description",
            Difficulty difficulty = Difficulty.Medium,
            GameStatus status = GameStatus.Draft,
            int timeLimitMinutes = 20,
            string categoryId = "category-1",
            string? coverImageUrl = null)
        {
            return new GameRequest
            {
                Title = title,
                Description = description,
                CoverImageUrl = coverImageUrl,
                Difficulty = difficulty,
                Status = status,
                TimeLimitMinutes = timeLimitMinutes,
                CategoryId = categoryId
            };
        }

        [Fact]
        public async Task GetPublishedGames_ReturnsOnlyPublishedGames()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            List<GameSummaryResponse> games = await service.GetPublishedGamesAsync();

            Assert.Equal(2, games.Count);
            Assert.Contains(games, game => game.Id == GameSessionTestContext.GameId);
            Assert.Contains(games, game => game.Id == GameSessionTestContext.EmptyGameId);
            Assert.DoesNotContain(games, game => game.Id == GameSessionTestContext.DraftGameId);

            GameSummaryResponse summary = games.Single(game => game.Id == GameSessionTestContext.GameId);
            Assert.Equal("Test Game", summary.Title);
            Assert.Equal("Test game description", summary.Description);
            Assert.Equal(Difficulty.Easy, summary.Difficulty);
            Assert.Equal(GameStatus.Published, summary.Status);
            Assert.Equal(10, summary.TimeLimitMinutes);
            Assert.Equal("Mystery", summary.CategoryName);
            Assert.Equal("author@test.local", summary.AuthorName);
            Assert.Equal(3, summary.PuzzleCount);
        }

        [Fact]
        public async Task GetPublishedGames_SearchFiltersByTitleOrDescription()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            List<GameSummaryResponse> byTitle = await service.GetPublishedGamesAsync(search: "TEST GAME");
            List<GameSummaryResponse> byDescription = await service.GetPublishedGamesAsync(search: "description");
            List<GameSummaryResponse> noMatch = await service.GetPublishedGamesAsync(search: "nothing matches");

            GameSummaryResponse titleMatch = Assert.Single(byTitle);
            Assert.Equal(GameSessionTestContext.GameId, titleMatch.Id);
            Assert.Equal(2, byDescription.Count);
            Assert.Empty(noMatch);
        }

        [Fact]
        public async Task GetPublishedGames_CategoryFilter_Works()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            List<GameSummaryResponse> inCategory = await service.GetPublishedGamesAsync(categoryId: "category-1");
            List<GameSummaryResponse> missingCategory = await service.GetPublishedGamesAsync(categoryId: "missing-category");

            Assert.Equal(2, inCategory.Count);
            Assert.Empty(missingCategory);
        }

        [Fact]
        public async Task GetPublishedGame_ReturnsPublishedGameOrNull()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            GameSummaryResponse? published = await service.GetPublishedGameAsync(GameSessionTestContext.GameId);
            GameSummaryResponse? draft = await service.GetPublishedGameAsync(GameSessionTestContext.DraftGameId);
            GameSummaryResponse? missing = await service.GetPublishedGameAsync("missing-game");

            Assert.NotNull(published);
            Assert.Equal("Test Game", published!.Title);
            Assert.Equal(3, published.PuzzleCount);
            Assert.Null(draft);
            Assert.Null(missing);
        }

        [Fact]
        public async Task GetGamesByAuthor_ReturnsAllStatuses()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            List<GameSummaryResponse> authorGames = await service.GetGamesByAuthorAsync(GameSessionTestContext.AuthorId);
            List<GameSummaryResponse> otherGames = await service.GetGamesByAuthorAsync(GameSessionTestContext.PlayerId);

            Assert.Equal(3, authorGames.Count);
            Assert.Contains(authorGames, game => game.Id == GameSessionTestContext.DraftGameId && game.Status == GameStatus.Draft);
            Assert.Empty(otherGames);
        }

        [Fact]
        public async Task CreateGame_ValidRequest_PersistsAndReturnsSummary()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);
            GameRequest request = NewRequest(
                title: "  New Game  ",
                description: "  New description  ",
                difficulty: Difficulty.Hard,
                status: GameStatus.Draft,
                timeLimitMinutes: 25,
                coverImageUrl: "   ");

            ServiceResult<GameSummaryResponse> result = await service.CreateGameAsync(request, GameSessionTestContext.AuthorId);

            Assert.True(result.Succeeded);
            GameSummaryResponse summary = result.Data!;
            Assert.False(string.IsNullOrEmpty(summary.Id));
            Assert.Equal("New Game", summary.Title);
            Assert.Equal("New description", summary.Description);
            Assert.Null(summary.CoverImageUrl);
            Assert.Equal(Difficulty.Hard, summary.Difficulty);
            Assert.Equal(GameStatus.Draft, summary.Status);
            Assert.Equal(25, summary.TimeLimitMinutes);
            Assert.Equal("category-1", summary.CategoryId);
            Assert.Equal("Mystery", summary.CategoryName);
            Assert.Equal(GameSessionTestContext.AuthorId, summary.AuthorId);
            Assert.Equal("author@test.local", summary.AuthorName);
            Assert.Equal(0, summary.PuzzleCount);
            Assert.Equal(context.TimeProvider.GetUtcNow().UtcDateTime, summary.CreatedAt);

            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            Game stored = await verifyDb.Games.SingleAsync(game => game.Id == summary.Id);
            Assert.Equal("New Game", stored.Title);
            Assert.Equal(GameSessionTestContext.AuthorId, stored.AuthorId);
            Assert.Equal("category-1", stored.CategoryId);
        }

        [Fact]
        public async Task CreateGame_PublishedStatus_AppearsInCatalog()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<GameSummaryResponse> result = await service.CreateGameAsync(NewRequest(title: "Published New", status: GameStatus.Published), GameSessionTestContext.AuthorId);

            Assert.True(result.Succeeded);
            List<GameSummaryResponse> catalog = await service.GetPublishedGamesAsync();
            Assert.Contains(catalog, game => game.Id == result.Data!.Id && game.Title == "Published New");
        }

        [Fact]
        public async Task CreateGame_InvalidCategory_Fails()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<GameSummaryResponse> result = await service.CreateGameAsync(NewRequest(categoryId: "missing-category"), GameSessionTestContext.AuthorId);

            Assert.False(result.Succeeded);
            Assert.Contains("Category not found.", result.Errors);
        }

        [Fact]
        public async Task CreateGame_UnknownAuthor_Fails()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<GameSummaryResponse> result = await service.CreateGameAsync(NewRequest(), "missing-author");

            Assert.False(result.Succeeded);
            Assert.Contains("Author not found.", result.Errors);
        }

        [Fact]
        public async Task CreateGame_InvalidStatus_Fails()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<GameSummaryResponse> result = await service.CreateGameAsync(NewRequest(status: GameStatus.PendingReview), GameSessionTestContext.AuthorId);

            Assert.False(result.Succeeded);
            Assert.Contains("Status must be Draft or Published.", result.Errors);
        }

        [Fact]
        public async Task CreateGame_InvalidDifficulty_Fails()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<GameSummaryResponse> result = await service.CreateGameAsync(NewRequest(difficulty: (Difficulty)99), GameSessionTestContext.AuthorId);

            Assert.False(result.Succeeded);
            Assert.Contains("Invalid difficulty.", result.Errors);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        [InlineData(1441)]
        public async Task CreateGame_InvalidTimeLimit_Fails(int timeLimitMinutes)
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<GameSummaryResponse> result = await service.CreateGameAsync(NewRequest(timeLimitMinutes: timeLimitMinutes), GameSessionTestContext.AuthorId);

            Assert.False(result.Succeeded);
            Assert.Contains("Time limit must be between 1 and 1440 minutes.", result.Errors);
        }

        [Fact]
        public async Task CreateGame_MissingTitleOrDescription_Fails()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<GameSummaryResponse> noTitle = await service.CreateGameAsync(NewRequest(title: "   "), GameSessionTestContext.AuthorId);
            ServiceResult<GameSummaryResponse> noDescription = await service.CreateGameAsync(NewRequest(description: "   "), GameSessionTestContext.AuthorId);

            Assert.False(noTitle.Succeeded);
            Assert.Contains("Title is required.", noTitle.Errors);
            Assert.False(noDescription.Succeeded);
            Assert.Contains("Description is required.", noDescription.Errors);
        }

        [Fact]
        public async Task UpdateGame_OwnerUpdatesFields()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);
            GameRequest request = NewRequest(
                title: "Updated Title",
                description: "Updated description",
                difficulty: Difficulty.Medium,
                status: GameStatus.Published,
                timeLimitMinutes: 30,
                coverImageUrl: "https://example.com/cover.jpg");

            ServiceResult<GameSummaryResponse> result = await service.UpdateGameAsync(GameSessionTestContext.GameId, request, GameSessionTestContext.AuthorId, false);

            Assert.True(result.Succeeded);
            Assert.Equal("Updated Title", result.Data!.Title);
            Assert.Equal("Updated description", result.Data.Description);
            Assert.Equal("https://example.com/cover.jpg", result.Data.CoverImageUrl);
            Assert.Equal(Difficulty.Medium, result.Data.Difficulty);
            Assert.Equal(GameStatus.Published, result.Data.Status);
            Assert.Equal(30, result.Data.TimeLimitMinutes);

            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            Game stored = await verifyDb.Games.SingleAsync(game => game.Id == GameSessionTestContext.GameId);
            Assert.Equal("Updated Title", stored.Title);
            Assert.Equal(30, stored.TimeLimitMinutes);
        }

        [Fact]
        public async Task UpdateGame_NonOwner_Fails()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<GameSummaryResponse> result = await service.UpdateGameAsync(GameSessionTestContext.GameId, NewRequest(title: "Hijacked"), GameSessionTestContext.PlayerId, false);

            Assert.False(result.Succeeded);
            Assert.Contains("You can only manage your own games.", result.Errors);
        }

        [Fact]
        public async Task UpdateGame_AdminCanUpdateAnyGame()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<GameSummaryResponse> result = await service.UpdateGameAsync(GameSessionTestContext.GameId, NewRequest(title: "Admin Edit"), GameSessionTestContext.OtherUserId, true);

            Assert.True(result.Succeeded);
            Assert.Equal("Admin Edit", result.Data!.Title);
        }

        [Fact]
        public async Task UpdateGame_UnknownGame_Fails()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<GameSummaryResponse> result = await service.UpdateGameAsync("missing-game", NewRequest(), GameSessionTestContext.AuthorId, false);

            Assert.False(result.Succeeded);
            Assert.Contains("Game not found.", result.Errors);
        }

        [Fact]
        public async Task UpdateGame_InvalidCategoryOrStatus_Fails()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<GameSummaryResponse> invalidCategory = await service.UpdateGameAsync(GameSessionTestContext.GameId, NewRequest(categoryId: "missing-category"), GameSessionTestContext.AuthorId, false);
            ServiceResult<GameSummaryResponse> invalidStatus = await service.UpdateGameAsync(GameSessionTestContext.GameId, NewRequest(status: GameStatus.Rejected), GameSessionTestContext.AuthorId, false);

            Assert.False(invalidCategory.Succeeded);
            Assert.Contains("Category not found.", invalidCategory.Errors);
            Assert.False(invalidStatus.Succeeded);
            Assert.Contains("Status must be Draft or Published.", invalidStatus.Errors);
        }

        [Fact]
        public async Task DeleteGame_OwnerDeletesGameWithoutSessions()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<bool> result = await service.DeleteGameAsync(GameSessionTestContext.EmptyGameId, GameSessionTestContext.AuthorId, false);

            Assert.True(result.Succeeded);
            Assert.True(result.Data);
            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            Assert.False(await verifyDb.Games.AnyAsync(game => game.Id == GameSessionTestContext.EmptyGameId));
        }

        [Fact]
        public async Task DeleteGame_NonOwner_Fails()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<bool> result = await service.DeleteGameAsync(GameSessionTestContext.EmptyGameId, GameSessionTestContext.PlayerId, false);

            Assert.False(result.Succeeded);
            Assert.Contains("You can only manage your own games.", result.Errors);
        }

        [Fact]
        public async Task DeleteGame_AdminCanDeleteAnyGame()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<bool> result = await service.DeleteGameAsync(GameSessionTestContext.EmptyGameId, GameSessionTestContext.OtherUserId, true);

            Assert.True(result.Succeeded);
            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            Assert.False(await verifyDb.Games.AnyAsync(game => game.Id == GameSessionTestContext.EmptyGameId));
        }

        [Fact]
        public async Task DeleteGame_UnknownGame_Fails()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);

            ServiceResult<bool> result = await service.DeleteGameAsync("missing-game", GameSessionTestContext.AuthorId, false);

            Assert.False(result.Succeeded);
            Assert.Contains("Game not found.", result.Errors);
        }

        [Fact]
        public async Task DeleteGame_WithSessions_Fails()
        {
            using GameSessionTestContext context = new();
            GameService service = CreateService(context);
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);
            Assert.True(start.Succeeded);

            ServiceResult<bool> result = await service.DeleteGameAsync(GameSessionTestContext.GameId, GameSessionTestContext.AuthorId, false);

            Assert.False(result.Succeeded);
            Assert.Contains("Game cannot be deleted because it has sessions.", result.Errors);
            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            Assert.True(await verifyDb.Games.AnyAsync(game => game.Id == GameSessionTestContext.GameId));
        }
    }
}
