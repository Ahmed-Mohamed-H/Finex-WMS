using Finex.Application.DTOs.Production;
using Finex.Domain.Entities;
using Finex.Domain.Entities.Production;
using Finex.Domain.Enums.Production;
using Riok.Mapperly.Abstractions;

namespace Finex.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Source)]
public static partial class ProductionShiftCommandMapper
{
    [MapValue(nameof(ShiftProductionReport.Status), ShiftReportStatus.PendingReview)]
    public static partial ShiftProductionReport ToEntity(this ShiftProductionReportDto dto);

    [MapProperty(nameof(ProducedLineDto.Containers), nameof(ProducedLine.SsccBarcodes))]
    private static partial ProducedLine MapProducedLine(ProducedLineDto dto);

    private static ICollection<ProducedLineSsccBarcode> MapContainers(IReadOnlyList<ProducedContainerDto> containers)
    {
        var result = new List<ProducedLineSsccBarcode>();

        foreach (var container in containers)
        {
            var parentEntity = new ProducedLineSsccBarcode
            {
                SsccBarcode = container.SsccBarcode.Trim(),
                UnitType = container.UnitType,
                UnitsQuantity = container.UnitsQuantity,
                IsActive = true
            };

            result.Add(parentEntity);

            foreach (var child in container.ChildContainers)
            {
                result.Add(new ProducedLineSsccBarcode
                {
                    SsccBarcode = child.SsccBarcode.Trim(),
                    UnitType = child.UnitType,
                    UnitsQuantity = child.UnitsQuantity,
                    IsActive = true,
                    ParentSscc = parentEntity
                });
            }
        }

        return result;
    }

    private static string TrimString(string value) => value.Trim();
}