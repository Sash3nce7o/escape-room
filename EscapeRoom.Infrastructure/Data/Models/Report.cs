using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EscapeRoom.Infrastructure.Data.Enums;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Data.Models
{
    public class Report
    {
        public Report()
        {
            this.Id = Guid.NewGuid().ToString();
            this.CreatedAt = DateTime.UtcNow;
        }

        [Key]
        public string Id { get; set; }

        [Required]
        public string ReporterId { get; set; } = string.Empty;
        [ForeignKey(nameof(ReporterId))]
        public virtual User Reporter { get; set; } = null!;

        public ReportTargetType TargetType { get; set; }

        [Required]
        [MaxLength(ReportConstants.TargetIdMaxLength)]
        public string TargetId { get; set; } = string.Empty;

        [Required]
        [MaxLength(ReportConstants.ReasonMaxLength)]
        public string Reason { get; set; } = string.Empty;

        public ReportStatus Status { get; set; } = ReportStatus.Open;

        public DateTime CreatedAt { get; set; }
    }
}
