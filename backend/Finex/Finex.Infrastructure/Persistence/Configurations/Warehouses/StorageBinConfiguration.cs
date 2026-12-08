using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class StorageBinConfiguration : IEntityTypeConfiguration<StorageBin>
    {
        public void Configure(EntityTypeBuilder<StorageBin> builder)
        {
            builder.ToTable("StorageBins", t =>
            {
                t.HasCheckConstraint(
                    "CK_StorageBins_LevelAndBin",
                    "[LevelNumber] >= 1 AND [BinNumber] >= 1");

                t.HasCheckConstraint(
                    "CK_StorageBins_Dimensions",
                    "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");

                t.HasCheckConstraint(
                    "CK_StorageBins_MaxWeight",
                    "[MaxWeightGrams] > 0");

                t.HasCheckConstraint(
                    "CK_StorageBins_WeightCapacity",
                    "[OccupiedWeightGrams] >= 0 AND [ReservedWeightGrams] >= 0 AND ([OccupiedWeightGrams] + [ReservedWeightGrams]) <= [MaxWeightGrams]");

                t.HasCheckConstraint(
                    "CK_StorageBins_VolumeCapacity",
                    "[OccupiedVolumeCm3] >= 0 AND [ReservedVolumeCm3] >= 0 AND ([OccupiedVolumeCm3] + [ReservedVolumeCm3]) <= (CAST([LengthCm] AS bigint) * CAST([WidthCm] AS bigint) * CAST([HeightCm] AS bigint))");

                t.HasCheckConstraint(
                    "CK_StorageBins_BinRole",
                    "[BinRole] IN (1, 2, 3, 4, 5)");

                t.HasCheckConstraint(
                    "CK_StorageBins_Status",
                    "[Status] IN (1, 2, 3, 4)");
            });

            builder.HasKey(b => b.Id);

            builder.Property(b => b.BinCode)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(b => b.LocationBarcode)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(b => b.BinRole)
                .IsRequired();

            builder.Property(b => b.Status)
                .IsRequired();

            builder.Property(b => b.RowVersion)
                .IsRowVersion();

            builder.Ignore(b => b.TotalVolumeCm3);
            builder.Ignore(b => b.AvailableWeightGrams);
            builder.Ignore(b => b.AvailableVolumeCm3);

            builder.HasOne(b => b.WarehouseRack)
                .WithMany(r => r.Bins)
                .HasForeignKey(b => b.WarehouseRackId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(b => b.LocationBarcode)
                .IsUnique();

            builder.HasIndex(b => new { b.WarehouseRackId, b.LevelNumber, b.BinNumber })
                .IsUnique();

            builder.HasIndex(b => new { b.BinRole, b.Status });
        }
    }
}
