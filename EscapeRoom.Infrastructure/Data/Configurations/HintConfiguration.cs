using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EscapeRoom.Infrastructure.Data.Models;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Data.Configurations
{
    public class HintConfiguration : IEntityTypeConfiguration<Hint>
    {
        public void Configure(EntityTypeBuilder<Hint> builder)
        {
            builder.Property(h => h.Text)
                   .IsRequired()
                   .HasMaxLength(HintConstants.TextMaxLength);

            builder.HasOne(h => h.Puzzle)
                   .WithMany(p => p.Hints)
                   .HasForeignKey(h => h.PuzzleId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(h => new { h.PuzzleId, h.Order })
                   .IsUnique();
        }
    }
}
