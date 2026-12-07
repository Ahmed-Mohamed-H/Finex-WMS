using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Enums.Warehouses
{
    public enum WarehouseType
    {
        PlantBuffer = 1,        // On-site staging buffer attached to a manufacturing plant
        DistributionCenter = 2  // Regional storage and order fulfillment warehouse
    }
}
