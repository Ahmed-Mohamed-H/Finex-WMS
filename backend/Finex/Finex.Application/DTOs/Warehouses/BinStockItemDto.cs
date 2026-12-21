using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record BinStockItemDto(
        int Id,
        int ProductId,
        string ProductSku,
        string ProductName,
        int? SsccBarcodeId,
        string BatchNumber,
        DateOnly ProductionDate,
        DateOnly? ExpiryDate,
        int Quantity,
        int AllocatedQuantity,
        int AvailableQuantity,
        string? SsccCode = null,
        string RowVersion = "");
}