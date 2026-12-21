using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class BinStockItemConfiguration : IEntityTypeConfiguration<BinStockItem>
    {
        public void Configure(EntityTypeBuilder<BinStockItem> builder)
        {
            builder.ToTable("BinStockItems", t =>
            {
                t.HasCheckConstraint(
                    "CK_BinStockItems_Quantities",
                    "[Quantity] > 0 AND [AllocatedQuantity] >= 0 AND [AllocatedQuantity] <= [Quantity]");

                t.HasCheckConstraint(
                    "CK_BinStockItems_Dates",
                    "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");
            });

            builder.HasKey(s => s.Id);

            builder.Property(s => s.BatchNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(s => s.RowVersion)
                .IsRowVersion();

            builder.Ignore(s => s.AvailableQuantity);

            builder.HasOne(s => s.StorageBin)
                .WithMany(b => b.StockItems)
                .HasForeignKey(s => s.StorageBinId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Product)
                .WithMany()
                .HasForeignKey(s => s.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.SsccBarcode)
                .WithMany()
                .HasForeignKey(s => s.SsccBarcodeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(s => new { s.ProductId, s.ExpiryDate });

            builder.HasIndex(s => new { s.StorageBinId, s.ProductId });

            builder.HasIndex(s => s.SsccBarcodeId)
                .IsUnique()
                .HasFilter("[SsccBarcodeId] IS NOT NULL");
        }
    }
}