using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BodeGo.API.Shared.Infrastructure.Persistence.EFC.Migrations
{
    /// <inheritdoc />
    public partial class RegistrarLotesRecepcion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "received_expiration_date",
                table: "purchase_items",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "received_lot_code",
                table: "purchase_items",
                type: "varchar(80)",
                maxLength: 80,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "received_expiration_date",
                table: "purchase_items");

            migrationBuilder.DropColumn(
                name: "received_lot_code",
                table: "purchase_items");
        }
    }
}
