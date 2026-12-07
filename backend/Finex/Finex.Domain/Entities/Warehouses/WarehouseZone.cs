using Finex.Domain.Enums.Products;
using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class WarehouseZone
    {
        public int Id { get; set; }

        public int WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; } = null!;

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public StorageZoneType ZoneType { get; set; } = StorageZoneType.AmbientDry;
        public StorageVelocityClass VelocityClass { get; set; } = StorageVelocityClass.FastA;
        public bool IsActive { get; set; } = true;

        public ICollection<WarehouseAisle> Aisles { get; set; } = [];
    }
}
