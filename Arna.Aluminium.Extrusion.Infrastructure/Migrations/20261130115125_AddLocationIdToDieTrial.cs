using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLocationIdToDieTrial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "DieTrial",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_LocationId",
                table: "DieTrial",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_DieTrial_WarehouseLocation",
                table: "DieTrial",
                column: "LocationId",
                principalTable: "WarehouseLocation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DieTrial_WarehouseLocation",
                table: "DieTrial");

            migrationBuilder.DropIndex(
                name: "IX_DieTrial_LocationId",
                table: "DieTrial");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "DieTrial");
        }
    }
}
