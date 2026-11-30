using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Production
{
    public sealed record ProducedContainerDetailsDto(
      int Id,
      string SsccBarcode,
      PackagingType UnitType,
      int UnitsQuantity,
      bool IsActive,
      IReadOnlyList<ProducedChildContainerDetailsDto> ChildContainers);
}
