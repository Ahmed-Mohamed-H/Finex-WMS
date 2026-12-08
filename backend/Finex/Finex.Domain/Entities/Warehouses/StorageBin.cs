using Finex.Domain.Enums.Warehouses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Finex.Domain.Entities.Warehouses
{
    public sealed class StorageBin
    {
        public int Id { get; set; }

        public int WarehouseRackId { get; set; }
        public WarehouseRack WarehouseRack { get; set; } = null!;

        public int LevelNumber { get; set; }
        public int BinNumber { get; set; }
        public string BinCode { get; set; } = string.Empty;
        public string LocationBarcode { get; set; } = string.Empty;
        public BinRole BinRole { get; set; } = BinRole.PalletReserve;

        public int LengthCm { get; set; }
        public int WidthCm { get; set; }
        public int HeightCm { get; set; }
        public long MaxWeightGrams { get; set; }

        public long OccupiedWeightGrams { get; set; }
        public long OccupiedVolumeCm3 { get; set; }
        public long ReservedWeightGrams { get; set; }
        public long ReservedVolumeCm3 { get; set; }

        public bool AllowMixedSkus { get; set; }
        public bool AllowMixedBatches { get; set; }
        public BinStatus Status { get; set; } = BinStatus.Available;

        public byte[] RowVersion { get; set; } = [];

        public ICollection<BinStockItem> StockItems { get; set; } = [];

        public long TotalVolumeCm3 => (long)LengthCm * WidthCm * HeightCm;
        public long AvailableWeightGrams => MaxWeightGrams - OccupiedWeightGrams - ReservedWeightGrams;
        public long AvailableVolumeCm3 => TotalVolumeCm3 - OccupiedVolumeCm3 - ReservedVolumeCm3;

        public static string BuildLocationBarcode(
            string warehouseCode,
            string zoneCode,
            string aisleCode,
            string rackCode,
            int levelNumber,
            int binNumber)
            => $"{warehouseCode}-{zoneCode}-{aisleCode}-{rackCode}-L{levelNumber}-B{binNumber:D2}";
    }
}
