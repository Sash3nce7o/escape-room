using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EscapeRoom.Infrastructure.Data.Models;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Data.Configurations
{
    public class ReportConfiguration : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
            builder.Property(r => r.TargetId)
                   .IsRequired()
                   .HasMaxLength(ReportConstants.TargetIdMaxLength);

            builder.Property(r => r.Reason)
                   .IsRequired()
                   .HasMaxLength(ReportConstants.ReasonMaxLength);

            builder.HasOne(r => r.Reporter)
                   .WithMany(u => u.ReportsSubmitted)
                   .HasForeignKey(r => r.ReporterId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(r => new { r.Status, r.CreatedAt });
        }
    }
}
