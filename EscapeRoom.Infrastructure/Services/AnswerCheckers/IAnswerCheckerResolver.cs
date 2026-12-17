using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.AnswerCheckers
{
    public interface IAnswerCheckerResolver
    {
        IAnswerChecker GetChecker(AnswerCheckType checkType);

        bool IsCorrect(AnswerCheckType checkType, string submittedAnswer, string storedAnswerHash);

        string HashAnswer(string answer, AnswerCheckType checkType);
    }
}
