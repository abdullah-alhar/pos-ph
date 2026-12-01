using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetPos.Data.Migrations
{
    /// <inheritdoc />
    public partial class BillDesignHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bill_design_history",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Summary = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    DesignJson = table.Column<string>(type: "TEXT", maxLength: 500000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedById = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bill_design_history", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_bill_design_history_CreatedAt",
                table: "bill_design_history",
                column: "CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bill_design_history");
        }
    }
}
