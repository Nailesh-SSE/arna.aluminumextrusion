using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionQualityCheckTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AgeingBatchItemId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DieTrialId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HeadOfficeId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InspectedQuantity",
                table: "QualityCheck",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InspectedWeight",
                table: "QualityCheck",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OverallResult",
                table: "QualityCheck",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductionBatchId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductionOperationId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QualityPlanCheckpointId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RawMaterialLotId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RequestKey",
                table: "QualityCheck",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReworkResultId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "QualityCheck",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubjectType",
                table: "QualityCheck",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SurfaceTreatmentItemId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SurfaceTreatmentOrderId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UomId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WIPBatchId",
                table: "QualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProductionQualityCheck",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    CheckNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SubjectType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    QualityPlanCheckpointId = table.Column<int>(type: "int", nullable: true),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: true),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: true),
                    WIPBatchId = table.Column<int>(type: "int", nullable: true),
                    AgeingBatchItemId = table.Column<int>(type: "int", nullable: true),
                    SurfaceTreatmentOrderId = table.Column<int>(type: "int", nullable: true),
                    SurfaceTreatmentItemId = table.Column<int>(type: "int", nullable: true),
                    ReworkResultId = table.Column<int>(type: "int", nullable: true),
                    DieTrialId = table.Column<int>(type: "int", nullable: true),
                    InspectedQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    InspectedWeight = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    UomId = table.Column<int>(type: "int", nullable: true),
                    InspectorUserId = table.Column<int>(type: "int", nullable: true),
                    CheckDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OverallResult = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    IsConditionalApproval = table.Column<bool>(type: "bit", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RequestKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionQualityCheck", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionQualityCheck_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionQualityCheck_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionQualityCheck_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionQualityCheck_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionQualityCheck_CompanyId",
                table: "ProductionQualityCheck",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionQualityCheck_HeadOfficeId_CompanyId_PlantId_IsDelete",
                table: "ProductionQualityCheck",
                columns: new[] { "HeadOfficeId", "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionQualityCheck_PlantId_CheckNo",
                table: "ProductionQualityCheck",
                columns: new[] { "PlantId", "CheckNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionQualityCheck_PlantId_RequestKey",
                table: "ProductionQualityCheck",
                columns: new[] { "PlantId", "RequestKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductionQualityCheck_StatusId",
                table: "ProductionQualityCheck",
                column: "StatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductionQualityCheck");

            migrationBuilder.DropColumn(
                name: "AgeingBatchItemId",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "DieTrialId",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "HeadOfficeId",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "InspectedQuantity",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "InspectedWeight",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "OverallResult",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "ProductionBatchId",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "ProductionOperationId",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "QualityPlanCheckpointId",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "RawMaterialLotId",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "RequestKey",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "ReworkResultId",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "SubjectType",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "SurfaceTreatmentItemId",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "SurfaceTreatmentOrderId",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "UomId",
                table: "QualityCheck");

            migrationBuilder.DropColumn(
                name: "WIPBatchId",
                table: "QualityCheck");
        }
    }
}
