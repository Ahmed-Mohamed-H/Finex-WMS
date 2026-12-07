using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class WarehouseAisle
    {
        public int Id { get; set; }

        public int WarehouseZoneId { get; set; }
        public WarehouseZone WarehouseZone { get; set; } = null!;

        public string Code { get; set; } = string.Empty;
        public decimal EntranceDistanceFromDockMeters { get; set; }
        public int AisleWidthCm { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<WarehouseRack> Racks { get; set; } = [];
    }
}
