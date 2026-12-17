using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.Reports
{
    public interface IReportService
    {
        Task<List<ReportResponse>> GetMyReportsAsync(string userId);

        Task<ServiceResult<ReportResponse>> CreateReportAsync(ReportRequest request, string userId);

        Task<List<ReportResponse>> GetAllReportsAsync();

        Task<ServiceResult<bool>> UpdateReportStatusAsync(string reportId, ReportStatus status, string adminId);
    }
}
