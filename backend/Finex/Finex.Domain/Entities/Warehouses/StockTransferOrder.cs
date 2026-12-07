using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class StockTransferOrder
    {
        public int Id { get; set; }

        public string TransferNumber { get; set; } = string.Empty;

        public int SourceWarehouseId { get; set; }
        public Warehouse SourceWarehouse { get; set; } = null!;

        public int DestinationWarehouseId { get; set; }
        public Warehouse DestinationWarehouse { get; set; } = null!;

        public int? TripId { get; set; }

        public StockTransferStatus Status { get; set; } = StockTransferStatus.Draft;

        public DateTimeOffset? DispatchedAtUtc { get; set; }
        public DateTimeOffset? EstimatedArrivalUtc { get; set; }
        public DateTimeOffset? ActualArrivalUtc { get; set; }

        public string? DispatchedByUserId { get; set; }
        public string? ReceivedByUserId { get; set; }

        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAtUtc { get; set; }
        public byte[] RowVersion { get; set; } = [];

        public ICollection<StockTransferItem> Items { get; set; } = [];
    }
}
