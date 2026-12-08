using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWarehouseAndStockTransferSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Warehouses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    WarehouseType = table.Column<int>(type: "int", nullable: false),
                    PlantCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Governorate = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Latitude = table.Column<decimal>(type: "decimal(10,8)", precision: 10, scale: 8, nullable: false),
                    Longitude = table.Column<decimal>(type: "decimal(11,8)", precision: 11, scale: 8, nullable: false),
                    OperatingStartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    OperatingEndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.Id);
                    table.CheckConstraint("CK_Warehouses_Latitude", "[Latitude] >= -90 AND [Latitude] <= 90");
                    table.CheckConstraint("CK_Warehouses_Longitude", "[Longitude] >= -180 AND [Longitude] <= 180");
                    table.CheckConstraint("CK_Warehouses_OperatingHours", "[OperatingEndTime] <> [OperatingStartTime]");
                    table.CheckConstraint("CK_Warehouses_PlantBufferLinkage", "([WarehouseType] = 1 AND [PlantCode] IS NOT NULL) OR ([WarehouseType] = 2 AND [PlantCode] IS NULL)");
                    table.CheckConstraint("CK_Warehouses_Status", "[Status] IN (1, 2, 3)");
                    table.CheckConstraint("CK_Warehouses_WarehouseType", "[WarehouseType] IN (1, 2)");
                });

            migrationBuilder.CreateTable(
                name: "StockTransferOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransferNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    SourceWarehouseId = table.Column<int>(type: "int", nullable: false),
                    DestinationWarehouseId = table.Column<int>(type: "int", nullable: false),
                    TripId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DispatchedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    EstimatedArrivalUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ActualArrivalUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    DispatchedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ReceivedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockTransferOrders", x => x.Id);
                    table.CheckConstraint("CK_StockTransferOrders_ArrivalSequence", "[ActualArrivalUtc] IS NULL OR [DispatchedAtUtc] IS NULL OR [ActualArrivalUtc] >= [DispatchedAtUtc]");
                    table.CheckConstraint("CK_StockTransferOrders_DifferentWarehouses", "[SourceWarehouseId] <> [DestinationWarehouseId]");
                    table.CheckConstraint("CK_StockTransferOrders_Status", "[Status] IN (1, 2, 3, 4, 5, 6)");
                    table.ForeignKey(
                        name: "FK_StockTransferOrders_Warehouses_DestinationWarehouseId",
                        column: x => x.DestinationWarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockTransferOrders_Warehouses_SourceWarehouseId",
                        column: x => x.SourceWarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseZones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    ZoneType = table.Column<int>(type: "int", nullable: false),
                    VelocityClass = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseZones", x => x.Id);
                    table.CheckConstraint("CK_WarehouseZones_VelocityClass", "[VelocityClass] IN (1, 2, 3)");
                    table.CheckConstraint("CK_WarehouseZones_ZoneType", "[ZoneType] IN (1, 2, 3, 4, 5, 6)");
                    table.ForeignKey(
                        name: "FK_WarehouseZones_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseAisles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseZoneId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    EntranceDistanceFromDockMeters = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    AisleWidthCm = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseAisles", x => x.Id);
                    table.CheckConstraint("CK_WarehouseAisles_EntranceDistance", "[EntranceDistanceFromDockMeters] >= 0");
                    table.CheckConstraint("CK_WarehouseAisles_Width", "[AisleWidthCm] > 0");
                    table.ForeignKey(
                        name: "FK_WarehouseAisles_WarehouseZones_WarehouseZoneId",
                        column: x => x.WarehouseZoneId,
                        principalTable: "WarehouseZones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseRacks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseAisleId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Side = table.Column<int>(type: "int", nullable: false),
                    TotalDistanceFromDockMeters = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                    MaxLoadWeightGrams = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseRacks", x => x.Id);
                    table.CheckConstraint("CK_WarehouseRacks_MaxLoadWeight", "[MaxLoadWeightGrams] > 0");
                    table.CheckConstraint("CK_WarehouseRacks_Side", "[Side] IN (1, 2)");
                    table.CheckConstraint("CK_WarehouseRacks_TotalDistance", "[TotalDistanceFromDockMeters] >= 0");
                    table.ForeignKey(
                        name: "FK_WarehouseRacks_WarehouseAisles_WarehouseAisleId",
                        column: x => x.WarehouseAisleId,
                        principalTable: "WarehouseAisles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StorageBins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WarehouseRackId = table.Column<int>(type: "int", nullable: false),
                    LevelNumber = table.Column<int>(type: "int", nullable: false),
                    BinNumber = table.Column<int>(type: "int", nullable: false),
                    BinCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    LocationBarcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BinRole = table.Column<int>(type: "int", nullable: false),
                    LengthCm = table.Column<int>(type: "int", nullable: false),
                    WidthCm = table.Column<int>(type: "int", nullable: false),
                    HeightCm = table.Column<int>(type: "int", nullable: false),
                    MaxWeightGrams = table.Column<long>(type: "bigint", nullable: false),
                    OccupiedWeightGrams = table.Column<long>(type: "bigint", nullable: false),
                    OccupiedVolumeCm3 = table.Column<long>(type: "bigint", nullable: false),
                    ReservedWeightGrams = table.Column<long>(type: "bigint", nullable: false),
                    ReservedVolumeCm3 = table.Column<long>(type: "bigint", nullable: false),
                    AllowMixedSkus = table.Column<bool>(type: "bit", nullable: false),
                    AllowMixedBatches = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StorageBins", x => x.Id);
                    table.CheckConstraint("CK_StorageBins_BinRole", "[BinRole] IN (1, 2, 3, 4, 5)");
                    table.CheckConstraint("CK_StorageBins_Dimensions", "[LengthCm] > 0 AND [WidthCm] > 0 AND [HeightCm] > 0");
                    table.CheckConstraint("CK_StorageBins_LevelAndBin", "[LevelNumber] >= 1 AND [BinNumber] >= 1");
                    table.CheckConstraint("CK_StorageBins_MaxWeight", "[MaxWeightGrams] > 0");
                    table.CheckConstraint("CK_StorageBins_Status", "[Status] IN (1, 2, 3, 4)");
                    table.CheckConstraint("CK_StorageBins_VolumeCapacity", "[OccupiedVolumeCm3] >= 0 AND [ReservedVolumeCm3] >= 0 AND ([OccupiedVolumeCm3] + [ReservedVolumeCm3]) <= (CAST([LengthCm] AS bigint) * CAST([WidthCm] AS bigint) * CAST([HeightCm] AS bigint))");
                    table.CheckConstraint("CK_StorageBins_WeightCapacity", "[OccupiedWeightGrams] >= 0 AND [ReservedWeightGrams] >= 0 AND ([OccupiedWeightGrams] + [ReservedWeightGrams]) <= [MaxWeightGrams]");
                    table.ForeignKey(
                        name: "FK_StorageBins_WarehouseRacks_WarehouseRackId",
                        column: x => x.WarehouseRackId,
                        principalTable: "WarehouseRacks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BinStockItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StorageBinId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    SsccBarcodeId = table.Column<int>(type: "int", nullable: true),
                    BatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    AllocatedQuantity = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BinStockItems", x => x.Id);
                    table.CheckConstraint("CK_BinStockItems_Dates", "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");
                    table.CheckConstraint("CK_BinStockItems_Quantities", "[Quantity] > 0 AND [AllocatedQuantity] >= 0 AND [AllocatedQuantity] <= [Quantity]");
                    table.ForeignKey(
                        name: "FK_BinStockItems_ProducedLineSsccBarcodes_SsccBarcodeId",
                        column: x => x.SsccBarcodeId,
                        principalTable: "ProducedLineSsccBarcodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BinStockItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BinStockItems_StorageBins_StorageBinId",
                        column: x => x.StorageBinId,
                        principalTable: "StorageBins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockTransferItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StockTransferOrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    SsccBarcodeId = table.Column<int>(type: "int", nullable: true),
                    SourceBinId = table.Column<int>(type: "int", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    DispatchedQuantity = table.Column<int>(type: "int", nullable: false),
                    ReceivedQuantity = table.Column<int>(type: "int", nullable: false),
                    DamagedOrMissingQuantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockTransferItems", x => x.Id);
                    table.CheckConstraint("CK_StockTransferItems_Dates", "[ExpiryDate] IS NULL OR [ExpiryDate] >= [ProductionDate]");
                    table.CheckConstraint("CK_StockTransferItems_Quantities", "[DispatchedQuantity] > 0 AND [ReceivedQuantity] >= 0 AND [DamagedOrMissingQuantity] >= 0 AND ([ReceivedQuantity] + [DamagedOrMissingQuantity]) <= [DispatchedQuantity]");
                    table.ForeignKey(
                        name: "FK_StockTransferItems_ProducedLineSsccBarcodes_SsccBarcodeId",
                        column: x => x.SsccBarcodeId,
                        principalTable: "ProducedLineSsccBarcodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockTransferItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockTransferItems_StockTransferOrders_StockTransferOrderId",
                        column: x => x.StockTransferOrderId,
                        principalTable: "StockTransferOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockTransferItems_StorageBins_SourceBinId",
                        column: x => x.SourceBinId,
                        principalTable: "StorageBins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BinStockItems_ProductId_ExpiryDate",
                table: "BinStockItems",
                columns: new[] { "ProductId", "ExpiryDate" });

            migrationBuilder.CreateIndex(
                name: "IX_BinStockItems_SsccBarcodeId",
                table: "BinStockItems",
                column: "SsccBarcodeId",
                unique: true,
                filter: "[SsccBarcodeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BinStockItems_StorageBinId_ProductId",
                table: "BinStockItems",
                columns: new[] { "StorageBinId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferItems_ProductId",
                table: "StockTransferItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferItems_SourceBinId",
                table: "StockTransferItems",
                column: "SourceBinId");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferItems_SsccBarcodeId",
                table: "StockTransferItems",
                column: "SsccBarcodeId",
                filter: "[SsccBarcodeId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferItems_StockTransferOrderId_ProductId",
                table: "StockTransferItems",
                columns: new[] { "StockTransferOrderId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferOrders_DestinationWarehouseId_Status",
                table: "StockTransferOrders",
                columns: new[] { "DestinationWarehouseId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferOrders_SourceWarehouseId_Status",
                table: "StockTransferOrders",
                columns: new[] { "SourceWarehouseId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferOrders_TransferNumber",
                table: "StockTransferOrders",
                column: "TransferNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferOrders_TripId",
                table: "StockTransferOrders",
                column: "TripId",
                filter: "[TripId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_StorageBins_BinRole_Status",
                table: "StorageBins",
                columns: new[] { "BinRole", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_StorageBins_LocationBarcode",
                table: "StorageBins",
                column: "LocationBarcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StorageBins_WarehouseRackId_LevelNumber_BinNumber",
                table: "StorageBins",
                columns: new[] { "WarehouseRackId", "LevelNumber", "BinNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseAisles_WarehouseZoneId_Code",
                table: "WarehouseAisles",
                columns: new[] { "WarehouseZoneId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseRacks_WarehouseAisleId_Code",
                table: "WarehouseRacks",
                columns: new[] { "WarehouseAisleId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_Code",
                table: "Warehouses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_Governorate_Status",
                table: "Warehouses",
                columns: new[] { "Governorate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_PlantCode",
                table: "Warehouses",
                column: "PlantCode",
                unique: true,
                filter: "[PlantCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseZones_WarehouseId_Code",
                table: "WarehouseZones",
                columns: new[] { "WarehouseId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseZones_WarehouseId_ZoneType_VelocityClass",
                table: "WarehouseZones",
                columns: new[] { "WarehouseId", "ZoneType", "VelocityClass" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BinStockItems");

            migrationBuilder.DropTable(
                name: "StockTransferItems");

            migrationBuilder.DropTable(
                name: "StockTransferOrders");

            migrationBuilder.DropTable(
                name: "StorageBins");

            migrationBuilder.DropTable(
                name: "WarehouseRacks");

            migrationBuilder.DropTable(
                name: "WarehouseAisles");

            migrationBuilder.DropTable(
                name: "WarehouseZones");

            migrationBuilder.DropTable(
                name: "Warehouses");
        }
    }
}
