using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Data.Models;
using EscapeRoom.Infrastructure.Services.AnswerCheckers;
using EscapeRoom.Infrastructure.Services.Hints;
using Microsoft.EntityFrameworkCore;

namespace EscapeRoom.Infrastructure.Services.Puzzles
{
    public class PuzzleService : IPuzzleService
    {
        private readonly ApplicationDbContext db;
        private readonly IAnswerCheckerResolver answerCheckerResolver;

        public PuzzleService(ApplicationDbContext db, IAnswerCheckerResolver answerCheckerResolver)
        {
            this.db = db;
            this.answerCheckerResolver = answerCheckerResolver;
        }

        public async Task<List<PuzzleResponse>> GetPuzzlesForGameAsync(string gameId, string userId, bool isAdmin)
        {
            var game = await db.Games
                .Include(g => g.Puzzles).ThenInclude(p => p.Hints)
                .FirstOrDefaultAsync(g => g.Id == gameId);

            if (game == null)
            {
                return new List<PuzzleResponse>();
            }

            if (!isAdmin && game.Status != GameStatus.Published)
            {
                return new List<PuzzleResponse>();
            }

            if (!isAdmin && game.AuthorId != userId)
            {
                return new List<PuzzleResponse>();
            }

            return game.Puzzles
                .OrderBy(p => p.Order)
                .Select(p => new PuzzleResponse
                {
                    Id = p.Id,
                    GameId = p.GameId,
                    Title = p.Title,
                    Question = p.Question,
                    CheckType = p.CheckType,
                    Points = p.Points,
                    Order = p.Order,
                    Hints = p.Hints.OrderBy(h => h.Order).Select(h => new HintResponse
                    {
                        Id = h.Id,
                        PuzzleId = h.PuzzleId,
                        Text = h.Text,
                        PenaltyPoints = h.PenaltyPoints,
                        Order = h.Order
                    }).ToList()
                })
                .ToList();
        }

        public async Task<ServiceResult<PuzzleResponse>> CreatePuzzleAsync(string gameId, PuzzleRequest request, string userId, bool isAdmin)
        {
            var game = await db.Games.FirstOrDefaultAsync(g => g.Id == gameId);

            if (game == null)
            {
                return ServiceResult<PuzzleResponse>.Failure("Game not found.");
            }

            if (!isAdmin && game.AuthorId != userId)
            {
                return ServiceResult<PuzzleResponse>.Failure("You can only manage your own games.");
            }

            var puzzle = new Puzzle
            {
                GameId = gameId,
                Title = request.Title.Trim(),
                Question = request.Question.Trim(),
                AnswerHash = answerCheckerResolver.HashAnswer(request.Answer, request.CheckType),
                CheckType = request.CheckType,
                Points = request.Points,
                Order = request.Order
            };

            db.Puzzles.Add(puzzle);
            await db.SaveChangesAsync();

            return ServiceResult<PuzzleResponse>.Success(MapPuzzle(puzzle));
        }

        public async Task<ServiceResult<PuzzleResponse>> UpdatePuzzleAsync(string puzzleId, PuzzleRequest request, string userId, bool isAdmin)
        {
            var puzzle = await db.Puzzles.FirstOrDefaultAsync(p => p.Id == puzzleId);

            if (puzzle == null)
            {
                return ServiceResult<PuzzleResponse>.Failure("Puzzle not found.");
            }

            var game = await db.Games.FirstOrDefaultAsync(g => g.Id == puzzle.GameId);

            if (!isAdmin && game?.AuthorId != userId)
            {
                return ServiceResult<PuzzleResponse>.Failure("You can only manage your own games.");
            }

            puzzle.Title = request.Title.Trim();
            puzzle.Question = request.Question.Trim();
            puzzle.AnswerHash = answerCheckerResolver.HashAnswer(request.Answer, request.CheckType);
            puzzle.CheckType = request.CheckType;
            puzzle.Points = request.Points;
            puzzle.Order = request.Order;

            await db.SaveChangesAsync();

            return ServiceResult<PuzzleResponse>.Success(MapPuzzle(puzzle));
        }

        public async Task<ServiceResult<bool>> DeletePuzzleAsync(string puzzleId, string userId, bool isAdmin)
        {
            var puzzle = await db.Puzzles.FirstOrDefaultAsync(p => p.Id == puzzleId);

            if (puzzle == null)
            {
                return ServiceResult<bool>.Failure("Puzzle not found.");
            }

            var game = await db.Games.FirstOrDefaultAsync(g => g.Id == puzzle.GameId);

            if (!isAdmin && game?.AuthorId != userId)
            {
                return ServiceResult<bool>.Failure("You can only manage your own games.");
            }

            db.Puzzles.Remove(puzzle);
            await db.SaveChangesAsync();

            return ServiceResult<bool>.Success(true);
        }

        private static PuzzleResponse MapPuzzle(Puzzle puzzle)
        {
            return new PuzzleResponse
            {
                Id = puzzle.Id,
                GameId = puzzle.GameId,
                Title = puzzle.Title,
                Question = puzzle.Question,
                CheckType = puzzle.CheckType,
                Points = puzzle.Points,
                Order = puzzle.Order,
                Hints = puzzle.Hints.OrderBy(h => h.Order).Select(h => new HintResponse
                {
                    Id = h.Id,
                    PuzzleId = h.PuzzleId,
                    Text = h.Text,
                    PenaltyPoints = h.PenaltyPoints,
                    Order = h.Order
                }).ToList()
            };
        }
    }
}
