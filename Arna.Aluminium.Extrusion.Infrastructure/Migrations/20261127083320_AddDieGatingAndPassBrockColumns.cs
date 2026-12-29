using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDieGatingAndPassBrockColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasBrock",
                table: "DieTrial",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasPass",
                table: "DieTrial",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDieBroken",
                table: "DieTrial",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasReadyForTrial",
                table: "DiePreparation",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DieBluePrintsDocument",
                table: "DieBluePrints",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasReadyForPreparation",
                table: "DieBluePrints",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasBrock",
                table: "DieTrial");

            migrationBuilder.DropColumn(
                name: "HasPass",
                table: "DieTrial");

            migrationBuilder.DropColumn(
                name: "IsDieBroken",
                table: "DieTrial");

            migrationBuilder.DropColumn(
                name: "HasReadyForTrial",
                table: "DiePreparation");

            migrationBuilder.DropColumn(
                name: "DieBluePrintsDocument",
                table: "DieBluePrints");

            migrationBuilder.DropColumn(
                name: "HasReadyForPreparation",
                table: "DieBluePrints");
        }
    }
}
