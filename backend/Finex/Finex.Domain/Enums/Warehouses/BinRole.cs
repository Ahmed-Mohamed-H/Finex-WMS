using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Enums.Warehouses
{
    public enum BinRole
    {
        PalletReserve = 1,   // Upper rack levels for full closed pallets
        CartonPicking = 2,   // Ground/accessible levels for order picking
        BulkFloor = 3,       // Open floor slots for oversized pallets or hazardous drums
        ReceivingDock = 4,   // Inbound staging area from production or transfers
        DispatchStaging = 5  // Outbound lanes for CVRP truck loading
    }
}
