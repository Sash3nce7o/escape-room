using EscapeRoom.Core.Models.Auth;

namespace EscapeRoom.Core.Contracts
{
    public interface ITokenProvider
    {
        AuthToken GenerateToken(string userId, string email, string userName, IEnumerable<string> roles);
    }
}
