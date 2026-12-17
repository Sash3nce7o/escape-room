using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EscapeRoom.Infrastructure.Services.Hints
{
    public class HintService : IHintService
    {
        private readonly ApplicationDbContext db;

        public HintService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public async Task<List<HintResponse>> GetHintsForPuzzleAsync(string puzzleId, string userId, bool isAdmin)
        {
            var puzzle = await db.Puzzles
                .Include(p => p.Game)
                .Include(p => p.Hints)
                .FirstOrDefaultAsync(p => p.Id == puzzleId);

            if (puzzle == null)
            {
                return new List<HintResponse>();
            }

            if (!isAdmin && puzzle.Game.Status != GameStatus.Published && puzzle.Game.AuthorId != userId)
            {
                return new List<HintResponse>();
            }

            return puzzle.Hints
                .OrderBy(h => h.Order)
                .Select(h => new HintResponse
                {
                    Id = h.Id,
                    PuzzleId = h.PuzzleId,
                    Text = h.Text,
                    PenaltyPoints = h.PenaltyPoints,
                    Order = h.Order
                })
                .ToList();
        }

        public async Task<ServiceResult<HintResponse>> CreateHintAsync(string puzzleId, HintRequest request, string userId, bool isAdmin)
        {
            var puzzle = await db.Puzzles.Include(p => p.Game).FirstOrDefaultAsync(p => p.Id == puzzleId);

            if (puzzle == null)
            {
                return ServiceResult<HintResponse>.Failure("Puzzle not found.");
            }

            if (!isAdmin && puzzle.Game.AuthorId != userId)
            {
                return ServiceResult<HintResponse>.Failure("You can only manage your own games.");
            }

            if (await db.Hints.AnyAsync(h => h.PuzzleId == puzzleId && h.Order == request.Order))
            {
                return ServiceResult<HintResponse>.Failure("A hint with this order already exists.");
            }

            var hint = new Hint
            {
                PuzzleId = puzzleId,
                Text = request.Text.Trim(),
                PenaltyPoints = request.PenaltyPoints,
                Order = request.Order
            };

            db.Hints.Add(hint);
            await db.SaveChangesAsync();

            return ServiceResult<HintResponse>.Success(MapHint(hint));
        }

        public async Task<ServiceResult<HintResponse>> UpdateHintAsync(string hintId, HintRequest request, string userId, bool isAdmin)
        {
            var hint = await db.Hints.Include(h => h.Puzzle).ThenInclude(p => p.Game).FirstOrDefaultAsync(h => h.Id == hintId);

            if (hint == null)
            {
                return ServiceResult<HintResponse>.Failure("Hint not found.");
            }

            if (!isAdmin && hint.Puzzle.Game.AuthorId != userId)
            {
                return ServiceResult<HintResponse>.Failure("You can only manage your own games.");
            }

            if (await db.Hints.AnyAsync(h => h.PuzzleId == hint.PuzzleId && h.Order == request.Order && h.Id != hintId))
            {
                return ServiceResult<HintResponse>.Failure("A hint with this order already exists.");
            }

            hint.Text = request.Text.Trim();
            hint.PenaltyPoints = request.PenaltyPoints;
            hint.Order = request.Order;

            await db.SaveChangesAsync();

            return ServiceResult<HintResponse>.Success(MapHint(hint));
        }

        public async Task<ServiceResult<bool>> DeleteHintAsync(string hintId, string userId, bool isAdmin)
        {
            var hint = await db.Hints.Include(h => h.Puzzle).ThenInclude(p => p.Game).FirstOrDefaultAsync(h => h.Id == hintId);

            if (hint == null)
            {
                return ServiceResult<bool>.Failure("Hint not found.");
            }

            if (!isAdmin && hint.Puzzle.Game.AuthorId != userId)
            {
                return ServiceResult<bool>.Failure("You can only manage your own games.");
            }

            if (await db.HintUsages.AnyAsync(u => u.HintId == hintId))
            {
                return ServiceResult<bool>.Failure("Hint has been used and cannot be deleted.");
            }

            db.Hints.Remove(hint);
            await db.SaveChangesAsync();

            return ServiceResult<bool>.Success(true);
        }

        private static HintResponse MapHint(Hint hint)
        {
            return new HintResponse
            {
                Id = hint.Id,
                PuzzleId = hint.PuzzleId,
                Text = hint.Text,
                PenaltyPoints = hint.PenaltyPoints,
                Order = hint.Order
            };
        }
    }
}
