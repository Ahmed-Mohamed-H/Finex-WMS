using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
    {
        public void Configure(EntityTypeBuilder<Warehouse> builder)
        {
            builder.ToTable("Warehouses", t =>
            {
                t.HasCheckConstraint(
                    "CK_Warehouses_OperatingHours",
                    "[OperatingEndTime] <> [OperatingStartTime]");

                t.HasCheckConstraint(
                    "CK_Warehouses_WarehouseType",
                    "[WarehouseType] IN (1, 2)");

                t.HasCheckConstraint(
                    "CK_Warehouses_PlantBufferLinkage",
                    "([WarehouseType] = 1 AND [PlantCode] IS NOT NULL) OR ([WarehouseType] = 2 AND [PlantCode] IS NULL)");

                t.HasCheckConstraint(
                    "CK_Warehouses_Status",
                    "[Status] IN (1, 2, 3)");

                t.HasCheckConstraint(
                    "CK_Warehouses_Latitude",
                    "[Latitude] >= -90 AND [Latitude] <= 90");

                t.HasCheckConstraint(
                    "CK_Warehouses_Longitude",
                    "[Longitude] >= -180 AND [Longitude] <= 180");
            });

            builder.HasKey(w => w.Id);

            builder.Property(w => w.Code)
                .IsRequired()
                .HasMaxLength(15);

            builder.Property(w => w.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(w => w.WarehouseType)
                .IsRequired();

            builder.Property(w => w.PlantCode)
                .HasMaxLength(30);

            builder.Property(w => w.Governorate)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(w => w.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(w => w.Address)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(w => w.Latitude)
                .HasPrecision(10, 8);

            builder.Property(w => w.Longitude)
                .HasPrecision(11, 8);

            builder.Property(w => w.OperatingStartTime)
                .IsRequired();

            builder.Property(w => w.OperatingEndTime)
                .IsRequired();

            builder.Property(w => w.Status)
                .IsRequired();

            builder.Property(w => w.RowVersion)
                .IsRowVersion();

            builder.Ignore(w => w.IsOperational);

            builder.HasIndex(w => w.Code)
                .IsUnique();

            builder.HasIndex(w => w.PlantCode)
                .IsUnique()
                .HasFilter("[PlantCode] IS NOT NULL");

            builder.HasIndex(w => new { w.Governorate, w.Status });
        }
    }
}
