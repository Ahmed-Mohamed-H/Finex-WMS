using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class Warehouse
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public WarehouseType WarehouseType { get; set; } = WarehouseType.DistributionCenter;
        public string? PlantCode { get; set; }

        public string Governorate { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        public TimeOnly OperatingStartTime { get; set; }
        public TimeOnly OperatingEndTime { get; set; }

        public WarehouseStatus Status { get; set; } = WarehouseStatus.Active;

        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAtUtc { get; set; }
        public byte[] RowVersion { get; set; } = [];

        public ICollection<WarehouseZone> Zones { get; set; } = [];

        public bool IsOperational => Status == WarehouseStatus.Active;
    }
}
