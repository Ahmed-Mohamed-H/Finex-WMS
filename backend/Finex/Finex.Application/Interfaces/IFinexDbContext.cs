using Finex.Domain.Entities;
using Finex.Domain.Entities.Catalog;
using Finex.Domain.Entities.Production;
using Finex.Domain.Entities.Products;
using Finex.Domain.Entities.Warehouses;
using Microsoft.EntityFrameworkCore;

namespace Finex.Application.Interfaces;

public interface IFinexDbContext
{
    DbSet<ShiftProductionReport> ShiftProductionReports { get; }
    DbSet<ProducedLine> ProducedLines { get; }
    DbSet<ProducedLineSsccBarcode> ProducedLineSsccBarcodes { get; }
    DbSet<ProductCategory> ProductCategories { get; }
    DbSet<Product> Products { get; }
    DbSet<Warehouse> Warehouses { get; }
    DbSet<WarehouseZone> WarehouseZones { get; }
    DbSet<WarehouseAisle> WarehouseAisles { get; }
    DbSet<WarehouseRack> WarehouseRacks { get; }
    DbSet<StorageBin> StorageBins { get; }
    DbSet<BinStockItem> BinStockItems { get; }
    DbSet<StockTransferOrder> StockTransferOrders { get; }
    DbSet<StockTransferItem> StockTransferItems { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default);

    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken cancellationToken = default);

    Task<List<ProductCategory>> GetCategoryAncestorsAsync(
    int categoryId,
    int maxDepth,
    CancellationToken ct = default);

    Task<List<ProductCategory>> GetCategorySubtreeAsync(
        int rootCategoryId,
        int maxDepth,
        CancellationToken ct = default);

    Task<int> CountProductsWithAttributeKeyAsync(
    IReadOnlyCollection<int> categoryIds,
    string attributeKey,
    CancellationToken ct = default);

    Task<int> CountProductsWithAttributeValueAsync(
        IReadOnlyCollection<int> categoryIds,
        string attributeKey,
        string attributeValue,
        CancellationToken ct = default);

    Task<bool> AcquireRackWriteLockAsync(int rackId, CancellationToken ct = default);
}