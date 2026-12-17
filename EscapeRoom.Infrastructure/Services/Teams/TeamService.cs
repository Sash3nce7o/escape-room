using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace EscapeRoom.Infrastructure.Services.Teams
{
    public class TeamService : ITeamService
    {
        private readonly ApplicationDbContext db;

        public TeamService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public async Task<List<TeamResponse>> GetMyTeamsAsync(string userId)
        {
            return await db.TeamMembers
                .Where(tm => tm.UserId == userId)
                .Include(tm => tm.Team).ThenInclude(t => t.Members)
                .Select(tm => new TeamResponse
                {
                    Id = tm.Team.Id,
                    Name = tm.Team.Name,
                    JoinCode = tm.Team.JoinCode,
                    CreatedAt = tm.Team.CreatedAt,
                    MemberCount = tm.Team.Members.Count,
                    IsOwner = false
                })
                .ToListAsync();
        }

        public async Task<ServiceResult<TeamResponse>> CreateTeamAsync(TeamRequest request, string userId)
        {
            if (await db.Teams.AnyAsync(t => t.JoinCode == request.JoinCode.Trim()))
            {
                return ServiceResult<TeamResponse>.Failure("Join code already exists.");
            }

            var team = new Team
            {
                Name = request.Name.Trim(),
                JoinCode = request.JoinCode.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            db.Teams.Add(team);
            await db.SaveChangesAsync();

            var member = new TeamMember
            {
                TeamId = team.Id,
                UserId = userId,
                JoinedAt = DateTime.UtcNow
            };

            db.TeamMembers.Add(member);
            await db.SaveChangesAsync();

            return ServiceResult<TeamResponse>.Success(new TeamResponse
            {
                Id = team.Id,
                Name = team.Name,
                JoinCode = team.JoinCode,
                CreatedAt = team.CreatedAt,
                MemberCount = 1,
                IsOwner = true
            });
        }

        public async Task<ServiceResult<bool>> JoinTeamAsync(string joinCode, string userId)
        {
            var team = await db.Teams.FirstOrDefaultAsync(t => t.JoinCode == joinCode.Trim());

            if (team == null)
            {
                return ServiceResult<bool>.Failure("Invalid join code.");
            }

            if (await db.TeamMembers.AnyAsync(tm => tm.TeamId == team.Id && tm.UserId == userId))
            {
                return ServiceResult<bool>.Failure("You are already a member of this team.");
            }

            var member = new TeamMember
            {
                TeamId = team.Id,
                UserId = userId,
                JoinedAt = DateTime.UtcNow
            };

            db.TeamMembers.Add(member);
            await db.SaveChangesAsync();

            return ServiceResult<bool>.Success(true);
        }

        public async Task<ServiceResult<bool>> LeaveTeamAsync(string teamId, string userId)
        {
            var member = await db.TeamMembers.FirstOrDefaultAsync(tm => tm.TeamId == teamId && tm.UserId == userId);

            if (member == null)
            {
                return ServiceResult<bool>.Failure("You are not a member of this team.");
            }

            db.TeamMembers.Remove(member);
            await db.SaveChangesAsync();

            return ServiceResult<bool>.Success(true);
        }

        public async Task<ServiceResult<bool>> DeleteTeamAsync(string teamId, string userId, bool isAdmin)
        {
            var team = await db.Teams.FirstOrDefaultAsync(t => t.Id == teamId);

            if (team == null)
            {
                return ServiceResult<bool>.Failure("Team not found.");
            }

            if (!isAdmin)
            {
                var member = await db.TeamMembers.FirstOrDefaultAsync(tm => tm.TeamId == teamId && tm.UserId == userId);
                if (member == null)
                {
                    return ServiceResult<bool>.Failure("You are not a member of this team.");
                }
            }

            db.Teams.Remove(team);
            await db.SaveChangesAsync();

            return ServiceResult<bool>.Success(true);
        }
    }
}
