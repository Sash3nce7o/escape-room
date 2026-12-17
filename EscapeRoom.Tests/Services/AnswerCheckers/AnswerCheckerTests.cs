using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Services.AnswerCheckers;

namespace EscapeRoom.Tests.Services.AnswerCheckers
{
    public class AnswerCheckerTests
    {
        private static readonly IAnswerCheckerResolver Resolver = new AnswerCheckerResolver(new IAnswerChecker[]
        {
            new ExactMatchAnswerChecker(),
            new CaseInsensitiveAnswerChecker(),
            new NumericAnswerChecker(),
            new NormalizedTextAnswerChecker()
        });

        public static IEnumerable<object[]> CheckerTypes()
        {
            yield return new object[] { AnswerCheckType.ExactMatch };
            yield return new object[] { AnswerCheckType.CaseInsensitive };
            yield return new object[] { AnswerCheckType.Numeric };
            yield return new object[] { AnswerCheckType.NormalizedText };
        }

        [Fact]
        public void ExactMatch_TrimsAndMatchesCaseSensitively()
        {
            string hash = Resolver.HashAnswer("Open Sesame", AnswerCheckType.ExactMatch);

            Assert.True(Resolver.IsCorrect(AnswerCheckType.ExactMatch, "  Open Sesame  ", hash));
            Assert.False(Resolver.IsCorrect(AnswerCheckType.ExactMatch, "open sesame", hash));
            Assert.False(Resolver.IsCorrect(AnswerCheckType.ExactMatch, "Open  Sesame", hash));
        }

        [Theory]
        [InlineData("mr. black")]
        [InlineData(" MR. BLACK ")]
        [InlineData("Mr. Black")]
        public void CaseInsensitive_TrimsAndIgnoresCase(string submitted)
        {
            string hash = Resolver.HashAnswer("Mr. Black", AnswerCheckType.CaseInsensitive);

            Assert.True(Resolver.IsCorrect(AnswerCheckType.CaseInsensitive, submitted, hash));
        }

        [Fact]
        public void CaseInsensitive_StillRequiresSameCharacters()
        {
            string hash = Resolver.HashAnswer("Mr. Black", AnswerCheckType.CaseInsensitive);

            Assert.False(Resolver.IsCorrect(AnswerCheckType.CaseInsensitive, "Mr Black", hash));
            Assert.False(Resolver.IsCorrect(AnswerCheckType.CaseInsensitive, "Mr. White", hash));
        }

        [Theory]
        [InlineData("27")]
        [InlineData(" 27 ")]
        [InlineData("27.0")]
        [InlineData("27,0")]
        [InlineData("0027")]
        public void Numeric_MatchesEquivalentNumbers(string submitted)
        {
            string hash = Resolver.HashAnswer("27", AnswerCheckType.Numeric);

            Assert.True(Resolver.IsCorrect(AnswerCheckType.Numeric, submitted, hash));
        }

        [Theory]
        [InlineData("27.5", "27.50")]
        [InlineData("27.5", "27,5")]
        [InlineData("27.5", " 027.500 ")]
        [InlineData("-12.5", "-12,50")]
        public void Numeric_IgnoresTrailingZerosAndWhitespace(string expected, string submitted)
        {
            string hash = Resolver.HashAnswer(expected, AnswerCheckType.Numeric);

            Assert.True(Resolver.IsCorrect(AnswerCheckType.Numeric, submitted, hash));
        }

        [Fact]
        public void Numeric_RejectsDifferentValues()
        {
            string hash = Resolver.HashAnswer("27", AnswerCheckType.Numeric);

            Assert.False(Resolver.IsCorrect(AnswerCheckType.Numeric, "28", hash));
            Assert.False(Resolver.IsCorrect(AnswerCheckType.Numeric, "27.1", hash));
        }

        [Fact]
        public void Numeric_NonNumericInputFallsBackToTrimmedComparison()
        {
            string hash = Resolver.HashAnswer("abc", AnswerCheckType.Numeric);

            Assert.True(Resolver.IsCorrect(AnswerCheckType.Numeric, " abc ", hash));
            Assert.False(Resolver.IsCorrect(AnswerCheckType.Numeric, "ABC", hash));
        }

        [Theory]
        [InlineData("The Old Lighthouse")]
        [InlineData("  the-old   LIGHTHOUSE! ")]
        [InlineData("THE OLD / LIGHTHOUSE")]
        public void NormalizedText_IgnoresCaseAndPunctuation(string submitted)
        {
            string hash = Resolver.HashAnswer("The Old Lighthouse", AnswerCheckType.NormalizedText);

            Assert.True(Resolver.IsCorrect(AnswerCheckType.NormalizedText, submitted, hash));
        }

        [Fact]
        public void NormalizedText_RejectsDifferentWords()
        {
            string hash = Resolver.HashAnswer("The Old Lighthouse", AnswerCheckType.NormalizedText);

            Assert.False(Resolver.IsCorrect(AnswerCheckType.NormalizedText, "The Old Harbor", hash));
            Assert.False(Resolver.IsCorrect(AnswerCheckType.NormalizedText, "TheOldLighthouse", hash));
        }

        [Fact]
        public void NormalizedText_PreservesDigits()
        {
            string hash = Resolver.HashAnswer("Room 101!", AnswerCheckType.NormalizedText);

            Assert.True(Resolver.IsCorrect(AnswerCheckType.NormalizedText, "room-101", hash));
            Assert.False(Resolver.IsCorrect(AnswerCheckType.NormalizedText, "room 102", hash));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void IsCorrect_EmptySubmittedAnswer_ReturnsFalse(string submitted)
        {
            string hash = Resolver.HashAnswer("27", AnswerCheckType.Numeric);

            Assert.False(Resolver.IsCorrect(AnswerCheckType.Numeric, submitted, hash));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void IsCorrect_EmptyStoredHash_ReturnsFalse(string hash)
        {
            Assert.False(Resolver.IsCorrect(AnswerCheckType.ExactMatch, "answer", hash));
        }

        [Theory]
        [MemberData(nameof(CheckerTypes))]
        public void Resolver_GetChecker_ReturnsCheckerForType(AnswerCheckType checkType)
        {
            IAnswerChecker checker = Resolver.GetChecker(checkType);

            Assert.Equal(checkType, checker.CheckType);
        }

        [Fact]
        public void Resolver_GetChecker_UnsupportedType_ThrowsNotSupportedException()
        {
            Assert.Throws<NotSupportedException>(() => Resolver.GetChecker((AnswerCheckType)99));
        }

        [Fact]
        public void Resolver_WithDuplicateCheckers_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new AnswerCheckerResolver(new IAnswerChecker[]
            {
                new ExactMatchAnswerChecker(),
                new ExactMatchAnswerChecker()
            }));
        }

        [Fact]
        public void HashAnswer_ReturnsLowercaseSha256Hex()
        {
            string hash = Resolver.HashAnswer("27", AnswerCheckType.Numeric);

            Assert.Equal(64, hash.Length);
            Assert.Equal(hash.ToLowerInvariant(), hash);
            Assert.Equal(hash, Resolver.HashAnswer("27", AnswerCheckType.Numeric));
        }

        [Fact]
        public void HashAnswer_CaseInsensitive_IsStableForDifferentCasing()
        {
            Assert.Equal(
                Resolver.HashAnswer("Mr. Black", AnswerCheckType.CaseInsensitive),
                Resolver.HashAnswer("mr. black", AnswerCheckType.CaseInsensitive));
        }

        [Theory]
        [InlineData(AnswerCheckType.ExactMatch, "Exact Answer")]
        [InlineData(AnswerCheckType.CaseInsensitive, "Case Answer")]
        [InlineData(AnswerCheckType.Numeric, " -12,50 ")]
        [InlineData(AnswerCheckType.NormalizedText, "Some Text 123!")]
        public void HashAnswer_ThenIsCorrect_RoundTrips(AnswerCheckType checkType, string answer)
        {
            string hash = Resolver.HashAnswer(answer, checkType);

            Assert.True(Resolver.IsCorrect(checkType, answer, hash));
        }
    }
}
