using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EscapeRoom.Infrastructure.Data.Models;

namespace EscapeRoom.Infrastructure.Data.Configurations
{
    public class HintUsageConfiguration : IEntityTypeConfiguration<HintUsage>
    {
        public void Configure(EntityTypeBuilder<HintUsage> builder)
        {
            builder.HasOne(hu => hu.GameSession)
                   .WithMany(gs => gs.HintUsages)
                   .HasForeignKey(hu => hu.GameSessionId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(hu => hu.Hint)
                   .WithMany(h => h.HintUsages)
                   .HasForeignKey(hu => hu.HintId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(hu => new { hu.GameSessionId, hu.HintId })
                   .IsUnique();
        }
    }
}
