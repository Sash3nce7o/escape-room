using System.Security.Cryptography;
using System.Text;
using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.AnswerCheckers
{
    public abstract class AnswerCheckerBase : IAnswerChecker
    {
        public abstract AnswerCheckType CheckType { get; }

        public abstract string Normalize(string answer);

        public bool IsCorrect(string submittedAnswer, string storedAnswerHash)
        {
            if (string.IsNullOrWhiteSpace(submittedAnswer) || string.IsNullOrWhiteSpace(storedAnswerHash))
            {
                return false;
            }

            return string.Equals(Hash(Normalize(submittedAnswer)), storedAnswerHash, StringComparison.OrdinalIgnoreCase);
        }

        public static string Hash(string normalizedAnswer)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalizedAnswer));
            return Convert.ToHexString(hash).ToLowerInvariant();
        }
    }
}
