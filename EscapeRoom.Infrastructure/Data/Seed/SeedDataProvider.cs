using System.Text.Json;
using System.Text.Json.Serialization;
using EscapeRoom.Infrastructure.Data.DTOs;
using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Services.AnswerCheckers;

namespace EscapeRoom.Infrastructure.Data.Seed
{
    public static class SeedDataProvider
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        private static readonly IAnswerCheckerResolver AnswerCheckerResolver = new AnswerCheckerResolver(new IAnswerChecker[]
        {
            new ExactMatchAnswerChecker(),
            new CaseInsensitiveAnswerChecker(),
            new NumericAnswerChecker(),
            new NormalizedTextAnswerChecker()
        });

        public static string[] GetRoles()
        {
            return Read<List<string>>("roles.json").ToArray();
        }

        public static List<UserSeedDTO> GetUsers()
        {
            return Read<List<UserSeedDTO>>("users.json");
        }

        public static List<CategorySeedDTO> GetCategories()
        {
            return Read<List<CategorySeedDTO>>("categories.json");
        }

        public static List<GameSeedDTO> GetGames()
        {
            return Read<List<GameSeedDTO>>("games.json");
        }

        public static List<PuzzleSeedDTO> GetPuzzles()
        {
            return Read<List<PuzzleSeedDTO>>("puzzles.json");
        }

        public static List<HintSeedDTO> GetHints()
        {
            return Read<List<HintSeedDTO>>("hints.json");
        }

        public static string HashAnswer(string answer, AnswerCheckType checkType)
        {
            return AnswerCheckerResolver.HashAnswer(answer, checkType);
        }

        private static T Read<T>(string fileName)
        {
            string path = ResolvePath(fileName);
            string json = File.ReadAllText(path);
            T? result = JsonSerializer.Deserialize<T>(json, Options);

            if (result is null)
            {
                throw new InvalidOperationException($"Seed file '{fileName}' could not be deserialized.");
            }

            return result;
        }

        private static string ResolvePath(string fileName)
        {
            string[] candidates =
            {
                Path.Combine(AppContext.BaseDirectory, "Data", "Jsons", fileName),
                Path.Combine(Directory.GetCurrentDirectory(), "Data", "Jsons", fileName),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "EscapeRoom.Infrastructure", "Data", "Jsons", fileName)
            };

            foreach (string candidate in candidates)
            {
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            throw new FileNotFoundException($"Seed file '{fileName}' was not found.", fileName);
        }
    }
}
