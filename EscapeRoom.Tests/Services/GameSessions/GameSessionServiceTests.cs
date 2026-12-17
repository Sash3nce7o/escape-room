using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Data.Models;
using EscapeRoom.Infrastructure.Services.GameSessions;
using EscapeRoom.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace EscapeRoom.Tests.Services.GameSessions
{
    public class GameSessionServiceTests
    {
        [Fact]
        public async Task StartSession_UnknownGame_Fails()
        {
            using GameSessionTestContext context = new();

            var result = await context.Service.StartSessionAsync("missing-game", GameSessionTestContext.PlayerId);

            Assert.False(result.Succeeded);
            Assert.Contains("Game not found.", result.Errors);
        }

        [Fact]
        public async Task StartSession_UnpublishedGame_Fails()
        {
            using GameSessionTestContext context = new();

            var result = await context.Service.StartSessionAsync(GameSessionTestContext.DraftGameId, GameSessionTestContext.PlayerId);

            Assert.False(result.Succeeded);
            Assert.Contains("Game is not available for play.", result.Errors);
        }

        [Fact]
        public async Task StartSession_GameWithoutPuzzles_Fails()
        {
            using GameSessionTestContext context = new();

            var result = await context.Service.StartSessionAsync(GameSessionTestContext.EmptyGameId, GameSessionTestContext.PlayerId);

            Assert.False(result.Succeeded);
            Assert.Contains("Game has no puzzles.", result.Errors);
        }

        [Fact]
        public async Task StartSession_Solo_SetsPlayerAndFirstPuzzle()
        {
            using GameSessionTestContext context = new();

            var result = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);

            Assert.True(result.Succeeded);
            SessionResponse session = result.Data!;
            Assert.Equal(GameSessionTestContext.GameId, session.GameId);
            Assert.Equal("Test Game", session.GameTitle);
            Assert.Equal(SessionStatus.Active, session.Status);
            Assert.Equal(5, session.CurrentPuzzleOrder);
            Assert.Equal(3, session.TotalPuzzles);
            Assert.Equal(context.TimeProvider.GetUtcNow().UtcDateTime, session.StartedAt);
            Assert.Equal(session.StartedAt.AddMinutes(10), session.ExpiresAt);
            Assert.Null(session.FinishedAt);
            Assert.Null(session.Score);
            Assert.Null(session.HintsUsed);
            Assert.Null(session.CompletionTimeSeconds);

            SessionPuzzleResponse puzzle = session.CurrentPuzzle!;
            Assert.Equal(GameSessionTestContext.Puzzle1Id, puzzle.Id);
            Assert.Equal("Puzzle One", puzzle.Title);
            Assert.Equal("What is 12 + 15?", puzzle.Question);
            Assert.Equal(100, puzzle.Points);
            Assert.Equal(5, puzzle.Order);
            Assert.Equal(2, puzzle.Hints.Count);
            Assert.Equal(GameSessionTestContext.Hint1Id, puzzle.Hints[0].Id);
            Assert.Equal(10, puzzle.Hints[0].PenaltyPoints);
            Assert.False(puzzle.Hints[0].IsUsed);
            Assert.Equal(GameSessionTestContext.Hint1ExtraId, puzzle.Hints[1].Id);
            Assert.Equal(20, puzzle.Hints[1].PenaltyPoints);

            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            GameSession stored = await verifyDb.GameSessions.SingleAsync(s => s.Id == session.Id);
            Assert.Equal(GameSessionTestContext.PlayerId, stored.PlayerId);
            Assert.Null(stored.TeamId);
            Assert.Equal(5, stored.CurrentPuzzleOrder);
        }

        [Fact]
        public async Task StartSession_TeamMember_StartsTeamSessionWithoutPlayer()
        {
            using GameSessionTestContext context = new();

            var result = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId, GameSessionTestContext.TeamId);

            Assert.True(result.Succeeded);

            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            GameSession stored = await verifyDb.GameSessions.SingleAsync(s => s.Id == result.Data!.Id);
            Assert.Equal(GameSessionTestContext.TeamId, stored.TeamId);
            Assert.Null(stored.PlayerId);
        }

        [Fact]
        public async Task StartSession_TeamNonMember_Fails()
        {
            using GameSessionTestContext context = new();

            var result = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.OtherUserId, GameSessionTestContext.TeamId);

            Assert.False(result.Succeeded);
            Assert.Contains("You are not a member of this team.", result.Errors);
        }

        [Fact]
        public async Task StartSession_UnknownTeam_Fails()
        {
            using GameSessionTestContext context = new();

            var result = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId, "missing-team");

            Assert.False(result.Succeeded);
            Assert.Contains("You are not a member of this team.", result.Errors);
        }

        [Fact]
        public async Task GetSession_UnknownOrForeignSession_Fails()
        {
            using GameSessionTestContext context = new();

            var unknown = await context.Service.GetSessionAsync("missing-session", GameSessionTestContext.PlayerId);
            Assert.False(unknown.Succeeded);
            Assert.Contains("Session not found.", unknown.Errors);

            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);
            var foreign = await context.Service.GetSessionAsync(start.Data!.Id, GameSessionTestContext.OtherUserId);
            Assert.False(foreign.Succeeded);
            Assert.Contains("Session not found.", foreign.Errors);
        }

        [Fact]
        public async Task GetSession_ReturnsCurrentState()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);

            var result = await context.Service.GetSessionAsync(start.Data!.Id, GameSessionTestContext.PlayerId);

            Assert.True(result.Succeeded);
            Assert.Equal(SessionStatus.Active, result.Data!.Status);
            Assert.Equal(5, result.Data.CurrentPuzzleOrder);
            Assert.Equal(GameSessionTestContext.Puzzle1Id, result.Data.CurrentPuzzle!.Id);
            Assert.Equal("What is 12 + 15?", result.Data.CurrentPuzzle.Question);
            Assert.Equal(3, result.Data.TotalPuzzles);
        }

        [Fact]
        public async Task GetSession_TeamMemberCanView_NonMemberCannot()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId, GameSessionTestContext.TeamId);

            var memberView = await context.Service.GetSessionAsync(start.Data!.Id, GameSessionTestContext.PlayerId);
            var nonMemberView = await context.Service.GetSessionAsync(start.Data.Id, GameSessionTestContext.AuthorId);

            Assert.True(memberView.Succeeded);
            Assert.False(nonMemberView.Succeeded);
        }

        [Fact]
        public async Task GetSession_AfterTimeLimit_MarksSessionExpired()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);
            context.TimeProvider.Advance(TimeSpan.FromMinutes(10) + TimeSpan.FromSeconds(1));

            var result = await context.Service.GetSessionAsync(start.Data!.Id, GameSessionTestContext.PlayerId);

            Assert.True(result.Succeeded);
            Assert.Equal(SessionStatus.Expired, result.Data!.Status);
            Assert.Null(result.Data.CurrentPuzzle);

            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            GameSession stored = await verifyDb.GameSessions.SingleAsync(s => s.Id == start.Data.Id);
            Assert.Equal(SessionStatus.Expired, stored.Status);
        }

        [Fact]
        public async Task RevealHint_UnknownHint_Fails()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);

            var result = await context.Service.RevealHintAsync(start.Data!.Id, "missing-hint", GameSessionTestContext.PlayerId);

            Assert.False(result.Succeeded);
            Assert.Contains("Hint not found.", result.Errors);
        }

        [Fact]
        public async Task RevealHint_HintOfFuturePuzzle_Fails()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);

            var result = await context.Service.RevealHintAsync(start.Data!.Id, GameSessionTestContext.Hint2Id, GameSessionTestContext.PlayerId);

            Assert.False(result.Succeeded);
            Assert.Contains("Hint does not belong to the current puzzle.", result.Errors);
        }

        [Fact]
        public async Task RevealHint_TracksUsageOnlyOnce()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);

            var first = await context.Service.RevealHintAsync(start.Data!.Id, GameSessionTestContext.Hint1Id, GameSessionTestContext.PlayerId);
            var second = await context.Service.RevealHintAsync(start.Data.Id, GameSessionTestContext.Hint1Id, GameSessionTestContext.PlayerId);

            Assert.True(first.Succeeded);
            Assert.Equal(GameSessionTestContext.Hint1Id, first.Data!.HintId);
            Assert.Equal(GameSessionTestContext.Puzzle1Id, first.Data.PuzzleId);
            Assert.Equal("Add ten to fifteen then two", first.Data.Text);
            Assert.Equal(10, first.Data.PenaltyPoints);
            Assert.False(first.Data.AlreadyUsed);

            Assert.True(second.Succeeded);
            Assert.True(second.Data!.AlreadyUsed);
            Assert.Equal(10, second.Data.PenaltyPoints);

            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            List<HintUsage> usages = await verifyDb.HintUsages.Where(u => u.GameSessionId == start.Data.Id).ToListAsync();
            HintUsage usage = Assert.Single(usages);
            Assert.Equal(GameSessionTestContext.Hint1Id, usage.HintId);
            Assert.Equal(context.TimeProvider.GetUtcNow().UtcDateTime, usage.UsedAt);
        }

        [Fact]
        public async Task RevealHint_ForeignOrUnknownSession_Fails()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);

            var foreign = await context.Service.RevealHintAsync(start.Data!.Id, GameSessionTestContext.Hint1Id, GameSessionTestContext.OtherUserId);
            var unknown = await context.Service.RevealHintAsync("missing-session", GameSessionTestContext.Hint1Id, GameSessionTestContext.PlayerId);

            Assert.False(foreign.Succeeded);
            Assert.Contains("Session not found.", foreign.Errors);
            Assert.False(unknown.Succeeded);
        }

        [Fact]
        public async Task RevealHint_ExpiredSession_Fails()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);
            context.TimeProvider.Advance(TimeSpan.FromMinutes(11));

            var result = await context.Service.RevealHintAsync(start.Data!.Id, GameSessionTestContext.Hint1Id, GameSessionTestContext.PlayerId);

            Assert.False(result.Succeeded);
            Assert.Contains("Session time has expired.", result.Errors);

            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            GameSession stored = await verifyDb.GameSessions.SingleAsync(s => s.Id == start.Data.Id);
            Assert.Equal(SessionStatus.Expired, stored.Status);
            Assert.Equal(0, await verifyDb.HintUsages.CountAsync());
        }

        [Fact]
        public async Task RevealHint_FinishedSession_Fails()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);
            string sessionId = start.Data!.Id;
            GameSession session = await context.Db.GameSessions.SingleAsync(s => s.Id == sessionId);
            session.Status = SessionStatus.Finished;
            session.FinishedAt = context.TimeProvider.GetUtcNow().UtcDateTime;
            await context.Db.SaveChangesAsync();

            var result = await context.Service.RevealHintAsync(sessionId, GameSessionTestContext.Hint1Id, GameSessionTestContext.PlayerId);

            Assert.False(result.Succeeded);
            Assert.Contains("Session is already finished.", result.Errors);
        }

        [Fact]
        public async Task SubmitAnswer_UnknownOrForeignSession_Fails()
        {
            using GameSessionTestContext context = new();

            var unknown = await context.Service.SubmitAnswerAsync("missing-session", GameSessionTestContext.PlayerId, "27");
            Assert.False(unknown.Succeeded);
            Assert.Contains("Session not found.", unknown.Errors);

            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);
            var foreign = await context.Service.SubmitAnswerAsync(start.Data!.Id, GameSessionTestContext.OtherUserId, "27");
            Assert.False(foreign.Succeeded);
            Assert.Contains("Session not found.", foreign.Errors);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task SubmitAnswer_EmptyAnswer_Fails(string answer)
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);

            var result = await context.Service.SubmitAnswerAsync(start.Data!.Id, GameSessionTestContext.PlayerId, answer);

            Assert.False(result.Succeeded);
            Assert.Contains("Answer is required.", result.Errors);
        }

        [Fact]
        public async Task SubmitAnswer_TooLongAnswer_FailsWithoutRecordingAttempt()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);

            var result = await context.Service.SubmitAnswerAsync(start.Data!.Id, GameSessionTestContext.PlayerId, new string('a', 501));

            Assert.False(result.Succeeded);
            Assert.Contains(result.Errors, error => error.Contains("at most 500"));
            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            Assert.Equal(0, await verifyDb.PuzzleAttempts.CountAsync());
        }

        [Fact]
        public async Task SubmitAnswer_WrongAnswer_RecordsAttemptAndKeepsOrder()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);

            var result = await context.Service.SubmitAnswerAsync(start.Data!.Id, GameSessionTestContext.PlayerId, " 999 ");

            Assert.True(result.Succeeded);
            AnswerResponse answer = result.Data!;
            Assert.False(answer.IsCorrect);
            Assert.False(answer.SessionCompleted);
            Assert.Equal(SessionStatus.Active, answer.Status);
            Assert.Equal(5, answer.CurrentPuzzleOrder);
            Assert.Null(answer.Score);
            Assert.Null(answer.HintsUsed);
            Assert.Null(answer.CompletionTimeSeconds);

            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            PuzzleAttempt attempt = await verifyDb.PuzzleAttempts.SingleAsync(a => a.GameSessionId == start.Data.Id);
            Assert.Equal(GameSessionTestContext.Puzzle1Id, attempt.PuzzleId);
            Assert.Equal("999", attempt.SubmittedAnswer);
            Assert.False(attempt.IsCorrect);

            var session = await context.Service.GetSessionAsync(start.Data.Id, GameSessionTestContext.PlayerId);
            Assert.Equal(GameSessionTestContext.Puzzle1Id, session.Data!.CurrentPuzzle!.Id);
        }

        [Fact]
        public async Task SubmitAnswer_CorrectSequence_CompletesGameWithHintPenalties()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);
            string sessionId = start.Data!.Id;
            await context.Service.RevealHintAsync(sessionId, GameSessionTestContext.Hint1Id, GameSessionTestContext.PlayerId);

            var first = await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.PlayerId, " 27 ");
            Assert.True(first.Succeeded);
            Assert.True(first.Data!.IsCorrect);
            Assert.False(first.Data.SessionCompleted);
            Assert.Equal(10, first.Data.CurrentPuzzleOrder);
            Assert.Equal(SessionStatus.Active, first.Data.Status);

            var second = await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.PlayerId, "mr. black");
            Assert.True(second.Succeeded);
            Assert.True(second.Data!.IsCorrect);
            Assert.False(second.Data.SessionCompleted);
            Assert.Equal(15, second.Data.CurrentPuzzleOrder);

            await context.Service.RevealHintAsync(sessionId, GameSessionTestContext.Hint3Id, GameSessionTestContext.PlayerId);
            context.TimeProvider.Advance(TimeSpan.FromSeconds(45));

            var third = await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.PlayerId, " Escape! ");
            Assert.True(third.Succeeded);
            Assert.True(third.Data!.IsCorrect);
            Assert.True(third.Data.SessionCompleted);
            Assert.Equal(SessionStatus.Finished, third.Data.Status);
            Assert.Equal(15, third.Data.CurrentPuzzleOrder);
            Assert.Equal(420, third.Data.Score);
            Assert.Equal(2, third.Data.HintsUsed);
            Assert.Equal(45, third.Data.CompletionTimeSeconds);

            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            GameSession storedSession = await verifyDb.GameSessions.SingleAsync(s => s.Id == sessionId);
            Assert.Equal(SessionStatus.Finished, storedSession.Status);
            Assert.Equal(context.TimeProvider.GetUtcNow().UtcDateTime, storedSession.FinishedAt);

            GameResult storedResult = await verifyDb.GameResults.SingleAsync(r => r.GameSessionId == sessionId);
            Assert.Equal(420, storedResult.Score);
            Assert.Equal(2, storedResult.HintsUsed);
            Assert.Equal(45, storedResult.CompletionTimeSeconds);
            Assert.Equal(context.TimeProvider.GetUtcNow().UtcDateTime, storedResult.FinishedAt);

            List<PuzzleAttempt> attempts = await verifyDb.PuzzleAttempts.Where(a => a.GameSessionId == sessionId).ToListAsync();
            Assert.Equal(3, attempts.Count);
            Assert.All(attempts, attempt => Assert.True(attempt.IsCorrect));
            Assert.Contains(attempts, attempt => attempt.PuzzleId == GameSessionTestContext.Puzzle1Id && attempt.SubmittedAnswer == "27");
            Assert.Contains(attempts, attempt => attempt.PuzzleId == GameSessionTestContext.Puzzle2Id && attempt.SubmittedAnswer == "mr. black");
            Assert.Contains(attempts, attempt => attempt.PuzzleId == GameSessionTestContext.Puzzle3Id && attempt.SubmittedAnswer == "Escape!");
        }

        [Fact]
        public async Task GetSession_AfterCompletion_ReturnsResultAndNoCurrentPuzzle()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);
            string sessionId = start.Data!.Id;
            await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.PlayerId, "27");
            await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.PlayerId, "Mr. Black");
            await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.PlayerId, "Escape!");

            var result = await context.Service.GetSessionAsync(sessionId, GameSessionTestContext.PlayerId);

            Assert.True(result.Succeeded);
            Assert.Equal(SessionStatus.Finished, result.Data!.Status);
            Assert.Equal(450, result.Data.Score);
            Assert.Equal(0, result.Data.HintsUsed);
            Assert.Equal(0, result.Data.CompletionTimeSeconds);
            Assert.Null(result.Data.CurrentPuzzle);
            Assert.NotNull(result.Data.FinishedAt);
        }

        [Fact]
        public async Task SubmitAnswer_AfterFinish_Fails()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);
            string sessionId = start.Data!.Id;
            await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.PlayerId, "27");
            await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.PlayerId, "Mr. Black");
            await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.PlayerId, "Escape!");

            var result = await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.PlayerId, "27");

            Assert.False(result.Succeeded);
            Assert.Contains("Session is already finished.", result.Errors);
        }

        [Fact]
        public async Task SubmitAnswer_ExpiredSession_FailsWithoutRecordingAttempt()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);
            context.TimeProvider.Advance(TimeSpan.FromMinutes(10) + TimeSpan.FromSeconds(1));

            var result = await context.Service.SubmitAnswerAsync(start.Data!.Id, GameSessionTestContext.PlayerId, "27");

            Assert.False(result.Succeeded);
            Assert.Contains("Session time has expired.", result.Errors);

            using ApplicationDbContext verifyDb = context.Database.CreateContext();
            GameSession stored = await verifyDb.GameSessions.SingleAsync(s => s.Id == start.Data.Id);
            Assert.Equal(SessionStatus.Expired, stored.Status);
            Assert.Equal(0, await verifyDb.PuzzleAttempts.CountAsync());
        }

        [Fact]
        public async Task SubmitAnswer_ExactlyAtTimeLimit_IsAccepted()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId);
            context.TimeProvider.Advance(TimeSpan.FromMinutes(10));

            var result = await context.Service.SubmitAnswerAsync(start.Data!.Id, GameSessionTestContext.PlayerId, "27");

            Assert.True(result.Succeeded);
            Assert.True(result.Data!.IsCorrect);
            Assert.Equal(SessionStatus.Active, result.Data.Status);
        }

        [Fact]
        public async Task TeamSession_OnlyMembersCanSubmit()
        {
            using GameSessionTestContext context = new();
            var start = await context.Service.StartSessionAsync(GameSessionTestContext.GameId, GameSessionTestContext.PlayerId, GameSessionTestContext.TeamId);
            string sessionId = start.Data!.Id;

            var nonMember = await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.OtherUserId, "27");
            var member = await context.Service.SubmitAnswerAsync(sessionId, GameSessionTestContext.PlayerId, "27");

            Assert.False(nonMember.Succeeded);
            Assert.Contains("Session not found.", nonMember.Errors);
            Assert.True(member.Succeeded);
            Assert.True(member.Data!.IsCorrect);
            Assert.Equal(10, member.Data.CurrentPuzzleOrder);
        }
    }
}
