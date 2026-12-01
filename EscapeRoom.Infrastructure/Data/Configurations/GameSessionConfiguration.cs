using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EscapeRoom.Infrastructure.Data.Models;

namespace EscapeRoom.Infrastructure.Data.Configurations
{
    public class GameSessionConfiguration : IEntityTypeConfiguration<GameSession>
    {
        public void Configure(EntityTypeBuilder<GameSession> builder)
        {
            builder.HasOne(gs => gs.Game)
                   .WithMany(g => g.Sessions)
                   .HasForeignKey(gs => gs.GameId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(gs => gs.Player)
                   .WithMany(u => u.Sessions)
                   .HasForeignKey(gs => gs.PlayerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(gs => gs.Team)
                   .WithMany(t => t.Sessions)
                   .HasForeignKey(gs => gs.TeamId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(gs => new { gs.GameId, gs.Status });
            builder.HasIndex(gs => gs.PlayerId);
            builder.HasIndex(gs => gs.TeamId);
        }
    }
}
