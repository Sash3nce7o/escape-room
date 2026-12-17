using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using EscapeRoom.Core.Models.Auth;
using EscapeRoom.Infrastructure.Data.Models;
using EscapeRoom.Tests.Helpers;

namespace EscapeRoom.Tests.Services
{
    public class AuthServiceTests
    {
        private static RegisterRequest NewRegisterRequest(string email = "new@test.local", string userName = "newuser", string password = "Password123!")
        {
            return new RegisterRequest
            {
                Email = email,
                UserName = userName,
                Password = password
            };
        }

        [Fact]
        public async Task Register_NewUser_CreatesPlayerAndReturnsToken()
        {
            using AuthTestContext context = new();

            AuthResult result = await context.AuthService.RegisterAsync(NewRegisterRequest());

            Assert.True(result.Succeeded);
            Assert.Empty(result.Errors);
            AuthResponse response = result.Data!;
            Assert.False(string.IsNullOrWhiteSpace(response.Token));
            Assert.True(response.ExpiresAt > DateTime.UtcNow);
            Assert.Equal("new@test.local", response.User.Email);
            Assert.Equal("newuser", response.User.UserName);
            Assert.Contains("Player", response.User.Roles);
            Assert.False(string.IsNullOrEmpty(response.User.Id));

            User? stored = await context.UserManager.FindByEmailAsync("new@test.local");
            Assert.NotNull(stored);
            Assert.True(await context.UserManager.CheckPasswordAsync(stored!, "Password123!"));
            Assert.True(await context.UserManager.IsInRoleAsync(stored!, "Player"));

            JwtSecurityToken jwt = new JwtSecurityTokenHandler().ReadJwtToken(response.Token);
            Assert.Contains(jwt.Claims, claim => claim.Value == stored!.Id);
            Assert.Contains(jwt.Claims, claim => claim.Type == ClaimTypes.Role && claim.Value == "Player");
        }

        [Fact]
        public async Task Register_DuplicateEmail_Fails()
        {
            using AuthTestContext context = new();
            await context.AuthService.RegisterAsync(NewRegisterRequest());

            AuthResult result = await context.AuthService.RegisterAsync(NewRegisterRequest(email: "NEW@test.local", userName: "seconduser"));

            Assert.False(result.Succeeded);
            Assert.Contains("A user with this email already exists.", result.Errors);
        }

        [Fact]
        public async Task Register_WeakPassword_FailsWithIdentityErrors()
        {
            using AuthTestContext context = new();

            AuthResult result = await context.AuthService.RegisterAsync(NewRegisterRequest(password: "weak"));

            Assert.False(result.Succeeded);
            Assert.NotEmpty(result.Errors);
            Assert.Null(await context.UserManager.FindByEmailAsync("new@test.local"));
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsTokenWithAllRoles()
        {
            using AuthTestContext context = new();
            await context.AuthService.RegisterAsync(NewRegisterRequest());
            User user = (await context.UserManager.FindByEmailAsync("new@test.local"))!;
            await context.UserManager.AddToRoleAsync(user, "Author");

            AuthResult result = await context.AuthService.LoginAsync(new LoginRequest
            {
                Email = "new@test.local",
                Password = "Password123!"
            });

            Assert.True(result.Succeeded);
            AuthResponse response = result.Data!;
            Assert.Contains("Player", response.User.Roles);
            Assert.Contains("Author", response.User.Roles);

            JwtSecurityToken jwt = new JwtSecurityTokenHandler().ReadJwtToken(response.Token);
            Assert.Contains(jwt.Claims, claim => claim.Type == ClaimTypes.Role && claim.Value == "Author");
            Assert.Contains(jwt.Claims, claim => claim.Type == ClaimTypes.Role && claim.Value == "Player");
        }

        [Theory]
        [InlineData("new@test.local", "WrongPass1!")]
        [InlineData("missing@test.local", "Password123!")]
        public async Task Login_InvalidCredentials_Fails(string email, string password)
        {
            using AuthTestContext context = new();
            await context.AuthService.RegisterAsync(NewRegisterRequest());

            AuthResult result = await context.AuthService.LoginAsync(new LoginRequest
            {
                Email = email,
                Password = password
            });

            Assert.False(result.Succeeded);
            Assert.Contains("Invalid email or password.", result.Errors);
            Assert.Null(result.Data);
        }

        [Fact]
        public async Task GetCurrentUser_ExistingUser_ReturnsProfileAndRoles()
        {
            using AuthTestContext context = new();
            AuthResult registered = await context.AuthService.RegisterAsync(NewRegisterRequest());

            UserResponse? user = await context.AuthService.GetCurrentUserAsync(registered.Data!.User.Id);

            Assert.NotNull(user);
            Assert.Equal(registered.Data.User.Id, user!.Id);
            Assert.Equal("new@test.local", user.Email);
            Assert.Equal("newuser", user.UserName);
            Assert.Contains("Player", user.Roles);
        }

        [Fact]
        public async Task GetCurrentUser_UnknownUser_ReturnsNull()
        {
            using AuthTestContext context = new();

            Assert.Null(await context.AuthService.GetCurrentUserAsync("missing-user"));
        }
    }
}
