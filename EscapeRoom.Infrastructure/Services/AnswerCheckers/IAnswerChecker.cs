using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.AnswerCheckers
{
    public interface IAnswerChecker
    {
        AnswerCheckType CheckType { get; }

        string Normalize(string answer);

        bool IsCorrect(string submittedAnswer, string storedAnswerHash);
    }
}
