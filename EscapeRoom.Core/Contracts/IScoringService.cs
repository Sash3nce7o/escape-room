namespace EscapeRoom.Core.Contracts
{
    public interface IScoringService
    {
        int CalculatePuzzleScore(int puzzlePoints, IEnumerable<int> hintPenalties);

        int CalculateTotalScore(IEnumerable<int> puzzleScores);
    }
}
