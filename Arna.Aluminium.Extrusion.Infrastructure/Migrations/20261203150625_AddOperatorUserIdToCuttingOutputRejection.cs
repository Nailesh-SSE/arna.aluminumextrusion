using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOperatorUserIdToCuttingOutputRejection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OperatorUserId",
                table: "ProductionRejection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OperatorUserId",
                table: "ProductionOutput",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OperatorUserId",
                table: "CuttingLog",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_OperatorUserId",
                table: "ProductionRejection",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_OperatorUserId",
                table: "ProductionOutput",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_OperatorUserId",
                table: "CuttingLog",
                column: "OperatorUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CuttingLog_OperatorUser",
                table: "CuttingLog",
                column: "OperatorUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionOutput_OperatorUser",
                table: "ProductionOutput",
                column: "OperatorUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionRejection_OperatorUser",
                table: "ProductionRejection",
                column: "OperatorUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.Sql(@"
                UPDATE pr SET OperatorUserId = pr.CreatedBy
                FROM ProductionRejection pr
                INNER JOIN Users u ON pr.CreatedBy = u.Id
                WHERE pr.OperatorUserId IS NULL;

                UPDATE po SET OperatorUserId = po.CreatedBy
                FROM ProductionOutput po
                INNER JOIN Users u ON po.CreatedBy = u.Id
                WHERE po.OperatorUserId IS NULL;

                UPDATE cl SET OperatorUserId = cl.CreatedBy
                FROM CuttingLog cl
                INNER JOIN Users u ON cl.CreatedBy = u.Id
                WHERE cl.OperatorUserId IS NULL;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CuttingLog_OperatorUser",
                table: "CuttingLog");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionOutput_OperatorUser",
                table: "ProductionOutput");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionRejection_OperatorUser",
                table: "ProductionRejection");

            migrationBuilder.DropIndex(
                name: "IX_ProductionRejection_OperatorUserId",
                table: "ProductionRejection");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOutput_OperatorUserId",
                table: "ProductionOutput");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLog_OperatorUserId",
                table: "CuttingLog");

            migrationBuilder.DropColumn(
                name: "OperatorUserId",
                table: "ProductionRejection");

            migrationBuilder.DropColumn(
                name: "OperatorUserId",
                table: "ProductionOutput");

            migrationBuilder.DropColumn(
                name: "OperatorUserId",
                table: "CuttingLog");
        }
    }
}
