using Finex.Application.Common.Models;
using Finex.Application.Common.Results;
using Finex.Application.DTOs.Products;
using Finex.Domain.Enums.Products;

namespace Finex.Application.Interfaces.Products;

public interface IProductService
{
    Task<Result<PagedData<ProductSummaryDto>>> GetProductsAsync(
        int? categoryId = null,
        ProductStatus? status = null,
        StorageZoneType? storageZone = null,
        TrackingMode? trackingMode = null,
        string? search = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    Task<Result<ProductDetailsDto>> GetProductByIdAsync(int id, CancellationToken ct = default);

    Task<Result<ProductDetailsDto>> GetProductBySkuAsync(string sku, CancellationToken ct = default);

    Task<Result<ProductDetailsDto>> GetProductByBarcodeAsync(string barcode, CancellationToken ct = default);

    Task<Result<ProductDetailsDto>> CreateProductAsync(
        CreateProductDto dto,
        string? idempotencyKey = null,
        string? actorId = null,
        CancellationToken ct = default);

    Task<Result<ProductDetailsDto>> UpdateProductAsync(
        int id,
        UpdateProductDto dto,
        CancellationToken ct = default);

    Task<Result> ActivateProductAsync(int id, CancellationToken ct = default);

    Task<Result> DiscontinueProductAsync(int id, CancellationToken ct = default);

    Task<Result> ArchiveProductAsync(int id, CancellationToken ct = default);
}