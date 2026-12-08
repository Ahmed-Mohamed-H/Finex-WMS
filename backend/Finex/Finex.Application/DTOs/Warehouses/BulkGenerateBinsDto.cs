using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record BulkGenerateBinsDto(
     int StartLevel,
     int EndLevel,
     int BinsPerLevel,
     BinRole BinRole,
     int LengthCm,
     int WidthCm,
     int HeightCm,
     long MaxWeightGrams,
     bool AllowMixedSkus,
     bool AllowMixedBatches);
}
