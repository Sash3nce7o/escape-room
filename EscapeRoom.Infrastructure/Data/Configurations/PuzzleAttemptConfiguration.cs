using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EscapeRoom.Infrastructure.Data.Models;

namespace EscapeRoom.Infrastructure.Data.Configurations
{
    public class PuzzleAttemptConfiguration : IEntityTypeConfiguration<PuzzleAttempt>
    {
        public void Configure(EntityTypeBuilder<PuzzleAttempt> builder)
        {
            builder.HasOne(pa => pa.GameSession)
                   .WithMany(gs => gs.Attempts)
                   .HasForeignKey(pa => pa.GameSessionId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pa => pa.Puzzle)
                   .WithMany(p => p.Attempts)
                   .HasForeignKey(pa => pa.PuzzleId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(pa => new { pa.GameSessionId, pa.PuzzleId });
        }
    }
}
