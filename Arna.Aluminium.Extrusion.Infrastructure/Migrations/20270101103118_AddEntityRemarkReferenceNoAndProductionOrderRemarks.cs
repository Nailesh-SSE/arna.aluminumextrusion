using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEntityRemarkReferenceNoAndProductionOrderRemarks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EntityRemark_ModuleName_EntityId_IsDelete_CreatedOn",
                table: "EntityRemark");

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "ProductionOrder",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EntityReferenceNo",
                table: "EntityRemark",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EntityRemark_ModuleName_EntityName_EntityId_IsDelete_CreatedOn",
                table: "EntityRemark",
                columns: new[] { "ModuleName", "EntityName", "EntityId", "IsDelete", "CreatedOn" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EntityRemark_ModuleName_EntityName_EntityId_IsDelete_CreatedOn",
                table: "EntityRemark");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "ProductionOrder");

            migrationBuilder.DropColumn(
                name: "EntityReferenceNo",
                table: "EntityRemark");

            migrationBuilder.CreateIndex(
                name: "IX_EntityRemark_ModuleName_EntityId_IsDelete_CreatedOn",
                table: "EntityRemark",
                columns: new[] { "ModuleName", "EntityId", "IsDelete", "CreatedOn" });
        }
    }
}
