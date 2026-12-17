using System.Globalization;
using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.AnswerCheckers
{
    public class NumericAnswerChecker : AnswerCheckerBase
    {
        public override AnswerCheckType CheckType => AnswerCheckType.Numeric;

        public override string Normalize(string answer)
        {
            string cleaned = answer.Trim().Replace(',', '.');

            if (!decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
            {
                return cleaned;
            }

            decimal normalized = value / 1.000000000000000000000000000000000m;
            return normalized.ToString(CultureInfo.InvariantCulture);
        }
    }
}
