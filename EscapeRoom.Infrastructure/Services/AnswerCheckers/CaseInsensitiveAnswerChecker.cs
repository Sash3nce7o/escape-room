using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.AnswerCheckers
{
    public class CaseInsensitiveAnswerChecker : AnswerCheckerBase
    {
        public override AnswerCheckType CheckType => AnswerCheckType.CaseInsensitive;

        public override string Normalize(string answer)
        {
            return answer.Trim().ToLowerInvariant();
        }
    }
}
