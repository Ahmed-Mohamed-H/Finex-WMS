using Finex.API.Contracts.Common;
using Finex.API.Observability;
using Finex.Application.DTOs.Products;
using Finex.Application.Interfaces.Products;
using Finex.Domain.Enums.Products;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;

namespace Finex.API.Controllers;

[Route("api/catalog/products")]
public sealed class ProductsController(
    IProductService productService,
    ILogger<ProductsController> logger) : ApiControllerBase
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(PagedResponse<ProductSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<ProductSummaryDto>>> GetAll(
        [FromQuery] int? categoryId = null,
        [FromQuery] ProductStatus? status = null,
        [FromQuery] StorageZoneType? storageZone = null,
        [FromQuery] TrackingMode? trackingMode = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.GetAll",
            ActivityKind.Internal);

        activity?.SetTag("product.category_id", categoryId);
        activity?.SetTag("product.status", status?.ToString());
        activity?.SetTag("pagination.page", page);
        activity?.SetTag("pagination.page_size", pageSize);

        var result = await productService.GetProductsAsync(
            categoryId, status, storageZone, trackingMode, search, page, pageSize, ct);

        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result).Result!;
        }

        var paged = result.Value;
        activity?.SetTag("product.total_count", paged.TotalCount);

        return Ok(PagedResponse<ProductSummaryDto>.Ok(
            paged.Items,
            paged.Page,
            paged.PageSize,
            paged.TotalCount,
            "Products retrieved successfully."));
    }

    [HttpGet("{id:int:min(1)}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDetailsDto>>> GetById(
        int id,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.GetById",
            ActivityKind.Internal);

        activity?.SetTag("product.id", id);

        var result = await productService.GetProductByIdAsync(id, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product details retrieved successfully.");
    }

    [HttpGet("by-sku/{sku}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDetailsDto>>> GetBySku(
        string sku,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.GetBySku",
            ActivityKind.Internal);

        activity?.SetTag("product.sku", sku);

        var result = await productService.GetProductBySkuAsync(sku, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product details retrieved successfully.");
    }

    [HttpGet("by-barcode/{barcode}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductDetailsDto>>> GetByBarcode(
        string barcode,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.GetByBarcode",
            ActivityKind.Internal);

        activity?.SetTag("product.barcode", barcode);

        var result = await productService.GetProductByBarcodeAsync(barcode, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product details retrieved successfully.");
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailsDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProductDetailsDto>>> Create(
        [FromBody] CreateProductDto request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey = null,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.Create",
            ActivityKind.Internal);

        activity?.SetTag("product.sku", request.Sku);
        activity?.SetTag("product.category_id", request.CategoryId);

        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? User.Identity?.Name;

        var result = await productService.CreateProductAsync(request, idempotencyKey, actorId, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);

            logger.LogWarning(
                "Product creation failed for SKU {Sku}. Reason: {ErrorCode}",
                request.Sku,
                result.Error.Code);

            return FromResult(result);
        }

        activity?.SetTag("product.id", result.Value.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value.Id },
            ApiResponse<ProductDetailsDto>.Ok(result.Value, "Product created successfully."));
    }

    [HttpPut("{id:int:min(1)}")]
    [ProducesResponseType(typeof(ApiResponse<ProductDetailsDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<ProductDetailsDto>>> Update(
        int id,
        [FromBody] UpdateProductDto request,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.Update",
            ActivityKind.Internal);

        activity?.SetTag("product.id", id);

        var result = await productService.UpdateProductAsync(id, request, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product updated successfully.");
    }

    [HttpPatch("{id:int:min(1)}/activate")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse>> Activate(
        int id,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.Activate",
            ActivityKind.Internal);

        activity?.SetTag("product.id", id);

        var result = await productService.ActivateProductAsync(id, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product activated successfully.");
    }

    [HttpPatch("{id:int:min(1)}/discontinue")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse>> Discontinue(
        int id,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.Discontinue",
            ActivityKind.Internal);

        activity?.SetTag("product.id", id);

        var result = await productService.DiscontinueProductAsync(id, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product discontinued successfully.");
    }

    [HttpPatch("{id:int:min(1)}/archive")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse>> Archive(
        int id,
        CancellationToken ct = default)
    {
        using var activity = FinexDiagnostics.ActivitySource.StartActivity(
            "ProductsController.Archive",
            ActivityKind.Internal);

        activity?.SetTag("product.id", id);

        var result = await productService.ArchiveProductAsync(id, ct);
        if (result.IsFailure)
        {
            activity?.SetStatus(ActivityStatusCode.Error, result.Error.Code);
            activity?.SetTag("error.code", result.Error.Code);
            return FromResult(result);
        }

        return FromResult(result, "Product archived successfully.");
    }
}