using Finex.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finex.Infrastructure.Persistence.Configurations.Security;

public sealed class HmacReplayNonceConfiguration : IEntityTypeConfiguration<HmacReplayNonce>
{
    public void Configure(EntityTypeBuilder<HmacReplayNonce> builder)
    {
        builder.ToTable("HmacReplayNonces");

        builder.HasKey(n => n.NonceHash);

        builder.Property(n => n.NonceHash)
            .HasColumnType("binary(32)")
            .ValueGeneratedNever();

        builder.Property(n => n.ExpiresAtUtc)
            .HasColumnType("datetime2")
            .IsRequired();

        builder.HasIndex(n => n.ExpiresAtUtc)
            .HasDatabaseName("IX_HmacReplayNonces_ExpiresAtUtc");
    }
}