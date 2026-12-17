using EscapeRoom.Core.Contracts;
using EscapeRoom.Infrastructure.Services;

namespace EscapeRoom.Tests.Services
{
    public class ScoringServiceTests
    {
        private readonly IScoringService scoringService = new ScoringService();

        [Fact]
        public void CalculatePuzzleScore_NoHints_ReturnsFullPoints()
        {
            Assert.Equal(100, scoringService.CalculatePuzzleScore(100, Array.Empty<int>()));
        }

        [Fact]
        public void CalculatePuzzleScore_DeductsSumOfHintPenalties()
        {
            Assert.Equal(70, scoringService.CalculatePuzzleScore(100, new[] { 10, 20 }));
        }

        [Fact]
        public void CalculatePuzzleScore_PenaltiesExceedPoints_ClampsAtZero()
        {
            Assert.Equal(0, scoringService.CalculatePuzzleScore(100, new[] { 60, 60 }));
        }

        [Fact]
        public void CalculatePuzzleScore_NegativePenaltiesAreIgnored()
        {
            Assert.Equal(90, scoringService.CalculatePuzzleScore(100, new[] { 10, -50 }));
        }

        [Fact]
        public void CalculatePuzzleScore_NegativePoints_ClampsAtZero()
        {
            Assert.Equal(0, scoringService.CalculatePuzzleScore(-10, Array.Empty<int>()));
        }

        [Fact]
        public void CalculatePuzzleScore_NullPenalties_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => scoringService.CalculatePuzzleScore(100, null!));
        }

        [Fact]
        public void CalculateTotalScore_SumsPuzzleScores()
        {
            Assert.Equal(220, scoringService.CalculateTotalScore(new[] { 70, 150, 0 }));
        }

        [Fact]
        public void CalculateTotalScore_IgnoresNegativeScores()
        {
            Assert.Equal(70, scoringService.CalculateTotalScore(new[] { 70, -5 }));
        }

        [Fact]
        public void CalculateTotalScore_EmptyScores_ReturnsZero()
        {
            Assert.Equal(0, scoringService.CalculateTotalScore(Array.Empty<int>()));
        }

        [Fact]
        public void CalculateTotalScore_NullScores_ThrowsArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => scoringService.CalculateTotalScore(null!));
        }
    }
}
