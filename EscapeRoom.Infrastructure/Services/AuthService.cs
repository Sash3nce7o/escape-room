using EscapeRoom.Core.Contracts;
using EscapeRoom.Core.Models.Auth;
using EscapeRoom.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace EscapeRoom.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private const string DefaultRole = "Player";

        private readonly UserManager<User> userManager;
        private readonly ITokenProvider tokenProvider;

        public AuthService(UserManager<User> userManager, ITokenProvider tokenProvider)
        {
            this.userManager = userManager;
            this.tokenProvider = tokenProvider;
        }

        public async Task<AuthResult> RegisterAsync(RegisterRequest request)
        {
            User? existing = await userManager.FindByEmailAsync(request.Email);

            if (existing != null)
            {
                return AuthResult.Failure("A user with this email already exists.");
            }

            User user = new()
            {
                Email = request.Email,
                UserName = request.UserName,
                EmailConfirmed = true
            };

            IdentityResult createResult = await userManager.CreateAsync(user, request.Password);

            if (!createResult.Succeeded)
            {
                return AuthResult.Failure(createResult.Errors.Select(error => error.Description).ToArray());
            }

            await userManager.AddToRoleAsync(user, DefaultRole);

            return await BuildAuthResultAsync(user);
        }

        public async Task<AuthResult> LoginAsync(LoginRequest request)
        {
            User? user = await userManager.FindByEmailAsync(request.Email);

            if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))
            {
                return AuthResult.Failure("Invalid email or password.");
            }

            return await BuildAuthResultAsync(user);
        }

        public async Task<UserResponse?> GetCurrentUserAsync(string userId)
        {
            User? user = await userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return null;
            }

            IList<string> roles = await userManager.GetRolesAsync(user);

            return new UserResponse
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                UserName = user.UserName ?? string.Empty,
                Roles = roles.ToList()
            };
        }

        private async Task<AuthResult> BuildAuthResultAsync(User user)
        {
            IList<string> roles = await userManager.GetRolesAsync(user);

            AuthToken token = tokenProvider.GenerateToken(
                user.Id,
                user.Email ?? string.Empty,
                user.UserName ?? string.Empty,
                roles);

            AuthResponse response = new()
            {
                Token = token.Token,
                ExpiresAt = token.ExpiresAt,
                User = new UserResponse
                {
                    Id = user.Id,
                    Email = user.Email ?? string.Empty,
                    UserName = user.UserName ?? string.Empty,
                    Roles = roles.ToList()
                }
            };

            return AuthResult.Success(response);
        }
    }
}
