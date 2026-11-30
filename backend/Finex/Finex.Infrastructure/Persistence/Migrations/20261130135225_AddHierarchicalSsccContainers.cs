using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddHierarchicalSsccContainers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProducedLineSsccBarcodes_ProducedLineId",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.AddColumn<int>(
                name: "CartonsPerPallet",
                table: "Products",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ParentSsccId",
                table: "ProducedLineSsccBarcodes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitType",
                table: "ProducedLineSsccBarcodes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "UnitsQuantity",
                table: "ProducedLineSsccBarcodes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_ValidCartonsPerPallet",
                table: "Products",
                sql: "[CartonsPerPallet] IS NULL OR [CartonsPerPallet] >= 1");

            migrationBuilder.CreateIndex(
                name: "IX_ProducedLineSsccBarcodes_ParentSsccId",
                table: "ProducedLineSsccBarcodes",
                column: "ParentSsccId",
                filter: "[ParentSsccId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProducedLineSsccBarcodes_ProducedLineId_ParentSsccId",
                table: "ProducedLineSsccBarcodes",
                columns: new[] { "ProducedLineId", "ParentSsccId" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_NoSelfParent",
                table: "ProducedLineSsccBarcodes",
                sql: "[ParentSsccId] IS NULL OR [ParentSsccId] <> [Id]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_PalletIsRoot",
                table: "ProducedLineSsccBarcodes",
                sql: "[UnitType] <> 'Pallet' OR [ParentSsccId] IS NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_ValidUnitsQuantity",
                table: "ProducedLineSsccBarcodes",
                sql: "[UnitsQuantity] >= 1");

            migrationBuilder.AddForeignKey(
                name: "FK_ProducedLineSsccBarcodes_ProducedLineSsccBarcodes_ParentSsccId",
                table: "ProducedLineSsccBarcodes",
                column: "ParentSsccId",
                principalTable: "ProducedLineSsccBarcodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProducedLineSsccBarcodes_ProducedLineSsccBarcodes_ParentSsccId",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_ValidCartonsPerPallet",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_ProducedLineSsccBarcodes_ParentSsccId",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropIndex(
                name: "IX_ProducedLineSsccBarcodes_ProducedLineId_ParentSsccId",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_NoSelfParent",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_PalletIsRoot",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ProducedLineSsccBarcodes_ValidUnitsQuantity",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropColumn(
                name: "CartonsPerPallet",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ParentSsccId",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropColumn(
                name: "UnitType",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.DropColumn(
                name: "UnitsQuantity",
                table: "ProducedLineSsccBarcodes");

            migrationBuilder.CreateIndex(
                name: "IX_ProducedLineSsccBarcodes_ProducedLineId",
                table: "ProducedLineSsccBarcodes",
                column: "ProducedLineId");
        }
    }
}
