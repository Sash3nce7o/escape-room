using EscapeRoom.Infrastructure.Data.Enums;

namespace EscapeRoom.Infrastructure.Services.Reports
{
    public class ReportResponse
    {
        public string Id { get; set; } = string.Empty;

        public string ReporterId { get; set; } = string.Empty;

        public string ReporterEmail { get; set; } = string.Empty;

        public ReportTargetType TargetType { get; set; }

        public string TargetId { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public ReportStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
