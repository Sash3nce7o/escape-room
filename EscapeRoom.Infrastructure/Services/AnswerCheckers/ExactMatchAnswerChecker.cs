using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.AnswerCheckers
{
    public class ExactMatchAnswerChecker : AnswerCheckerBase
    {
        public override AnswerCheckType CheckType => AnswerCheckType.ExactMatch;

        public override string Normalize(string answer)
        {
            return answer.Trim();
        }
    }
}
