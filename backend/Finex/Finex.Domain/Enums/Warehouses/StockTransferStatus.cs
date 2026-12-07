using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Enums.Warehouses
{
    public enum StockTransferStatus
    {
        Draft = 1,
        Allocated = 2,
        InTransit = 3,
        PartiallyReceived = 4,
        Completed = 5,
        Cancelled = 6
    }
}
