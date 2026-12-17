using System.Security.Claims;
using System.Text;
using EscapeRoom.Core.Contracts;
using EscapeRoom.Infrastructure.Services;
using EscapeRoom.Infrastructure.Services.Admin;
using EscapeRoom.Infrastructure.Services.AnswerCheckers;
using EscapeRoom.Infrastructure.Services.Categories;
using EscapeRoom.Infrastructure.Services.GameSessions;
using EscapeRoom.Infrastructure.Services.Games;
using EscapeRoom.Infrastructure.Services.Hints;
using EscapeRoom.Infrastructure.Services.Leaderboard;
using EscapeRoom.Infrastructure.Services.Puzzles;
using EscapeRoom.Infrastructure.Services.Reports;
using EscapeRoom.Infrastructure.Services.Teams;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace EscapeRoom.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenProvider, TokenProvider>();
            services.AddScoped<IScoringService, ScoringService>();
            services.AddSingleton(TimeProvider.System);
            services.AddScoped<IGameSessionService, GameSessionService>();
            services.AddScoped<IGameService, GameService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IPuzzleService, PuzzleService>();
            services.AddScoped<IHintService, HintService>();
            services.AddScoped<ITeamService, TeamService>();
            services.AddScoped<ILeaderboardService, LeaderboardService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddSingleton<IAnswerChecker, ExactMatchAnswerChecker>();
            services.AddSingleton<IAnswerChecker, CaseInsensitiveAnswerChecker>();
            services.AddSingleton<IAnswerChecker, NumericAnswerChecker>();
            services.AddSingleton<IAnswerChecker, NormalizedTextAnswerChecker>();
            services.AddSingleton<IAnswerCheckerResolver, AnswerCheckerResolver>();

            return services;
        }

        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            string key = configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT signing key is not configured.");
            string issuer = configuration["Jwt:Issuer"] ?? "EscapeRoom.Api";
            string audience = configuration["Jwt:Audience"] ?? "EscapeRoom.Client";

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };
            });

            return services;
        }

        public static IServiceCollection AddCorsConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            string[] origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                ?? new[] { "http://localhost:5173" };

            services.AddCors(options =>
            {
                options.AddPolicy("Client", policy =>
                {
                    policy.WithOrigins(origins)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            return services;
        }
    }
}
