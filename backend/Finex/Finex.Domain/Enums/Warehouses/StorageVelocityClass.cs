using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Enums.Warehouses
{
    public enum StorageVelocityClass
    {
        FastA = 1,   // High-turnover items placed closest to docks (ABC - Class A)
        MediumB = 2, // Moderate-turnover items (ABC - Class B)
        SlowC = 3    // Low-turnover items placed in deeper aisles (ABC - Class C)
    }
}
