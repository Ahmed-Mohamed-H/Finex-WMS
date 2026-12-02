using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finex.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class OptimizeProductIndexesAndConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_CategoryId_Status",
                table: "Products");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_CategoryId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_Name_Id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_Status_Category_Name_Id",
                table: "Products");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId_Status",
                table: "Products",
                columns: new[] { "CategoryId", "Status" });
        }
    }
}
