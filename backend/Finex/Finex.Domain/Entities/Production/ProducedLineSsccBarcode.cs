using Finex.Domain.Entities.Production;
using Finex.Domain.Enums.Products;

namespace Finex.Domain.Entities;

public sealed class ProducedLineSsccBarcode
{
    public int Id { get; set; }
    public string SsccBarcode { get; set; } = string.Empty;
    public PackagingType UnitType { get; set; }
    public int UnitsQuantity { get; set; }
    public bool IsActive { get; set; } = true;

    public int? ParentSsccId { get; set; }
    public ProducedLineSsccBarcode? ParentSscc { get; set; }
    public ICollection<ProducedLineSsccBarcode> ChildContainers { get; set; } = [];

    public int ProducedLineId { get; set; }
    public ProducedLine ProducedLine { get; set; } = null!;
}