using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class WarehouseAisleConfiguration : IEntityTypeConfiguration<WarehouseAisle>
    {
        public void Configure(EntityTypeBuilder<WarehouseAisle> builder)
        {
            builder.ToTable("WarehouseAisles", t =>
            {
                t.HasCheckConstraint(
                    "CK_WarehouseAisles_EntranceDistance",
                    "[EntranceDistanceFromDockMeters] >= 0");

                t.HasCheckConstraint(
                    "CK_WarehouseAisles_Width",
                    "[AisleWidthCm] > 0");
            });

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Code)
                .IsRequired()
                .HasMaxLength(5)
                .IsUnicode(false);

            builder.Property(a => a.EntranceDistanceFromDockMeters)
                .HasPrecision(8, 2);

            builder.HasOne(a => a.WarehouseZone)
                .WithMany(z => z.Aisles)
                .HasForeignKey(a => a.WarehouseZoneId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => new { a.WarehouseZoneId, a.Code })
                .IsUnique();
        }
    }
}