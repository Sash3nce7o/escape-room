using EscapeRoom.Core.Models.Auth;

namespace EscapeRoom.Core.Contracts
{
    public interface IAuthService
    {
        Task<AuthResult> RegisterAsync(RegisterRequest request);
        Task<AuthResult> LoginAsync(LoginRequest request);
        Task<UserResponse?> GetCurrentUserAsync(string userId);
    }
}
