using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EscapeRoom.Infrastructure.Data.Models;
using static EscapeRoom.Infrastructure.Data.Constants.DbConstants;

namespace EscapeRoom.Infrastructure.Data.Configurations
{
    public class TeamConfiguration : IEntityTypeConfiguration<Team>
    {
        public void Configure(EntityTypeBuilder<Team> builder)
        {
            builder.Property(t => t.Name)
                   .IsRequired()
                   .HasMaxLength(TeamConstants.NameMaxLength);

            builder.Property(t => t.JoinCode)
                   .IsRequired()
                   .HasMaxLength(TeamConstants.JoinCodeMaxLength);

            builder.HasIndex(t => t.JoinCode)
                   .IsUnique();

            builder.Property(t => t.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
