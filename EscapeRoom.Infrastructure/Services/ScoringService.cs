using EscapeRoom.Core.Contracts;

namespace EscapeRoom.Infrastructure.Services
{
    public class ScoringService : IScoringService
    {
        public int CalculatePuzzleScore(int puzzlePoints, IEnumerable<int> hintPenalties)
        {
            ArgumentNullException.ThrowIfNull(hintPenalties);

            int totalPenalty = hintPenalties.Sum(penalty => penalty < 0 ? 0 : penalty);
            return Math.Max(0, Math.Max(0, puzzlePoints) - totalPenalty);
        }

        public int CalculateTotalScore(IEnumerable<int> puzzleScores)
        {
            ArgumentNullException.ThrowIfNull(puzzleScores);

            return puzzleScores.Sum(score => score < 0 ? 0 : score);
        }
    }
}
