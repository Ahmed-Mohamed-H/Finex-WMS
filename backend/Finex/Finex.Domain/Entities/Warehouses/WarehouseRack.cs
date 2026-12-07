using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class WarehouseRack
    {
        public int Id { get; set; }

        public int WarehouseAisleId { get; set; }
        public WarehouseAisle WarehouseAisle { get; set; } = null!;

        public string Code { get; set; } = string.Empty;
        public RackSide Side { get; set; } = RackSide.Left;
        public decimal TotalDistanceFromDockMeters { get; set; }
        public long MaxLoadWeightGrams { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<StorageBin> Bins { get; set; } = [];
    }
}
