using EscapeRoom.Core.Contracts;
using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Data.Models;
using EscapeRoom.Infrastructure.Services.AnswerCheckers;
using Microsoft.EntityFrameworkCore;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Services.GameSessions
{
    public class GameSessionService : IGameSessionService
    {
        private readonly ApplicationDbContext db;
        private readonly IAnswerCheckerResolver answerCheckerResolver;
        private readonly IScoringService scoringService;
        private readonly TimeProvider timeProvider;

        public GameSessionService(ApplicationDbContext db, IAnswerCheckerResolver answerCheckerResolver, IScoringService scoringService, TimeProvider timeProvider)
        {
            this.db = db;
            this.answerCheckerResolver = answerCheckerResolver;
            this.scoringService = scoringService;
            this.timeProvider = timeProvider;
        }

        private DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;

        public async Task<ServiceResult<SessionResponse>> StartSessionAsync(string gameId, string userId, string? teamId = null)
        {
            Game? game = await db.Games
                .Include(g => g.Puzzles)
                .ThenInclude(p => p.Hints)
                .FirstOrDefaultAsync(g => g.Id == gameId);

            if (game == null)
            {
                return ServiceResult<SessionResponse>.Failure("Game not found.");
            }

            if (game.Status != GameStatus.Published)
            {
                return ServiceResult<SessionResponse>.Failure("Game is not available for play.");
            }

            if (game.Puzzles.Count == 0)
            {
                return ServiceResult<SessionResponse>.Failure("Game has no puzzles.");
            }

            if (teamId != null)
            {
                bool isMember = await db.TeamMembers.AnyAsync(tm => tm.TeamId == teamId && tm.UserId == userId);

                if (!isMember)
                {
                    return ServiceResult<SessionResponse>.Failure("You are not a member of this team.");
                }
            }

            GameSession session = new()
            {
                GameId = game.Id,
                PlayerId = teamId == null ? userId : null,
                TeamId = teamId,
                StartedAt = UtcNow,
                Status = SessionStatus.Active,
                CurrentPuzzleOrder = game.Puzzles.Min(p => p.Order)
            };

            db.GameSessions.Add(session);
            await db.SaveChangesAsync();

            return ServiceResult<SessionResponse>.Success(BuildSessionResponse(session, game, new List<string>()));
        }

        public async Task<ServiceResult<SessionResponse>> GetSessionAsync(string sessionId, string userId)
        {
            GameSession? session = await LoadSessionAsync(sessionId);

            if (session == null || !await CanAccessSessionAsync(session, userId))
            {
                return ServiceResult<SessionResponse>.Failure("Session not found.");
            }

            await ExpireIfNeededAsync(session);

            List<string> usedHintIds = await db.HintUsages
                .Where(hu => hu.GameSessionId == session.Id)
                .Select(hu => hu.HintId)
                .ToListAsync();

            return ServiceResult<SessionResponse>.Success(BuildSessionResponse(session, session.Game, usedHintIds));
        }

        public async Task<ServiceResult<HintResponse>> RevealHintAsync(string sessionId, string hintId, string userId)
        {
            GameSession? session = await LoadSessionAsync(sessionId);

            if (session == null || !await CanAccessSessionAsync(session, userId))
            {
                return ServiceResult<HintResponse>.Failure("Session not found.");
            }

            if (session.Status == SessionStatus.Finished)
            {
                return ServiceResult<HintResponse>.Failure("Session is already finished.");
            }

            if (await ExpireIfNeededAsync(session) || session.Status != SessionStatus.Active)
            {
                return ServiceResult<HintResponse>.Failure("Session time has expired.");
            }

            Puzzle? currentPuzzle = session.Game.Puzzles.FirstOrDefault(p => p.Order == session.CurrentPuzzleOrder);

            if (currentPuzzle == null)
            {
                return ServiceResult<HintResponse>.Failure("No active puzzle in this session.");
            }

            Hint? hint = await db.Hints.FirstOrDefaultAsync(h => h.Id == hintId);

            if (hint == null)
            {
                return ServiceResult<HintResponse>.Failure("Hint not found.");
            }

            if (hint.PuzzleId != currentPuzzle.Id)
            {
                return ServiceResult<HintResponse>.Failure("Hint does not belong to the current puzzle.");
            }

            HintUsage? existingUsage = await db.HintUsages
                .FirstOrDefaultAsync(hu => hu.GameSessionId == session.Id && hu.HintId == hint.Id);
            bool alreadyUsed = existingUsage != null;

            if (!alreadyUsed)
            {
                db.HintUsages.Add(new HintUsage
                {
                    GameSessionId = session.Id,
                    HintId = hint.Id,
                    UsedAt = UtcNow
                });

                await db.SaveChangesAsync();
            }

            return ServiceResult<HintResponse>.Success(new HintResponse
            {
                HintId = hint.Id,
                PuzzleId = hint.PuzzleId,
                Text = hint.Text,
                PenaltyPoints = hint.PenaltyPoints,
                AlreadyUsed = alreadyUsed
            });
        }

        public async Task<ServiceResult<AnswerResponse>> SubmitAnswerAsync(string sessionId, string userId, string submittedAnswer)
        {
            GameSession? session = await LoadSessionAsync(sessionId);

            if (session == null || !await CanAccessSessionAsync(session, userId))
            {
                return ServiceResult<AnswerResponse>.Failure("Session not found.");
            }

            if (session.Status == SessionStatus.Finished)
            {
                return ServiceResult<AnswerResponse>.Failure("Session is already finished.");
            }

            if (await ExpireIfNeededAsync(session) || session.Status != SessionStatus.Active)
            {
                return ServiceResult<AnswerResponse>.Failure("Session time has expired.");
            }

            if (string.IsNullOrWhiteSpace(submittedAnswer))
            {
                return ServiceResult<AnswerResponse>.Failure("Answer is required.");
            }

            string trimmedAnswer = submittedAnswer.Trim();

            if (trimmedAnswer.Length > PuzzleAttemptConstants.SubmittedAnswerMaxLength)
            {
                return ServiceResult<AnswerResponse>.Failure($"Answer must be at most {PuzzleAttemptConstants.SubmittedAnswerMaxLength} characters.");
            }

            Puzzle? currentPuzzle = session.Game.Puzzles.FirstOrDefault(p => p.Order == session.CurrentPuzzleOrder);

            if (currentPuzzle == null)
            {
                return ServiceResult<AnswerResponse>.Failure("No active puzzle in this session.");
            }

            DateTime now = UtcNow;
            bool isCorrect = answerCheckerResolver.IsCorrect(currentPuzzle.CheckType, trimmedAnswer, currentPuzzle.AnswerHash);

            db.PuzzleAttempts.Add(new PuzzleAttempt
            {
                GameSessionId = session.Id,
                PuzzleId = currentPuzzle.Id,
                SubmittedAnswer = trimmedAnswer,
                IsCorrect = isCorrect,
                AttemptedAt = now
            });

            GameResult? result = null;
            bool completed = false;

            if (isCorrect)
            {
                Puzzle? nextPuzzle = session.Game.Puzzles
                    .Where(p => p.Order > currentPuzzle.Order)
                    .OrderBy(p => p.Order)
                    .FirstOrDefault();

                if (nextPuzzle != null)
                {
                    session.CurrentPuzzleOrder = nextPuzzle.Order;
                }
                else
                {
                    completed = true;
                    result = await CompleteSessionAsync(session, now);
                }
            }

            await db.SaveChangesAsync();

            return ServiceResult<AnswerResponse>.Success(new AnswerResponse
            {
                SessionId = session.Id,
                IsCorrect = isCorrect,
                SessionCompleted = completed,
                Status = session.Status,
                CurrentPuzzleOrder = session.CurrentPuzzleOrder,
                Score = result?.Score,
                HintsUsed = result?.HintsUsed,
                CompletionTimeSeconds = result?.CompletionTimeSeconds
            });
        }

        private async Task<GameSession?> LoadSessionAsync(string sessionId)
        {
            return await db.GameSessions
                .Include(s => s.Result)
                .Include(s => s.Game)
                    .ThenInclude(g => g.Puzzles)
                        .ThenInclude(p => p.Hints)
                .FirstOrDefaultAsync(s => s.Id == sessionId);
        }

        private async Task<bool> CanAccessSessionAsync(GameSession session, string userId)
        {
            if (session.PlayerId != null)
            {
                return session.PlayerId == userId;
            }

            if (session.TeamId != null)
            {
                return await db.TeamMembers.AnyAsync(tm => tm.TeamId == session.TeamId && tm.UserId == userId);
            }

            return false;
        }

        private async Task<bool> ExpireIfNeededAsync(GameSession session)
        {
            if (session.Status != SessionStatus.Active || session.Game.TimeLimitMinutes <= 0)
            {
                return false;
            }

            DateTime expiresAt = session.StartedAt.AddMinutes(session.Game.TimeLimitMinutes);

            if (UtcNow <= expiresAt)
            {
                return false;
            }

            session.Status = SessionStatus.Expired;
            await db.SaveChangesAsync();

            return true;
        }

        private async Task<GameResult> CompleteSessionAsync(GameSession session, DateTime finishedAt)
        {
            List<Hint> usedHints = await db.HintUsages
                .Where(hu => hu.GameSessionId == session.Id)
                .Select(hu => hu.Hint)
                .ToListAsync();

            List<int> puzzleScores = session.Game.Puzzles
                .OrderBy(puzzle => puzzle.Order)
                .Select(puzzle => scoringService.CalculatePuzzleScore(
                    puzzle.Points,
                    usedHints.Where(hint => hint.PuzzleId == puzzle.Id).Select(hint => hint.PenaltyPoints)))
                .ToList();

            GameResult result = new()
            {
                GameSessionId = session.Id,
                Score = scoringService.CalculateTotalScore(puzzleScores),
                HintsUsed = usedHints.Count,
                CompletionTimeSeconds = (int)Math.Max(0, (finishedAt - session.StartedAt).TotalSeconds),
                FinishedAt = finishedAt
            };

            session.Status = SessionStatus.Finished;
            session.FinishedAt = finishedAt;
            db.GameResults.Add(result);

            return result;
        }

        private static DateTime AsUtc(DateTime value) =>
            value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        private static DateTime? AsUtc(DateTime? value) => value.HasValue ? AsUtc(value.Value) : null;

        private SessionResponse BuildSessionResponse(GameSession session, Game game, List<string> usedHintIds)
        {
            List<Puzzle> orderedPuzzles = game.Puzzles.OrderBy(puzzle => puzzle.Order).ToList();
            Puzzle? currentPuzzle = session.Status == SessionStatus.Active
                ? orderedPuzzles.FirstOrDefault(puzzle => puzzle.Order == session.CurrentPuzzleOrder)
                : null;

            DateTime startedAtUtc = AsUtc(session.StartedAt);
            DateTime? finishedAtUtc = AsUtc(session.FinishedAt);

            SessionResponse response = new()
            {
                Id = session.Id,
                GameId = session.GameId,
                GameTitle = game.Title,
                GameStory = game.Story ?? string.Empty,
                Status = session.Status,
                CurrentPuzzleOrder = session.CurrentPuzzleOrder,
                TotalPuzzles = orderedPuzzles.Count,
                StartedAt = startedAtUtc,
                FinishedAt = finishedAtUtc,
                ExpiresAt = game.TimeLimitMinutes > 0 ? startedAtUtc.AddMinutes(game.TimeLimitMinutes) : null,
                Score = session.Result?.Score,
                HintsUsed = session.Result?.HintsUsed,
                CompletionTimeSeconds = session.Result?.CompletionTimeSeconds
            };

            if (currentPuzzle != null)
            {
                response.CurrentPuzzle = new SessionPuzzleResponse
                {
                    Id = currentPuzzle.Id,
                    Title = currentPuzzle.Title,
                    Question = currentPuzzle.Question,
                    Points = currentPuzzle.Points,
                    Order = currentPuzzle.Order,
                    Hints = currentPuzzle.Hints
                        .OrderBy(hint => hint.Order)
                        .Select(hint => new PuzzleHintResponse
                        {
                            Id = hint.Id,
                            Order = hint.Order,
                            PenaltyPoints = hint.PenaltyPoints,
                            IsUsed = usedHintIds.Contains(hint.Id)
                        })
                        .ToList()
                };
            }

            return response;
        }
    }
}
