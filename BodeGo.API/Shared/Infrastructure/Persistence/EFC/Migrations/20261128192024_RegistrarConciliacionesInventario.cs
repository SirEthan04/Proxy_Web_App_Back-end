using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BodeGo.API.Shared.Infrastructure.Persistence.EFC.Migrations
{
    /// <inheritdoc />
    public partial class RegistrarConciliacionesInventario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "expected_product_version",
                table: "inventory_count_items",
                type: "int",
                nullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_inventory_count_items_id_count_id_product_id",
                table: "inventory_count_items",
                columns: new[] { "id", "count_id", "product_id" });

            migrationBuilder.CreateTable(
                name: "inventory_reconciliations",
                columns: table => new
                {
                    id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    count_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    user_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    idempotency_key = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    request_hash = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    reason = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    applied_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inventory_reconciliations", x => x.id);
                    table.UniqueConstraint("AK_inventory_reconciliations_id_count_id", x => new { x.id, x.count_id });
                    table.CheckConstraint("ck_reconciliations_reason", "CHAR_LENGTH(TRIM(reason)) > 0");
                    table.ForeignKey(
                        name: "FK_inventory_reconciliations_inventory_counts_count_id",
                        column: x => x.count_id,
                        principalTable: "inventory_counts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inventory_reconciliations_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "inventory_reconciliation_items",
                columns: table => new
                {
                    id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    reconciliation_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    count_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    count_item_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    product_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    lot_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    previous_quantity = table.Column<int>(type: "int", nullable: false),
                    resulting_quantity = table.Column<int>(type: "int", nullable: false),
                    quantity_delta = table.Column<int>(type: "int", nullable: false),
                    movement_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inventory_reconciliation_items", x => x.id);
                    table.CheckConstraint("ck_reconciliation_movement", "(quantity_delta = 0 AND movement_id IS NULL) OR (quantity_delta <> 0 AND movement_id IS NOT NULL)");
                    table.CheckConstraint("ck_reconciliation_quantities", "previous_quantity >= 0 AND resulting_quantity >= 0 AND quantity_delta = resulting_quantity - previous_quantity");
                    table.ForeignKey(
                        name: "FK_inventory_reconciliation_items_inventory_count_items_count_i~",
                        columns: x => new { x.count_item_id, x.count_id, x.product_id },
                        principalTable: "inventory_count_items",
                        principalColumns: new[] { "id", "count_id", "product_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inventory_reconciliation_items_inventory_movements_movement_~",
                        column: x => x.movement_id,
                        principalTable: "inventory_movements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inventory_reconciliation_items_inventory_reconciliations_rec~",
                        columns: x => new { x.reconciliation_id, x.count_id },
                        principalTable: "inventory_reconciliations",
                        principalColumns: new[] { "id", "count_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_inventory_reconciliation_items_product_lots_lot_id_product_id",
                        columns: x => new { x.lot_id, x.product_id },
                        principalTable: "product_lots",
                        principalColumns: new[] { "id", "product_id" },
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.AddCheckConstraint(
                name: "ck_inventory_count_version",
                table: "inventory_count_items",
                sql: "expected_product_version IS NULL OR expected_product_version >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_reconciliation_items_count_item_id_count_id_produc~",
                table: "inventory_reconciliation_items",
                columns: new[] { "count_item_id", "count_id", "product_id" });

            migrationBuilder.CreateIndex(
                name: "IX_inventory_reconciliation_items_lot_id_product_id",
                table: "inventory_reconciliation_items",
                columns: new[] { "lot_id", "product_id" });

            migrationBuilder.CreateIndex(
                name: "IX_inventory_reconciliation_items_movement_id",
                table: "inventory_reconciliation_items",
                column: "movement_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inventory_reconciliation_items_reconciliation_id_count_id",
                table: "inventory_reconciliation_items",
                columns: new[] { "reconciliation_id", "count_id" });

            migrationBuilder.CreateIndex(
                name: "IX_inventory_reconciliation_items_reconciliation_id_count_item_~",
                table: "inventory_reconciliation_items",
                columns: new[] { "reconciliation_id", "count_item_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inventory_reconciliations_count_id",
                table: "inventory_reconciliations",
                column: "count_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inventory_reconciliations_count_id_idempotency_key",
                table: "inventory_reconciliations",
                columns: new[] { "count_id", "idempotency_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_inventory_reconciliations_user_id",
                table: "inventory_reconciliations",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException("Esta migracion conserva historial de conciliaciones y no admite reversion automatica. Utilice una migracion correctiva hacia adelante.");
        }
    }
}