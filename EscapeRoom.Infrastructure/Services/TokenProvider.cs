using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EscapeRoom.Core.Contracts;
using EscapeRoom.Core.Models.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace EscapeRoom.Infrastructure.Services
{
    public class TokenProvider : ITokenProvider
    {
        private readonly IConfiguration configuration;

        public TokenProvider(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public AuthToken GenerateToken(string userId, string email, string userName, IEnumerable<string> roles)
        {
            string key = configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT signing key is not configured.");

            string issuer = configuration["Jwt:Issuer"] ?? "EscapeRoom.Api";
            string audience = configuration["Jwt:Audience"] ?? "EscapeRoom.Client";
            int expiresMinutes = int.TryParse(configuration["Jwt:ExpiresMinutes"], out int minutes) ? minutes : 60;

            List<Claim> claims = new()
            {
                new Claim(JwtRegisteredClaimNames.Sub, userId),
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, userName)
            };

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(key));
            SigningCredentials credentials = new(securityKey, SecurityAlgorithms.HmacSha256);
            DateTime expiresAt = DateTime.UtcNow.AddMinutes(expiresMinutes);

            JwtSecurityToken token = new(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAt,
                signingCredentials: credentials);

            return new AuthToken
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = expiresAt
            };
        }
    }
}
