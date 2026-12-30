using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyIdFkToPlant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Plant",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(@"
IF EXISTS (
    SELECT 1 FROM sys.foreign_keys fk
    INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
    WHERE fk.name = 'FK_Plant_Company'
      AND OBJECT_NAME(fk.parent_object_id) = 'Plant'
      AND COL_NAME(fkc.parent_object_id, fkc.parent_column_id) = 'BranchId'
)
    EXEC sp_rename N'[dbo].[FK_Plant_Company]', N'FK_Plant_Branch', N'OBJECT';

UPDATE p SET p.CompanyId = b.CompanyId
FROM [dbo].[Plant] p
INNER JOIN [dbo].[Branch] b ON b.Id = p.BranchId
WHERE p.CompanyId IS NULL AND b.CompanyId IS NOT NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_Plant_CompanyId",
                table: "Plant",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Plant_Company",
                table: "Plant",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plant_Company",
                table: "Plant");

            migrationBuilder.DropIndex(
                name: "IX_Plant_CompanyId",
                table: "Plant");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Plant");
        }
    }
}
