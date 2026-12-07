using Finex.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class StockTransferItem
    {
        public int Id { get; set; }

        public int StockTransferOrderId { get; set; }
        public StockTransferOrder StockTransferOrder { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int? SsccBarcodeId { get; set; }
        public ProducedLineSsccBarcode? SsccBarcode { get; set; }

        public int SourceBinId { get; set; }
        public StorageBin SourceBin { get; set; } = null!;

        public string BatchNumber { get; set; } = string.Empty;
        public DateOnly ProductionDate { get; set; }
        public DateOnly? ExpiryDate { get; set; }

        public int DispatchedQuantity { get; set; }
        public int ReceivedQuantity { get; set; }
        public int DamagedOrMissingQuantity { get; set; }

        public int PendingQuantity => DispatchedQuantity - ReceivedQuantity - DamagedOrMissingQuantity;
    }
}
