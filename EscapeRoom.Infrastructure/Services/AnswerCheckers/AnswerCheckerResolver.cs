using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.AnswerCheckers
{
    public class AnswerCheckerResolver : IAnswerCheckerResolver
    {
        private readonly Dictionary<AnswerCheckType, IAnswerChecker> checkers;

        public AnswerCheckerResolver(IEnumerable<IAnswerChecker> checkers)
        {
            this.checkers = checkers.ToDictionary(checker => checker.CheckType);
        }

        public IAnswerChecker GetChecker(AnswerCheckType checkType)
        {
            if (!checkers.TryGetValue(checkType, out IAnswerChecker? checker))
            {
                throw new NotSupportedException($"No answer checker is registered for '{checkType}'.");
            }

            return checker;
        }

        public bool IsCorrect(AnswerCheckType checkType, string submittedAnswer, string storedAnswerHash)
        {
            return GetChecker(checkType).IsCorrect(submittedAnswer, storedAnswerHash);
        }

        public string HashAnswer(string answer, AnswerCheckType checkType)
        {
            return AnswerCheckerBase.Hash(GetChecker(checkType).Normalize(answer));
        }
    }
}
