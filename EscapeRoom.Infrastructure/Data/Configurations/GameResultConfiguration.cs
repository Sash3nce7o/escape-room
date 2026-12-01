using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EscapeRoom.Infrastructure.Data.Models;

namespace EscapeRoom.Infrastructure.Data.Configurations
{
    public class GameResultConfiguration : IEntityTypeConfiguration<GameResult>
    {
        public void Configure(EntityTypeBuilder<GameResult> builder)
        {
            builder.HasOne(gr => gr.GameSession)
                   .WithOne(gs => gs.Result)
                   .HasForeignKey<GameResult>(gr => gr.GameSessionId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
