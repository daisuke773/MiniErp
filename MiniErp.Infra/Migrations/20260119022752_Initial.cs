using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniErp.Infra.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InventoryBalances",
                columns: table => new
                {
                    SiteCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    WarehouseCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    SubCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ItemCode = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    LocationType = table.Column<int>(type: "integer", nullable: false),
                    LotNo = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                    PrevMonthQty = table.Column<decimal>(type: "numeric(15,3)", precision: 15, scale: 3, nullable: false),
                    InQtyThisMonth = table.Column<decimal>(type: "numeric(15,3)", precision: 15, scale: 3, nullable: false),
                    OutQtyThisMonth = table.Column<decimal>(type: "numeric(15,3)", precision: 15, scale: 3, nullable: false),
                    CurrentQty = table.Column<decimal>(type: "numeric(15,3)", precision: 15, scale: 3, nullable: false),
                    AllocatableQty = table.Column<decimal>(type: "numeric(15,3)", precision: 15, scale: 3, nullable: false),
                    FirstReceiptDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ExpirationDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CertificateNo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    TestValidTo = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedApp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    UpdatedApp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryBalances", x => new { x.SiteCode, x.WarehouseCode, x.SubCode, x.ItemCode, x.LocationType, x.LotNo });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryBalances");
        }
    }
}
