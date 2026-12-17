using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Data.Models;
using EscapeRoom.Infrastructure.Services;
using EscapeRoom.Infrastructure.Services.AnswerCheckers;
using EscapeRoom.Infrastructure.Services.GameSessions;

namespace EscapeRoom.Tests.Helpers
{
    public sealed class GameSessionTestContext : IDisposable
    {
        public const string AuthorId = "author-1";
        public const string PlayerId = "player-1";
        public const string OtherUserId = "user-2";
        public const string GameId = "game-1";
        public const string DraftGameId = "game-draft";
        public const string EmptyGameId = "game-empty";
        public const string TeamId = "team-1";
        public const string Puzzle1Id = "puzzle-1";
        public const string Puzzle2Id = "puzzle-2";
        public const string Puzzle3Id = "puzzle-3";
        public const string Hint1Id = "hint-1";
        public const string Hint1ExtraId = "hint-1-extra";
        public const string Hint2Id = "hint-2";
        public const string Hint3Id = "hint-3";

        public GameSessionTestContext()
        {
            Database = new SqliteTestDatabase();
            Db = Database.CreateContext();
            TimeProvider = new FakeTimeProvider(new DateTimeOffset(2026, 12, 17, 12, 0, 0, TimeSpan.Zero));
            CheckerResolver = new AnswerCheckerResolver(new IAnswerChecker[]
            {
                new ExactMatchAnswerChecker(),
                new CaseInsensitiveAnswerChecker(),
                new NumericAnswerChecker(),
                new NormalizedTextAnswerChecker()
            });
            Service = new GameSessionService(Db, CheckerResolver, new ScoringService(), TimeProvider);
            Seed();
        }

        public SqliteTestDatabase Database { get; }

        public ApplicationDbContext Db { get; }

        public FakeTimeProvider TimeProvider { get; }

        public IAnswerCheckerResolver CheckerResolver { get; }

        public IGameSessionService Service { get; }

        public void Dispose()
        {
            Db.Dispose();
            Database.Dispose();
        }

        private void Seed()
        {
            User author = new() { Id = AuthorId, Email = "author@test.local", UserName = "author@test.local" };
            User player = new() { Id = PlayerId, Email = "player@test.local", UserName = "player@test.local" };
            User other = new() { Id = OtherUserId, Email = "other@test.local", UserName = "other@test.local" };
            Category category = new() { Id = "category-1", Name = "Mystery", Description = "Mystery games" };

            Game game = new()
            {
                Id = GameId,
                Title = "Test Game",
                Description = "Test game description",
                Difficulty = Difficulty.Easy,
                Status = GameStatus.Published,
                TimeLimitMinutes = 10,
                CategoryId = category.Id,
                AuthorId = author.Id
            };

            Puzzle puzzle1 = new()
            {
                Id = Puzzle1Id,
                GameId = game.Id,
                Title = "Puzzle One",
                Question = "What is 12 + 15?",
                AnswerHash = CheckerResolver.HashAnswer("27", AnswerCheckType.Numeric),
                CheckType = AnswerCheckType.Numeric,
                Points = 100,
                Order = 5
            };
            puzzle1.Hints.Add(new Hint { Id = Hint1Id, PuzzleId = puzzle1.Id, Text = "Add ten to fifteen then two", PenaltyPoints = 10, Order = 1 });
            puzzle1.Hints.Add(new Hint { Id = Hint1ExtraId, PuzzleId = puzzle1.Id, Text = "Subtract three from thirty", PenaltyPoints = 20, Order = 2 });
            game.Puzzles.Add(puzzle1);

            Puzzle puzzle2 = new()
            {
                Id = Puzzle2Id,
                GameId = game.Id,
                Title = "Puzzle Two",
                Question = "Who was in the library?",
                AnswerHash = CheckerResolver.HashAnswer("Mr. Black", AnswerCheckType.CaseInsensitive),
                CheckType = AnswerCheckType.CaseInsensitive,
                Points = 150,
                Order = 10
            };
            puzzle2.Hints.Add(new Hint { Id = Hint2Id, PuzzleId = puzzle2.Id, Text = "Check the note", PenaltyPoints = 15, Order = 1 });
            game.Puzzles.Add(puzzle2);

            Puzzle puzzle3 = new()
            {
                Id = Puzzle3Id,
                GameId = game.Id,
                Title = "Puzzle Three",
                Question = "Type the escape word",
                AnswerHash = CheckerResolver.HashAnswer("Escape!", AnswerCheckType.ExactMatch),
                CheckType = AnswerCheckType.ExactMatch,
                Points = 200,
                Order = 15
            };
            puzzle3.Hints.Add(new Hint { Id = Hint3Id, PuzzleId = puzzle3.Id, Text = "Run away", PenaltyPoints = 20, Order = 1 });
            game.Puzzles.Add(puzzle3);

            Game draftGame = new()
            {
                Id = DraftGameId,
                Title = "Draft Game",
                Description = "Draft game description",
                Status = GameStatus.Draft,
                TimeLimitMinutes = 10,
                CategoryId = category.Id,
                AuthorId = author.Id
            };
            draftGame.Puzzles.Add(new Puzzle
            {
                Id = "draft-puzzle",
                GameId = draftGame.Id,
                Title = "Draft Puzzle",
                Question = "Draft question",
                AnswerHash = CheckerResolver.HashAnswer("1", AnswerCheckType.Numeric),
                CheckType = AnswerCheckType.Numeric,
                Points = 10,
                Order = 1
            });

            Game emptyGame = new()
            {
                Id = EmptyGameId,
                Title = "Empty Game",
                Description = "Empty game description",
                Status = GameStatus.Published,
                TimeLimitMinutes = 10,
                CategoryId = category.Id,
                AuthorId = author.Id
            };

            Team team = new() { Id = TeamId, Name = "Test Team", JoinCode = "TESTTEAM" };
            TeamMember member = new() { Id = "team-member-1", TeamId = team.Id, UserId = player.Id };

            Db.Users.AddRange(author, player, other);
            Db.Categories.Add(category);
            Db.Games.AddRange(game, draftGame, emptyGame);
            Db.Teams.Add(team);
            Db.TeamMembers.Add(member);
            Db.SaveChanges();
            Db.ChangeTracker.Clear();
        }
    }
}
