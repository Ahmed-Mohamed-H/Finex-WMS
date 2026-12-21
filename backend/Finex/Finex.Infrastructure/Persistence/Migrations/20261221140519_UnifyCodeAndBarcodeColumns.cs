using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UnifyCodeAndBarcodeColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Drop dependent CHECK constraints
            migrationBuilder.DropCheckConstraint(
                name: "CK_Warehouses_PlantBufferLinkage",
                table: "Warehouses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_DistinctBarcodes",
                table: "Products");

            // 2. Drop dependent indexes (keys, filters, and INCLUDE columns)
            migrationBuilder.DropIndex(
                name: "IX_WarehouseZones_WarehouseId_Code",
                table: "WarehouseZones");

            migrationBuilder.DropIndex(
                name: "UX_Warehouses_Code",
                table: "Warehouses");

            migrationBuilder.DropIndex(
                name: "UX_Warehouses_PlantCode",
                table: "Warehouses");

            migrationBuilder.DropIndex(
                name: "IX_WarehouseRacks_WarehouseAisleId_Code",
                table: "WarehouseRacks");

            migrationBuilder.DropIndex(
                name: "IX_WarehouseAisles_WarehouseZoneId_Code",
                table: "WarehouseAisles");

            migrationBuilder.DropIndex(
                name: "UX_StorageBins_LocationBarcode",
                table: "StorageBins");

            migrationBuilder.DropIndex(
                name: "IX_StockTransferOrders_TransferNumber",
                table: "StockTransferOrders");

            migrationBuilder.DropIndex(
                name: "UX_Products_Sku",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "UX_Products_UnitBarcode",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "UX_Products_CartonBarcode",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_Name_Id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_Status_Category_Name_Id",
                table: "Products");

            // 3. Alter columns
            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "WarehouseZones",
                type: "varchar(5)",
                unicode: false,
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "PlantCode",
                table: "Warehouses",
                type: "varchar(30)",
                unicode: false,
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Warehouses",
                type: "varchar(15)",
                unicode: false,
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "WarehouseRacks",
                type: "varchar(5)",
                unicode: false,
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "WarehouseAisles",
                type: "varchar(5)",
                unicode: false,
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "LocationBarcode",
                table: "StorageBins",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "BinCode",
                table: "StorageBins",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "TransferNumber",
                table: "StockTransferOrders",
                type: "varchar(30)",
                unicode: false,
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "BatchNumber",
                table: "StockTransferItems",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "UnitBarcode",
                table: "Products",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Sku",
                table: "Products",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "CartonBarcode",
                table: "Products",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UnitBarcode",
                table: "ProducedLines",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Sku",
                table: "ProducedLines",
                type: "varchar(64)",
                unicode: false,
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "BatchNumber",
                table: "BinStockItems",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            // 4. Recreate dependent indexes
            migrationBuilder.CreateIndex(
                name: "IX_WarehouseZones_WarehouseId_Code",
                table: "WarehouseZones",
                columns: new[] { "WarehouseId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Warehouses_Code",
                table: "Warehouses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Warehouses_PlantCode",
                table: "Warehouses",
                column: "PlantCode",
                unique: true,
                filter: "[PlantCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseRacks_WarehouseAisleId_Code",
                table: "WarehouseRacks",
                columns: new[] { "WarehouseAisleId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseAisles_WarehouseZoneId_Code",
                table: "WarehouseAisles",
                columns: new[] { "WarehouseZoneId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_StorageBins_LocationBarcode",
                table: "StorageBins",
                column: "LocationBarcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferOrders_TransferNumber",
                table: "StockTransferOrders",
                column: "TransferNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Products_Sku",
                table: "Products",
                column: "Sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Products_UnitBarcode",
                table: "Products",
                column: "UnitBarcode",
                unique: true,
                filter: "[UnitBarcode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Products_CartonBarcode",
                table: "Products",
                column: "CartonBarcode",
                unique: true,
                filter: "[CartonBarcode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Name_Id",
                table: "Products",
                columns: new[] { "Name", "Id" })
                .Annotation("SqlServer:Include", new[] { "CategoryId", "Status", "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Status_Category_Name_Id",
                table: "Products",
                columns: new[] { "Status", "CategoryId", "Name", "Id" })
                .Annotation("SqlServer:Include", new[] { "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

            // 5. Recreate dependent CHECK constraints
            migrationBuilder.AddCheckConstraint(
                name: "CK_Warehouses_PlantBufferLinkage",
                table: "Warehouses",
                sql: "([WarehouseType] = 1 AND [PlantCode] IS NOT NULL) OR ([WarehouseType] = 2 AND [PlantCode] IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_DistinctBarcodes",
                table: "Products",
                sql: "[UnitBarcode] IS NULL OR [CartonBarcode] IS NULL OR [UnitBarcode] <> [CartonBarcode]");

            // 6. Create HmacReplayNonces table
            migrationBuilder.CreateTable(
                name: "HmacReplayNonces",
                columns: table => new
                {
                    NonceHash = table.Column<byte[]>(type: "binary(32)", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HmacReplayNonces", x => x.NonceHash);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HmacReplayNonces_ExpiresAtUtc",
                table: "HmacReplayNonces",
                column: "ExpiresAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HmacReplayNonces");

            // 1. Drop dependent CHECK constraints
            migrationBuilder.DropCheckConstraint(
                name: "CK_Warehouses_PlantBufferLinkage",
                table: "Warehouses");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_DistinctBarcodes",
                table: "Products");

            // 2. Drop dependent indexes
            migrationBuilder.DropIndex(
                name: "IX_WarehouseZones_WarehouseId_Code",
                table: "WarehouseZones");

            migrationBuilder.DropIndex(
                name: "UX_Warehouses_Code",
                table: "Warehouses");

            migrationBuilder.DropIndex(
                name: "UX_Warehouses_PlantCode",
                table: "Warehouses");

            migrationBuilder.DropIndex(
                name: "IX_WarehouseRacks_WarehouseAisleId_Code",
                table: "WarehouseRacks");

            migrationBuilder.DropIndex(
                name: "IX_WarehouseAisles_WarehouseZoneId_Code",
                table: "WarehouseAisles");

            migrationBuilder.DropIndex(
                name: "UX_StorageBins_LocationBarcode",
                table: "StorageBins");

            migrationBuilder.DropIndex(
                name: "IX_StockTransferOrders_TransferNumber",
                table: "StockTransferOrders");

            migrationBuilder.DropIndex(
                name: "UX_Products_Sku",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "UX_Products_UnitBarcode",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "UX_Products_CartonBarcode",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_Name_Id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_Status_Category_Name_Id",
                table: "Products");

            // 3. Revert columns
            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "WarehouseZones",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(5)",
                oldUnicode: false,
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "PlantCode",
                table: "Warehouses",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(30)",
                oldUnicode: false,
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Warehouses",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(15)",
                oldUnicode: false,
                oldMaxLength: 15);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "WarehouseRacks",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(5)",
                oldUnicode: false,
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "WarehouseAisles",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(5)",
                oldUnicode: false,
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "LocationBarcode",
                table: "StorageBins",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "BinCode",
                table: "StorageBins",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "TransferNumber",
                table: "StockTransferOrders",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(30)",
                oldUnicode: false,
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "BatchNumber",
                table: "StockTransferItems",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "UnitBarcode",
                table: "Products",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(64)",
                oldUnicode: false,
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Sku",
                table: "Products",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(64)",
                oldUnicode: false,
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "CartonBarcode",
                table: "Products",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(64)",
                oldUnicode: false,
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UnitBarcode",
                table: "ProducedLines",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(64)",
                oldUnicode: false,
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "Sku",
                table: "ProducedLines",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(64)",
                oldUnicode: false,
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "BatchNumber",
                table: "BinStockItems",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            // 4. Recreate dependent indexes
            migrationBuilder.CreateIndex(
                name: "IX_WarehouseZones_WarehouseId_Code",
                table: "WarehouseZones",
                columns: new[] { "WarehouseId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Warehouses_Code",
                table: "Warehouses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Warehouses_PlantCode",
                table: "Warehouses",
                column: "PlantCode",
                unique: true,
                filter: "[PlantCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseRacks_WarehouseAisleId_Code",
                table: "WarehouseRacks",
                columns: new[] { "WarehouseAisleId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseAisles_WarehouseZoneId_Code",
                table: "WarehouseAisles",
                columns: new[] { "WarehouseZoneId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_StorageBins_LocationBarcode",
                table: "StorageBins",
                column: "LocationBarcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StockTransferOrders_TransferNumber",
                table: "StockTransferOrders",
                column: "TransferNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Products_Sku",
                table: "Products",
                column: "Sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Products_UnitBarcode",
                table: "Products",
                column: "UnitBarcode",
                unique: true,
                filter: "[UnitBarcode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_Products_CartonBarcode",
                table: "Products",
                column: "CartonBarcode",
                unique: true,
                filter: "[CartonBarcode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Name_Id",
                table: "Products",
                columns: new[] { "Name", "Id" })
                .Annotation("SqlServer:Include", new[] { "CategoryId", "Status", "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Status_Category_Name_Id",
                table: "Products",
                columns: new[] { "Status", "CategoryId", "Name", "Id" })
                .Annotation("SqlServer:Include", new[] { "Sku", "UnitBarcode", "CartonBarcode", "TrackingMode" });

            // 5. Recreate dependent CHECK constraints
            migrationBuilder.AddCheckConstraint(
                name: "CK_Warehouses_PlantBufferLinkage",
                table: "Warehouses",
                sql: "([WarehouseType] = 1 AND [PlantCode] IS NOT NULL) OR ([WarehouseType] = 2 AND [PlantCode] IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_DistinctBarcodes",
                table: "Products",
                sql: "[UnitBarcode] IS NULL OR [CartonBarcode] IS NULL OR [UnitBarcode] <> [CartonBarcode]");
        }
    }
}