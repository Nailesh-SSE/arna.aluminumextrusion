using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCavityAndDieTypeToDiePreparation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CavityCount",
                table: "DiePreparation",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "DieType",
                table: "DiePreparation",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CavityCount",
                table: "DiePreparation");

            migrationBuilder.DropColumn(
                name: "DieType",
                table: "DiePreparation");
        }
    }
}
