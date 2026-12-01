using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetPos.Data.Migrations
{
    /// <inheritdoc />
    public partial class DatabaseAuditIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_StockBatches_QtyOnHand_ExpiryDate",
                table: "StockBatches",
                columns: new[] { "QtyOnHand", "ExpiryDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Sales_Status_CreatedAt",
                table: "Sales",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Products_IsActive_Name",
                table: "Products",
                columns: new[] { "IsActive", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Products_IsActive_ReorderLevel_StockQty",
                table: "Products",
                columns: new[] { "IsActive", "ReorderLevel", "StockQty" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StockBatches_QtyOnHand_ExpiryDate",
                table: "StockBatches");

            migrationBuilder.DropIndex(
                name: "IX_Sales_Status_CreatedAt",
                table: "Sales");

            migrationBuilder.DropIndex(
                name: "IX_Products_IsActive_Name",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_IsActive_ReorderLevel_StockQty",
                table: "Products");
        }
    }
}
