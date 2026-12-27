using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LagerGate.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261227121716_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Bins",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Code = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Zone = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                MaxWeightKg = table.Column<decimal>(type: "TEXT", nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Bins", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ImportJobs",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SourceName = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                PayloadHash = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Status = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                ErrorCount = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportJobs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "InboundOrders",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AsnNumber = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                IdempotencyKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Status = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InboundOrders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Items",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Sku = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                WeightKg = table.Column<decimal>(type: "TEXT", nullable: false),
                RequiresLotExpiry = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Items", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PickOrders",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                OrderNumber = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                IdempotencyKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Status = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PickOrders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ImportJobErrors",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ImportJobId = table.Column<int>(type: "INTEGER", nullable: false),
                LineNumber = table.Column<int>(type: "INTEGER", nullable: false),
                ErrorCode = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                RawLine = table.Column<string>(type: "TEXT", nullable: false),
                Message = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportJobErrors", x => x.Id);
                table.ForeignKey(
                    name: "FK_ImportJobErrors_ImportJobs_ImportJobId",
                    column: x => x.ImportJobId,
                    principalTable: "ImportJobs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "InboundOrderLines",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                InboundOrderId = table.Column<int>(type: "INTEGER", nullable: false),
                ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                ExpectedQty = table.Column<decimal>(type: "TEXT", nullable: false),
                ReceivedQty = table.Column<decimal>(type: "TEXT", nullable: false),
                LotNumber = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                ExpiryDate = table.Column<DateOnly>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InboundOrderLines", x => x.Id);
                table.ForeignKey(
                    name: "FK_InboundOrderLines_InboundOrders_InboundOrderId",
                    column: x => x.InboundOrderId,
                    principalTable: "InboundOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InboundOrderLines_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "StockBalances",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                BinId = table.Column<int>(type: "INTEGER", nullable: false),
                ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                LotNumber = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                ExpiryDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                Quantity = table.Column<decimal>(type: "TEXT", nullable: false),
                Version = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StockBalances", x => x.Id);
                table.ForeignKey(
                    name: "FK_StockBalances_Bins_BinId",
                    column: x => x.BinId,
                    principalTable: "Bins",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockBalances_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "StockMovements",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                MovementType = table.Column<string>(type: "TEXT", maxLength: 32, nullable: false),
                ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                FromBinId = table.Column<int>(type: "INTEGER", nullable: true),
                ToBinId = table.Column<int>(type: "INTEGER", nullable: true),
                LotNumber = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                Quantity = table.Column<decimal>(type: "TEXT", nullable: false),
                ReferenceDoc = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                StationId = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                ReasonCode = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StockMovements", x => x.Id);
                table.ForeignKey(
                    name: "FK_StockMovements_Bins_FromBinId",
                    column: x => x.FromBinId,
                    principalTable: "Bins",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockMovements_Bins_ToBinId",
                    column: x => x.ToBinId,
                    principalTable: "Bins",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_StockMovements_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "PickOrderLines",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PickOrderId = table.Column<int>(type: "INTEGER", nullable: false),
                ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                RequestedQty = table.Column<decimal>(type: "TEXT", nullable: false),
                PickedQty = table.Column<decimal>(type: "TEXT", nullable: false),
                LotNumber = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PickOrderLines", x => x.Id);
                table.ForeignKey(
                    name: "FK_PickOrderLines_Items_ItemId",
                    column: x => x.ItemId,
                    principalTable: "Items",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PickOrderLines_PickOrders_PickOrderId",
                    column: x => x.PickOrderId,
                    principalTable: "PickOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Bins_Code",
            table: "Bins",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ImportJobErrors_ImportJobId",
            table: "ImportJobErrors",
            column: "ImportJobId");

        migrationBuilder.CreateIndex(
            name: "IX_InboundOrderLines_InboundOrderId",
            table: "InboundOrderLines",
            column: "InboundOrderId");

        migrationBuilder.CreateIndex(
            name: "IX_InboundOrderLines_ItemId",
            table: "InboundOrderLines",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_InboundOrders_AsnNumber",
            table: "InboundOrders",
            column: "AsnNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InboundOrders_IdempotencyKey",
            table: "InboundOrders",
            column: "IdempotencyKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Items_Sku",
            table: "Items",
            column: "Sku",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PickOrderLines_ItemId",
            table: "PickOrderLines",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_PickOrderLines_PickOrderId",
            table: "PickOrderLines",
            column: "PickOrderId");

        migrationBuilder.CreateIndex(
            name: "IX_PickOrders_IdempotencyKey",
            table: "PickOrders",
            column: "IdempotencyKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PickOrders_OrderNumber",
            table: "PickOrders",
            column: "OrderNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_StockBalances_BinId_ItemId_LotNumber",
            table: "StockBalances",
            columns: new[] { "BinId", "ItemId", "LotNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_StockBalances_ItemId",
            table: "StockBalances",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_FromBinId",
            table: "StockMovements",
            column: "FromBinId");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_ItemId",
            table: "StockMovements",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_StockMovements_ToBinId",
            table: "StockMovements",
            column: "ToBinId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ImportJobErrors");

        migrationBuilder.DropTable(
            name: "InboundOrderLines");

        migrationBuilder.DropTable(
            name: "PickOrderLines");

        migrationBuilder.DropTable(
            name: "StockBalances");

        migrationBuilder.DropTable(
            name: "StockMovements");

        migrationBuilder.DropTable(
            name: "ImportJobs");

        migrationBuilder.DropTable(
            name: "InboundOrders");

        migrationBuilder.DropTable(
            name: "PickOrders");

        migrationBuilder.DropTable(
            name: "Bins");

        migrationBuilder.DropTable(
            name: "Items");
    }
}
