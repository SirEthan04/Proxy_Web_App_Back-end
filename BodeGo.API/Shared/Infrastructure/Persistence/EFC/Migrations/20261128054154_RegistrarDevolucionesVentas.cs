using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BodeGo.API.Shared.Infrastructure.Persistence.EFC.Migrations
{
    /// <inheritdoc />
    public partial class RegistrarDevolucionesVentas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_inventory_movements_sign",
                table: "inventory_movements");

            migrationBuilder.DropCheckConstraint(
                name: "ck_inventory_movements_type",
                table: "inventory_movements");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_sale_items_id_sale_id_product_id",
                table: "sale_items",
                columns: new[] { "id", "sale_id", "product_id" });

            migrationBuilder.CreateTable(
                name: "sale_returns",
                columns: table => new
                {
                    id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    sale_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    user_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    idempotency_key = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    request_hash = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    reason = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sale_returns", x => x.id);
                    table.UniqueConstraint("AK_sale_returns_id_sale_id", x => new { x.id, x.sale_id });
                    table.CheckConstraint("ck_sale_returns_reason", "CHAR_LENGTH(TRIM(reason)) > 0");
                    table.ForeignKey(
                        name: "FK_sale_returns_sales_sale_id",
                        column: x => x.sale_id,
                        principalTable: "sales",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sale_returns_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "sale_return_items",
                columns: table => new
                {
                    id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    return_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    sale_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    sale_item_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    product_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    lot_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: true),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    merchandise_fit = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    restock_requested = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    restocked = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    disposition_reason = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sale_return_items", x => x.id);
                    table.CheckConstraint("ck_sale_return_items_quantity", "quantity > 0");
                    table.CheckConstraint("ck_sale_return_items_restock", "restocked = 0 OR (merchandise_fit = 1 AND restock_requested = 1 AND lot_id IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_sale_return_items_product_lots_lot_id_product_id",
                        columns: x => new { x.lot_id, x.product_id },
                        principalTable: "product_lots",
                        principalColumns: new[] { "id", "product_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sale_return_items_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sale_return_items_sale_items_sale_item_id_sale_id_product_id",
                        columns: x => new { x.sale_item_id, x.sale_id, x.product_id },
                        principalTable: "sale_items",
                        principalColumns: new[] { "id", "sale_id", "product_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sale_return_items_sale_returns_return_id_sale_id",
                        columns: x => new { x.return_id, x.sale_id },
                        principalTable: "sale_returns",
                        principalColumns: new[] { "id", "sale_id" },
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.AddCheckConstraint(
                name: "ck_inventory_movements_sign",
                table: "inventory_movements",
                sql: "(movement_type IN ('Purchase', 'SaleReturn') AND quantity_delta > 0) OR (movement_type IN ('Sale', 'Waste') AND quantity_delta < 0) OR movement_type = 'CountAdjustment'");

            migrationBuilder.AddCheckConstraint(
                name: "ck_inventory_movements_type",
                table: "inventory_movements",
                sql: "movement_type IN ('Purchase', 'Sale', 'Waste', 'CountAdjustment', 'SaleReturn')");

            migrationBuilder.CreateIndex(
                name: "IX_sale_return_items_lot_id_product_id",
                table: "sale_return_items",
                columns: new[] { "lot_id", "product_id" });

            migrationBuilder.CreateIndex(
                name: "IX_sale_return_items_product_id",
                table: "sale_return_items",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_sale_return_items_return_id_sale_id",
                table: "sale_return_items",
                columns: new[] { "return_id", "sale_id" });

            migrationBuilder.CreateIndex(
                name: "IX_sale_return_items_return_id_sale_item_id",
                table: "sale_return_items",
                columns: new[] { "return_id", "sale_item_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sale_return_items_sale_item_id_sale_id_product_id",
                table: "sale_return_items",
                columns: new[] { "sale_item_id", "sale_id", "product_id" });

            migrationBuilder.CreateIndex(
                name: "IX_sale_returns_sale_id_idempotency_key",
                table: "sale_returns",
                columns: new[] { "sale_id", "idempotency_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sale_returns_user_id",
                table: "sale_returns",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sale_return_items");

            migrationBuilder.DropTable(
                name: "sale_returns");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_sale_items_id_sale_id_product_id",
                table: "sale_items");

            migrationBuilder.DropCheckConstraint(
                name: "ck_inventory_movements_sign",
                table: "inventory_movements");

            migrationBuilder.DropCheckConstraint(
                name: "ck_inventory_movements_type",
                table: "inventory_movements");

            migrationBuilder.AddCheckConstraint(
                name: "ck_inventory_movements_sign",
                table: "inventory_movements",
                sql: "(movement_type = 'Purchase' AND quantity_delta > 0) OR (movement_type IN ('Sale', 'Waste') AND quantity_delta < 0) OR movement_type = 'CountAdjustment'");

            migrationBuilder.AddCheckConstraint(
                name: "ck_inventory_movements_type",
                table: "inventory_movements",
                sql: "movement_type IN ('Purchase', 'Sale', 'Waste', 'CountAdjustment')");
        }
    }
}
