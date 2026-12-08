using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Warehouses
{
    public sealed record BulkGenerateBinsResultDto(
     int RackId,
     int GeneratedCount,
     IReadOnlyList<StorageBinSummaryDto> Bins);
}
