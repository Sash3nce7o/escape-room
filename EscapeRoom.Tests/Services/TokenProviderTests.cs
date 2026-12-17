using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EscapeRoom.Core.Models.Auth;
using EscapeRoom.Infrastructure.Services;
using EscapeRoom.Tests.Helpers;
using Microsoft.IdentityModel.Tokens;

namespace EscapeRoom.Tests.Services
{
    public class TokenProviderTests
    {
        private const string JwtKey = "this-is-a-very-long-test-jwt-signing-key-32bytes!";

        private static TokenProvider CreateProvider(IDictionary<string, string?>? overrides = null)
        {
            Dictionary<string, string?> settings = new()
            {
                ["Jwt:Key"] = JwtKey,
                ["Jwt:Issuer"] = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience",
                ["Jwt:ExpiresMinutes"] = "30"
            };

            if (overrides != null)
            {
                foreach (KeyValuePair<string, string?> pair in overrides)
                {
                    settings[pair.Key] = pair.Value;
                }
            }

            return new TokenProvider(new TestConfiguration(settings));
        }

        [Fact]
        public void GenerateToken_ProducesValidTokenWithClaims()
        {
            TokenProvider provider = CreateProvider();
            DateTime before = DateTime.UtcNow;

            AuthToken token = provider.GenerateToken("user-1", "user@test.local", "user-name", new[] { "Player", "Author" });

            Assert.False(string.IsNullOrWhiteSpace(token.Token));
            Assert.InRange(token.ExpiresAt, before.AddMinutes(29), DateTime.UtcNow.AddMinutes(31));

            TokenValidationParameters parameters = new()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = "TestIssuer",
                ValidAudience = "TestAudience",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtKey)),
                ClockSkew = TimeSpan.Zero
            };

            ClaimsPrincipal principal = new JwtSecurityTokenHandler().ValidateToken(token.Token, parameters, out _);
            Assert.Equal("user-1", principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Assert.Equal("user@test.local", principal.FindFirst(ClaimTypes.Email)?.Value);
            Assert.Equal("user-name", principal.FindFirst(ClaimTypes.Name)?.Value);
            Assert.True(principal.IsInRole("Player"));
            Assert.True(principal.IsInRole("Author"));

            JwtSecurityToken jwt = new JwtSecurityTokenHandler().ReadJwtToken(token.Token);
            Assert.Equal("TestIssuer", jwt.Issuer);
            Assert.Contains("TestAudience", jwt.Audiences);
            Assert.Equal(2, jwt.Claims.Count(claim => claim.Type == ClaimTypes.Role));
        }

        [Fact]
        public void GenerateToken_MissingKey_ThrowsInvalidOperationException()
        {
            TokenProvider provider = CreateProvider(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = null
            });

            Assert.Throws<InvalidOperationException>(() => provider.GenerateToken("user-1", "user@test.local", "user-name", Array.Empty<string>()));
        }

        [Fact]
        public void GenerateToken_MissingOptionalSettings_UsesDefaults()
        {
            TokenProvider provider = CreateProvider(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = null,
                ["Jwt:Audience"] = null,
                ["Jwt:ExpiresMinutes"] = null
            });
            DateTime before = DateTime.UtcNow;

            AuthToken token = provider.GenerateToken("user-1", "user@test.local", "user-name", Array.Empty<string>());

            Assert.InRange(token.ExpiresAt, before.AddMinutes(59), DateTime.UtcNow.AddMinutes(61));
            JwtSecurityToken jwt = new JwtSecurityTokenHandler().ReadJwtToken(token.Token);
            Assert.Equal("EscapeRoom.Api", jwt.Issuer);
            Assert.Contains("EscapeRoom.Client", jwt.Audiences);
            Assert.DoesNotContain(jwt.Claims, claim => claim.Type == ClaimTypes.Role);
        }

        [Fact]
        public void GenerateToken_InvalidExpiresMinutes_FallsBackToSixtyMinutes()
        {
            TokenProvider provider = CreateProvider(new Dictionary<string, string?>
            {
                ["Jwt:ExpiresMinutes"] = "not-a-number"
            });
            DateTime before = DateTime.UtcNow;

            AuthToken token = provider.GenerateToken("user-1", "user@test.local", "user-name", Array.Empty<string>());

            Assert.InRange(token.ExpiresAt, before.AddMinutes(59), DateTime.UtcNow.AddMinutes(61));
        }
    }
}
