using Finex.Domain.Enums.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Application.DTOs.Production
{
    public sealed class ProducedContainerDto
    {
        public string SsccBarcode { get; set; } = string.Empty;
        public PackagingType UnitType { get; set; } = PackagingType.Pallet;
        public int UnitsQuantity { get; set; }
        public IReadOnlyList<ProducedChildContainerDto> ChildContainers { get; set; } = [];
    }
}
