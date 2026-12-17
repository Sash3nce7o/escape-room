namespace EscapeRoom.Core.Models.Auth
{
    public class AuthResult
    {
        public bool Succeeded { get; private set; }

        public AuthResponse? Data { get; private set; }

        public List<string> Errors { get; private set; } = new();

        public static AuthResult Success(AuthResponse data)
        {
            return new AuthResult
            {
                Succeeded = true,
                Data = data
            };
        }

        public static AuthResult Failure(params string[] errors)
        {
            return new AuthResult
            {
                Succeeded = false,
                Errors = errors.ToList()
            };
        }
    }
}
