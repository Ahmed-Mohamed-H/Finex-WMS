using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class WarehouseZoneConfiguration : IEntityTypeConfiguration<WarehouseZone>
    {
        public void Configure(EntityTypeBuilder<WarehouseZone> builder)
        {
            builder.ToTable("WarehouseZones", t =>
            {
                t.HasCheckConstraint(
                    "CK_WarehouseZones_ZoneType",
                    "[ZoneType] IN (1, 2, 3, 4, 5, 6)");

                t.HasCheckConstraint(
                    "CK_WarehouseZones_VelocityClass",
                    "[VelocityClass] IN (1, 2, 3)");
            });

            builder.HasKey(z => z.Id);

            builder.Property(z => z.Code)
                .IsRequired()
                .HasMaxLength(5);

            builder.Property(z => z.Name)
                .IsRequired()
                .HasMaxLength(120);

            builder.Property(z => z.ZoneType)
                .IsRequired();

            builder.Property(z => z.VelocityClass)
                .IsRequired();

            builder.HasOne(z => z.Warehouse)
                .WithMany(w => w.Zones)
                .HasForeignKey(z => z.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(z => new { z.WarehouseId, z.Code })
                .IsUnique();

            builder.HasIndex(z => new { z.WarehouseId, z.ZoneType, z.VelocityClass });
        }
    }
}
