using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameWarehouseUniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_Warehouses_PlantCode",
                table: "Warehouses",
                newName: "UX_Warehouses_PlantCode");

            migrationBuilder.RenameIndex(
                name: "IX_Warehouses_Code",
                table: "Warehouses",
                newName: "UX_Warehouses_Code");

            migrationBuilder.RenameIndex(
                name: "IX_StorageBins_LocationBarcode",
                table: "StorageBins",
                newName: "UX_StorageBins_LocationBarcode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "UX_Warehouses_PlantCode",
                table: "Warehouses",
                newName: "IX_Warehouses_PlantCode");

            migrationBuilder.RenameIndex(
                name: "UX_Warehouses_Code",
                table: "Warehouses",
                newName: "IX_Warehouses_Code");

            migrationBuilder.RenameIndex(
                name: "UX_StorageBins_LocationBarcode",
                table: "StorageBins",
                newName: "IX_StorageBins_LocationBarcode");
        }
    }
}
