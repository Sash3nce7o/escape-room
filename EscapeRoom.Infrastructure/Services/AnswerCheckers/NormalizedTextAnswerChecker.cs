using System.Text;
using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.AnswerCheckers
{
    public class NormalizedTextAnswerChecker : AnswerCheckerBase
    {
        public override AnswerCheckType CheckType => AnswerCheckType.NormalizedText;

        public override string Normalize(string answer)
        {
            string lower = answer.Trim().ToLowerInvariant();
            StringBuilder builder = new();
            bool previousWasSeparator = false;

            foreach (char character in lower)
            {
                if (char.IsLetterOrDigit(character))
                {
                    builder.Append(character);
                    previousWasSeparator = false;
                }
                else if (!previousWasSeparator)
                {
                    builder.Append(' ');
                    previousWasSeparator = true;
                }
            }

            return builder.ToString().Trim();
        }
    }
}
