using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPlantIdToRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Role_BranchId_RoleName' AND object_id = OBJECT_ID('dbo.Role'))
    DROP INDEX [IX_Role_BranchId_RoleName] ON [dbo].[Role];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Role_CompanyId_RoleName' AND object_id = OBJECT_ID('dbo.Role'))
    DROP INDEX [IX_Role_CompanyId_RoleName] ON [dbo].[Role];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Role_CompanyId' AND object_id = OBJECT_ID('dbo.Role'))
    DROP INDEX [IX_Role_CompanyId] ON [dbo].[Role];
");

            migrationBuilder.AddColumn<int>(
                name: "PlantId",
                table: "Role",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Role_CompanyId_BranchId_PlantId_RoleName",
                table: "Role",
                columns: new[] { "CompanyId", "BranchId", "PlantId", "RoleName" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Role_PlantId",
                table: "Role",
                column: "PlantId");

            migrationBuilder.AddForeignKey(
                name: "FK_Role_Plant",
                table: "Role",
                column: "PlantId",
                principalTable: "Plant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Role_Plant",
                table: "Role");

            migrationBuilder.DropIndex(
                name: "IX_Role_CompanyId_BranchId_PlantId_RoleName",
                table: "Role");

            migrationBuilder.DropIndex(
                name: "IX_Role_PlantId",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "PlantId",
                table: "Role");

            migrationBuilder.CreateIndex(
                name: "IX_Role_BranchId_RoleName",
                table: "Role",
                columns: new[] { "BranchId", "RoleName" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Role_CompanyId",
                table: "Role",
                column: "CompanyId");
        }
    }
}
