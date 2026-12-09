using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kupido.Api.Data.Migrations
{
    /// <summary>
    /// Verkäufer am Inserat (REQ-INS-01, #55). Setzt eine leere Tabelle "Listings" voraus:
    /// Bestehende Zeilen bekämen SellerId = 00000000-…, das auf keinen Benutzer zeigt,
    /// daher schlägt AddForeignKey bei vorhandenen Inseraten bewusst fehl.
    /// Abhilfe lokal: Inserate (und Favoriten) löschen oder `docker compose down -v`.
    /// </summary>
    public partial class AddListingSeller : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SellerId",
                table: "Listings",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Listings_SellerId",
                table: "Listings",
                column: "SellerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Listings_Users_SellerId",
                table: "Listings",
                column: "SellerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Listings_Users_SellerId",
                table: "Listings");

            migrationBuilder.DropIndex(
                name: "IX_Listings_SellerId",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "SellerId",
                table: "Listings");
        }
    }
}
