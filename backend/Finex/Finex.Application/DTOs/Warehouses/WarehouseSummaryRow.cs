using Finex.Domain.Enums.Warehouses;

public sealed record WarehouseSummaryRow(
    int Id,
    string Code,
    string Name,
    WarehouseType WarehouseType,
    string? PlantCode,
    string Governorate,
    string City,
    WarehouseStatus Status,
    int ZonesCount,
    int TotalBinsCount,
    long TotalCapacityWeightGrams,
    long OccupiedWeightGrams,
    long ReservedWeightGrams);