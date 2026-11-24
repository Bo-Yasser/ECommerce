using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Identity;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        BaseEntityConfiguration.Configure(builder);

        builder.HasKey(r => r.Id);

        builder.Property(r => r.TokenHash)
            .IsRequired()
            .HasMaxLength(RefreshToken.MaxTokenHashLength);

        builder.Property(token => token.RowVersion)
            .IsRowVersion();

        builder.HasOne<ApplicationUser>()
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(r => r.UserId);

        builder.HasIndex(r => r.TokenHash)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(r => new { r.UserId, r.SessionId });
    }
}
