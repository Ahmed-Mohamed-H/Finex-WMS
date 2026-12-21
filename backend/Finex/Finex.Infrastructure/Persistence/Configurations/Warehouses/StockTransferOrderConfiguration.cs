using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class StockTransferOrderConfiguration : IEntityTypeConfiguration<StockTransferOrder>
    {
        public void Configure(EntityTypeBuilder<StockTransferOrder> builder)
        {
            builder.ToTable("StockTransferOrders", t =>
            {
                t.HasCheckConstraint(
                    "CK_StockTransferOrders_DifferentWarehouses",
                    "[SourceWarehouseId] <> [DestinationWarehouseId]");

                t.HasCheckConstraint(
                    "CK_StockTransferOrders_Status",
                    "[Status] IN (1, 2, 3, 4, 5, 6)");

                t.HasCheckConstraint(
                    "CK_StockTransferOrders_ArrivalSequence",
                    "[ActualArrivalUtc] IS NULL OR [DispatchedAtUtc] IS NULL OR [ActualArrivalUtc] >= [DispatchedAtUtc]");
            });

            builder.HasKey(o => o.Id);

            builder.Property(o => o.TransferNumber)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(o => o.Status)
                .IsRequired();

            builder.Property(o => o.DispatchedByUserId)
                .HasMaxLength(450);

            builder.Property(o => o.ReceivedByUserId)
                .HasMaxLength(450);

            builder.Property(o => o.RowVersion)
                .IsRowVersion();
            builder.Property(o => o.TransferNumber)
                .IsRequired()
                .HasMaxLength(30)
                .IsUnicode(false);
            builder.HasOne(o => o.SourceWarehouse)
                .WithMany()
                .HasForeignKey(o => o.SourceWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.DestinationWarehouse)
                .WithMany()
                .HasForeignKey(o => o.DestinationWarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(o => o.TransferNumber)
                .IsUnique();

            builder.HasIndex(o => new { o.DestinationWarehouseId, o.Status });

            builder.HasIndex(o => new { o.SourceWarehouseId, o.Status });

            builder.HasIndex(o => o.TripId)
                .HasFilter("[TripId] IS NOT NULL");
        }
    }
}
