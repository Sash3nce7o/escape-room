using System.ComponentModel.DataAnnotations;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Services.Reports
{
    public class ReportRequest
    {
        [Required]
        [Range(0, 1)]
        public int TargetType { get; set; }

        [Required]
        [MaxLength(ReportConstants.TargetIdMaxLength)]
        public string TargetId { get; set; } = string.Empty;

        [Required]
        [MaxLength(ReportConstants.ReasonMaxLength)]
        public string Reason { get; set; } = string.Empty;
    }
}
