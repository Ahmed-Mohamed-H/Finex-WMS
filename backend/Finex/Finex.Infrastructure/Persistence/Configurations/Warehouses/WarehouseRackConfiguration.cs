using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class WarehouseRackConfiguration : IEntityTypeConfiguration<WarehouseRack>
    {
        public void Configure(EntityTypeBuilder<WarehouseRack> builder)
        {
            builder.ToTable("WarehouseRacks", t =>
            {
                t.HasCheckConstraint(
                    "CK_WarehouseRacks_Side",
                    "[Side] IN (1, 2)");

                t.HasCheckConstraint(
                    "CK_WarehouseRacks_TotalDistance",
                    "[TotalDistanceFromDockMeters] >= 0");

                t.HasCheckConstraint(
                    "CK_WarehouseRacks_MaxLoadWeight",
                    "[MaxLoadWeightGrams] > 0");
            });

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Code)
                .IsRequired()
                .HasMaxLength(5);

            builder.Property(r => r.Side)
                .IsRequired();

            builder.Property(r => r.TotalDistanceFromDockMeters)
                .HasPrecision(8, 2);

            builder.HasOne(r => r.WarehouseAisle)
                .WithMany(a => a.Racks)
                .HasForeignKey(r => r.WarehouseAisleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(r => new { r.WarehouseAisleId, r.Code })
                .IsUnique();
        }
    }
}
