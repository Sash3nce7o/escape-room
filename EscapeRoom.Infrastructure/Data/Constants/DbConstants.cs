namespace EscapeRoom.Infrastructure.Data.Constants
{
    public static class DbConstants
    {
        public const int MaxNameLength = 150;
        public const int MaxDescriptionLength = 2500;

        public static class CategoryConstants
        {
            public const int NameMaxLength = 60;
        }

        public static class GameConstants
        {
            public const int TitleMaxLength = 200;
            public const int CoverUrlMaxLength = 1000;
        }

        public static class PuzzleConstants
        {
            public const int TitleMaxLength = 200;
            public const int QuestionMaxLength = 2000;
            public const int AnswerHashMaxLength = 512;
        }

        public static class HintConstants
        {
            public const int TextMaxLength = 1000;
        }

        public static class TeamConstants
        {
            public const int NameMaxLength = 100;
            public const int JoinCodeMaxLength = 12;
        }

        public static class PuzzleAttemptConstants
        {
            public const int SubmittedAnswerMaxLength = 500;
        }

        public static class ReportConstants
        {
            public const int TargetIdMaxLength = 450;
            public const int ReasonMaxLength = 1000;
        }
    }
}
