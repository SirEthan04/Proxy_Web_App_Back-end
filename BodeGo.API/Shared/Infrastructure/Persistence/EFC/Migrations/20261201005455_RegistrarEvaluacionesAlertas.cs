using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BodeGo.API.Shared.Infrastructure.Persistence.EFC.Migrations
{
    /// <inheritdoc />
    public partial class RegistrarEvaluacionesAlertas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_alerts_attendance",
                table: "alerts");

            migrationBuilder.DropCheckConstraint(
                name: "ck_alerts_status",
                table: "alerts");

            migrationBuilder.AddColumn<string>(
                name: "active_key",
                table: "alerts",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "condition",
                table: "alerts",
                type: "varchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "evaluation_id",
                table: "alerts",
                type: "varchar(36)",
                maxLength: 36,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "evidence_json",
                table: "alerts",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "resolution_reason",
                table: "alerts",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "resolved_at",
                table: "alerts",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "alert_evaluations",
                columns: table => new
                {
                    id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    user_id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    idempotency_key = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false),
                    request_hash = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                    reason = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    evaluated_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    rules_version = table.Column<int>(type: "int", nullable: false),
                    evidence_json = table.Column<string>(type: "longtext", nullable: false),
                    result_json = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alert_evaluations", x => x.id);
                    table.CheckConstraint("ck_alert_evaluation_json", "JSON_VALID(evidence_json) AND JSON_VALID(result_json)");
                    table.CheckConstraint("ck_alert_evaluation_reason", "CHAR_LENGTH(TRIM(reason)) > 0 AND rules_version >= 0");
                    table.ForeignKey(
                        name: "FK_alert_evaluations_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "alert_rules",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    advance_days = table.Column<int>(type: "int", nullable: false),
                    low_stock_enabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    out_of_stock_enabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    expiring_enabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    expired_enabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alert_rules", x => x.id);
                    table.CheckConstraint("ck_alert_rules_singleton", "id = 1");
                    table.CheckConstraint("ck_alert_rules_values", "advance_days BETWEEN 0 AND 365 AND version >= 0");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "alert_rules",
                columns: new[] { "id", "advance_days", "expired_enabled", "expiring_enabled", "low_stock_enabled", "out_of_stock_enabled", "version" },
                values: new object[] { 1, 7, true, true, true, true, 0 });

            migrationBuilder.CreateIndex(
                name: "IX_alerts_active_key",
                table: "alerts",
                column: "active_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_alerts_evaluation_id",
                table: "alerts",
                column: "evaluation_id");

            migrationBuilder.AddCheckConstraint(
                name: "ck_alerts_attendance",
                table: "alerts",
                sql: "((attended_at IS NULL AND attended_by_user_id IS NULL AND status <> 'Attended') OR (attended_at IS NOT NULL AND attended_by_user_id IS NOT NULL AND attended_at >= created_at AND status <> 'Pending'))");

            migrationBuilder.AddCheckConstraint(
                name: "ck_alerts_condition",
                table: "alerts",
                sql: "`condition` IS NULL OR (`condition` = 'LowStock' AND alert_type = 'LowStock' AND lot_id IS NULL) OR (`condition` = 'OutOfStock' AND alert_type = 'OutOfStock' AND lot_id IS NULL) OR (`condition` IN ('ExpiringLot','ExpiredLot') AND alert_type = 'Expiration' AND lot_id IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_alerts_managed",
                table: "alerts",
                sql: "(`condition` IS NULL AND evidence_json IS NULL AND evaluation_id IS NULL AND active_key IS NULL AND resolved_at IS NULL AND resolution_reason IS NULL AND status <> 'Resolved') OR (`condition` IS NOT NULL AND evidence_json IS NOT NULL AND JSON_VALID(evidence_json) AND evaluation_id IS NOT NULL AND ((status <> 'Resolved' AND active_key IS NOT NULL AND resolved_at IS NULL AND resolution_reason IS NULL) OR (status = 'Resolved' AND active_key IS NULL AND resolved_at IS NOT NULL AND resolved_at >= created_at AND resolution_reason IS NOT NULL AND (attended_at IS NULL OR resolved_at >= attended_at))))");

            migrationBuilder.AddCheckConstraint(
                name: "ck_alerts_status",
                table: "alerts",
                sql: "status IN ('Pending', 'Attended', 'Resolved')");

            migrationBuilder.CreateIndex(
                name: "IX_alert_evaluations_idempotency_key",
                table: "alert_evaluations",
                column: "idempotency_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_alert_evaluations_user_id",
                table: "alert_evaluations",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_alerts_alert_evaluations_evaluation_id",
                table: "alerts",
                column: "evaluation_id",
                principalTable: "alert_evaluations",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException("El historial de Monitoring no admite reversion automatica. Utilice una migracion correctiva hacia adelante.");
        }
    }
}