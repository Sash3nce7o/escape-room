using EscapeRoom.Core.Models.Common;

namespace EscapeRoom.Infrastructure.Services.Teams
{
    public interface ITeamService
    {
        Task<List<TeamResponse>> GetMyTeamsAsync(string userId);

        Task<ServiceResult<TeamResponse>> CreateTeamAsync(TeamRequest request, string userId);

        Task<ServiceResult<bool>> JoinTeamAsync(string joinCode, string userId);

        Task<ServiceResult<bool>> LeaveTeamAsync(string teamId, string userId);

        Task<ServiceResult<bool>> DeleteTeamAsync(string teamId, string userId, bool isAdmin);
    }
}
