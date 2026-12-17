using EscapeRoom.Core.Contracts;
using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Models;
using EscapeRoom.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EscapeRoom.Tests.Helpers
{
    public sealed class AuthTestContext : IDisposable
    {
        public const string TestJwtKey = "this-is-a-very-long-test-jwt-signing-key-32bytes!";

        private readonly SqliteTestDatabase database;
        private readonly ServiceProvider provider;
        private readonly IServiceScope scope;

        public AuthTestContext()
        {
            database = new SqliteTestDatabase();

            Dictionary<string, string?> settings = new()
            {
                ["Jwt:Key"] = TestJwtKey,
                ["Jwt:Issuer"] = "EscapeRoom.Api",
                ["Jwt:Audience"] = "EscapeRoom.Client",
                ["Jwt:ExpiresMinutes"] = "60"
            };

            ServiceCollection services = new();
            services.AddSingleton<IConfiguration>(new TestConfiguration(settings));
            services.AddScoped(_ => database.CreateContext());
            services.AddIdentityCore<User>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();
            services.AddScoped<ITokenProvider, TokenProvider>();
            services.AddScoped<IAuthService, AuthService>();

            provider = services.BuildServiceProvider();
            scope = provider.CreateScope();

            UserManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            RoleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            AuthService = scope.ServiceProvider.GetRequiredService<IAuthService>();

            RoleManager.CreateAsync(new IdentityRole("Player")).GetAwaiter().GetResult();
            RoleManager.CreateAsync(new IdentityRole("Author")).GetAwaiter().GetResult();
            RoleManager.CreateAsync(new IdentityRole("Admin")).GetAwaiter().GetResult();
        }

        public UserManager<User> UserManager { get; }

        public RoleManager<IdentityRole> RoleManager { get; }

        public IAuthService AuthService { get; }

        public void Dispose()
        {
            scope.Dispose();
            provider.Dispose();
            database.Dispose();
        }
    }
}
