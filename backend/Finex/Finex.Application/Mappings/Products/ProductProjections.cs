using System.Linq.Expressions;
using Finex.Application.DTOs.Products;
using Finex.Application.Services.Catalog;
using Finex.Domain.Entities.Products;
using Finex.Domain.Enums.Products;
using Finex.Domain.ValueObjects.Products;

namespace Finex.Application.Mappings.Products;

public sealed record ProductSummaryRow(
    int Id,
    string Sku,
    string? UnitBarcode,
    string? CartonBarcode,
    string Name,
    int CategoryId,
    PackagingType PackagingType,
    int PackCapacity,
    StorageZoneType StorageZone,
    TrackingMode TrackingMode,
    ProductStatus Status);

public sealed record ProductDetailsRow(
    int Id,
    string Sku,
    string? UnitBarcode,
    string? CartonBarcode,
    string Name,
    string? Description,
    int CategoryId,
    PhysicalProperties PhysicalProperties,
    Dictionary<string, object?> TechnicalSpecs,
    TrackingMode TrackingMode,
    int? ShelfLifeDays,
    int? MaxStackLayers,
    int? MinStockLevel,
    ProductStatus Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    byte[] RowVersion);

public static class ProductProjections
{
    public static readonly Expression<Func<Product, ProductSummaryRow>> ToSummaryRow =
        p => new ProductSummaryRow(
            p.Id,
            p.Sku,
            p.UnitBarcode,
            p.CartonBarcode,
            p.Name,
            p.CategoryId,
            p.PhysicalProperties.PackagingType,
            p.PhysicalProperties.PackCapacity,
            p.PhysicalProperties.StorageZone,
            p.TrackingMode,
            p.Status);

    public static readonly Expression<Func<Product, ProductDetailsRow>> ToDetailsRow =
        p => new ProductDetailsRow(
            p.Id,
            p.Sku,
            p.UnitBarcode,
            p.CartonBarcode,
            p.Name,
            p.Description,
            p.CategoryId,
            p.PhysicalProperties,
            p.TechnicalSpecs,
            p.TrackingMode,
            p.ShelfLifeDays,
            p.MaxStackLayers,
            p.MinStockLevel,
            p.Status,
            p.CreatedAtUtc,
            p.UpdatedAtUtc,
            p.RowVersion);

    public static ProductSummaryDto HydrateSummary(
        this ProductSummaryRow row,
        IReadOnlyDictionary<int, CategorySnapshotNode> categoriesById)
    {
        categoriesById.TryGetValue(row.CategoryId, out var cat);
        return new ProductSummaryDto(
            row.Id,
            row.Sku,
            row.UnitBarcode,
            row.CartonBarcode,
            row.Name,
            row.CategoryId,
            cat?.Code ?? string.Empty,
            cat?.Name ?? string.Empty,
            row.PackagingType,
            row.PackCapacity,
            row.StorageZone,
            row.TrackingMode,
            row.Status);
    }

    public static ProductDetailsDto HydrateDetails(
        this ProductDetailsRow row,
        IReadOnlyDictionary<int, CategorySnapshotNode> categoriesById)
    {
        categoriesById.TryGetValue(row.CategoryId, out var cat);

        var tempProduct = new Product
        {
            Id = row.Id,
            Sku = row.Sku,
            UnitBarcode = row.UnitBarcode,
            CartonBarcode = row.CartonBarcode,
            Name = row.Name,
            Description = row.Description,
            CategoryId = row.CategoryId,
            PhysicalProperties = row.PhysicalProperties,
            TechnicalSpecs = row.TechnicalSpecs,
            TrackingMode = row.TrackingMode,
            ShelfLifeDays = row.ShelfLifeDays,
            MaxStackLayers = row.MaxStackLayers,
            MinStockLevel = row.MinStockLevel,
            Status = row.Status,
            CreatedAtUtc = row.CreatedAtUtc,
            UpdatedAtUtc = row.UpdatedAtUtc,
            RowVersion = row.RowVersion
        };

        return tempProduct.ToDetailsDtoWithCategory(cat?.Code ?? string.Empty, cat?.Name ?? string.Empty);
    }
}