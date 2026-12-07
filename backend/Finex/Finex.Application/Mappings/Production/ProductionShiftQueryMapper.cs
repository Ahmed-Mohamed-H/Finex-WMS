using Finex.Application.DTOs.Production;
using Finex.Domain.Entities.Production;
using Riok.Mapperly.Abstractions;

namespace Finex.Application.Mappings;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public static partial class ProductionShiftQueryMapper
{
    public static partial IQueryable<ShiftProductionReportSummaryDto> ProjectToSummaryDto(
        this IQueryable<ShiftProductionReport> query);

    public static IQueryable<ShiftProductionReportDetailsDto> ProjectToDetailsDto(
        this IQueryable<ShiftProductionReport> query)
    {
        return query.Select(r => new ShiftProductionReportDetailsDto(
            r.Id,
            r.PlantCode,
            r.LineCode,
            r.ShiftCode,
            r.ProductionDate,
            r.ShiftStartedAt,
            r.ShiftEndedAt,
            r.ShiftSupervisorCode,
            r.Status,
            r.RevisionNumber,
            r.SupersededByReportId,
            r.ReviewedBy,
            r.ReviewedAtUtc,
            r.RejectionReason,
            r.ProducedLines.Select(l => new ProducedLineDetailsDto(
                l.Id,
                l.Sku,
                l.UnitName,
                l.UnitBarcode,
                l.Quantity,
                l.ProductionDate,
                l.ExpiryDate,
                l.SsccBarcodes
                    .Where(b => b.ParentSsccId == null)
                    .Select(b => new ProducedContainerDetailsDto(
                        b.Id,
                        b.SsccBarcode,
                        b.UnitType,
                        b.UnitsQuantity,
                        b.IsActive,
                        b.ChildContainers
                            .Select(c => new ProducedChildContainerDetailsDto(
                                c.Id,
                                c.SsccBarcode,
                                c.UnitType,
                                c.UnitsQuantity,
                                c.IsActive))
                            .ToList()))
                    .ToList()))
                .ToList()));
    }
}