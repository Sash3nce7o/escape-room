using EscapeRoom.Core.Models.Common;
using EscapeRoom.Infrastructure.Data;
using EscapeRoom.Infrastructure.Data.Enums;
using EscapeRoom.Infrastructure.Data.Models;
using Microsoft.EntityFrameworkCore;
using EscapeRoom.Infrastructure.Services.Admin;

namespace EscapeRoom.Infrastructure.Services.Reports
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext db;

        public ReportService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public async Task<List<ReportResponse>> GetMyReportsAsync(string userId)
        {
            return await db.Reports
                .Where(r => r.ReporterId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReportResponse
                {
                    Id = r.Id,
                    ReporterId = r.ReporterId,
                    ReporterEmail = "",
                    TargetType = r.TargetType,
                    TargetId = r.TargetId,
                    Reason = r.Reason,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<ServiceResult<ReportResponse>> CreateReportAsync(ReportRequest request, string userId)
        {
            var report = new Report
            {
                ReporterId = userId,
                TargetType = (ReportTargetType)request.TargetType,
                TargetId = request.TargetId.Trim(),
                Reason = request.Reason.Trim(),
                Status = ReportStatus.Open,
                CreatedAt = DateTime.UtcNow
            };

            db.Reports.Add(report);
            await db.SaveChangesAsync();

            return ServiceResult<ReportResponse>.Success(MapReport(report));
        }

        public async Task<List<ReportResponse>> GetAllReportsAsync()
        {
            return await db.Reports
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReportResponse
                {
                    Id = r.Id,
                    ReporterId = r.ReporterId,
                    ReporterEmail = "",
                    TargetType = r.TargetType,
                    TargetId = r.TargetId,
                    Reason = r.Reason,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<ServiceResult<bool>> UpdateReportStatusAsync(string reportId, ReportStatus status, string adminId)
        {
            var report = await db.Reports.FirstOrDefaultAsync(r => r.Id == reportId);

            if (report == null)
            {
                return ServiceResult<bool>.Failure("Report not found.");
            }

            report.Status = status;
            await db.SaveChangesAsync();

            return ServiceResult<bool>.Success(true);
        }

        private static ReportResponse MapReport(Report report)
        {
            return new ReportResponse
            {
                Id = report.Id,
                ReporterId = report.ReporterId,
                ReporterEmail = "",
                TargetType = report.TargetType,
                TargetId = report.TargetId,
                Reason = report.Reason,
                Status = report.Status,
                CreatedAt = report.CreatedAt
            };
        }
    }
}
