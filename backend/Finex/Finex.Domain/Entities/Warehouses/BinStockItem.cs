using Finex.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class BinStockItem
    {
        public int Id { get; set; }

        public int StorageBinId { get; set; }
        public StorageBin StorageBin { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int? SsccBarcodeId { get; set; }
        public ProducedLineSsccBarcode? SsccBarcode { get; set; }

        public string BatchNumber { get; set; } = string.Empty;
        public DateOnly ProductionDate { get; set; }
        public DateOnly? ExpiryDate { get; set; }

        public int Quantity { get; set; }
        public int AllocatedQuantity { get; set; }

        public byte[] RowVersion { get; set; } = [];

        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAtUtc { get; set; }

        public int AvailableQuantity => Quantity - AllocatedQuantity;
    }
}