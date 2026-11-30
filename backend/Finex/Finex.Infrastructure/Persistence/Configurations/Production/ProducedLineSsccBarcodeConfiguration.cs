using Finex.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finex.Infrastructure.Persistence.Configurations.Production;

public sealed class ProducedLineSsccBarcodeConfiguration : IEntityTypeConfiguration<ProducedLineSsccBarcode>
{
    public void Configure(EntityTypeBuilder<ProducedLineSsccBarcode> builder)
    {
        builder.ToTable("ProducedLineSsccBarcodes", table =>
        {
            table.HasCheckConstraint(
                "CK_ProducedLineSsccBarcodes_ValidUnitsQuantity",
                "[UnitsQuantity] >= 1");

            table.HasCheckConstraint(
                "CK_ProducedLineSsccBarcodes_NoSelfParent",
                "[ParentSsccId] IS NULL OR [ParentSsccId] <> [Id]");

            table.HasCheckConstraint(
                "CK_ProducedLineSsccBarcodes_PalletIsRoot",
                "[UnitType] <> 'Pallet' OR [ParentSsccId] IS NULL");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SsccBarcode)
            .HasMaxLength(20)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(x => x.UnitType)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.UnitsQuantity)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasOne(x => x.ParentSscc)
            .WithMany(x => x.ChildContainers)
            .HasForeignKey(x => x.ParentSsccId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.SsccBarcode)
            .IsUnique()
            .HasFilter("[IsActive] = 1")
            .HasDatabaseName("UX_ProducedLineSsccBarcodes_ActiveSscc");

        builder.HasIndex(x => x.ParentSsccId)
            .HasFilter("[ParentSsccId] IS NOT NULL")
            .HasDatabaseName("IX_ProducedLineSsccBarcodes_ParentSsccId");

        builder.HasIndex(x => new { x.ProducedLineId, x.ParentSsccId })
            .HasDatabaseName("IX_ProducedLineSsccBarcodes_ProducedLineId_ParentSsccId");
    }
}