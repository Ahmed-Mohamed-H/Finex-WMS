using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Infrastructure.Persistence.Configurations.Warehouses
{
    public sealed class StockTransferItemConfiguration : IEntityTypeConfiguration<StockTransferItem>
    {
        public void Configure(EntityTypeBuilder<StockTransferItem> builder)
        {
            builder.ToTable("StockTransferItems", t =>
            {
                t.HasCheckConstraint(
                    "CK_StockTransferItems_Quantities",
                    "[DispatchedQuantity] > 0 AND [ReceivedQuantity] >= 0 AND [DamagedOrMissingQuantity] >= 0 AND ([ReceivedQuantity] + [DamagedOrMissingQuantity]) <= [DispatchedQuantity]");

                t.HasCheckConstraint(
                    "CK_StockTransferItems_Dates",
                    "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");
            });

            builder.HasKey(i => i.Id);

            builder.Property(i => i.BatchNumber)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(x => x.BatchNumber)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            builder.Ignore(i => i.PendingQuantity);

            builder.HasOne(i => i.StockTransferOrder)
                .WithMany(o => o.Items)
                .HasForeignKey(i => i.StockTransferOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.Product)
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.SsccBarcode)
                .WithMany()
                .HasForeignKey(i => i.SsccBarcodeId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(i => i.SourceBin)
                .WithMany()
                .HasForeignKey(i => i.SourceBinId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(i => new { i.StockTransferOrderId, i.ProductId });

            builder.HasIndex(i => i.SsccBarcodeId)
                .HasFilter("[SsccBarcodeId] IS NOT NULL");
        }
    }
}
