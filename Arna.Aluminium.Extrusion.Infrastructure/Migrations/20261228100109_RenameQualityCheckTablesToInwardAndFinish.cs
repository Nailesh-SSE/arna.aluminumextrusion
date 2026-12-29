using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameQualityCheckTablesToInwardAndFinish : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NonConformance_QualityCheck_QualityCheckId",
                table: "NonConformance");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionQualityCheck_Company_CompanyId",
                table: "ProductionQualityCheck");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionQualityCheck_HeadOffice_HeadOfficeId",
                table: "ProductionQualityCheck");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionQualityCheck_Plant_PlantId",
                table: "ProductionQualityCheck");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionQualityCheck_StatusMaster_StatusId",
                table: "ProductionQualityCheck");

            migrationBuilder.DropForeignKey(
                name: "FK_QualityInspectionResult_QualityCheck_QualityCheckId",
                table: "QualityInspectionResult");

            migrationBuilder.DropForeignKey(
                name: "FK_QualityInspectionSample_QualityCheck_QualityCheckId",
                table: "QualityInspectionSample");

            migrationBuilder.DropForeignKey(
                name: "FK_QualityRelease_QualityCheck_QualityCheckId",
                table: "QualityRelease");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductionQualityCheck",
                table: "ProductionQualityCheck");

            migrationBuilder.RenameTable(
                name: "QualityCheck",
                newName: "InwardQualityCheck");

            migrationBuilder.RenameTable(
                name: "ProductionQualityCheck",
                newName: "FinishQualityCheck");

            migrationBuilder.RenameIndex(
                name: "IX_QualityCheck_StatusId",
                table: "InwardQualityCheck",
                newName: "IX_InwardQualityCheck_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_QualityCheck_PlantId",
                table: "InwardQualityCheck",
                newName: "IX_InwardQualityCheck_PlantId");

            migrationBuilder.RenameIndex(
                name: "IX_QualityCheck_IsDelete_IsActive",
                table: "InwardQualityCheck",
                newName: "IX_InwardQualityCheck_IsDelete_IsActive");

            migrationBuilder.RenameIndex(
                name: "IX_QualityCheck_InspectorUserId",
                table: "InwardQualityCheck",
                newName: "IX_InwardQualityCheck_InspectorUserId");

            migrationBuilder.RenameIndex(
                name: "IX_QualityCheck_GoodsReceiptId",
                table: "InwardQualityCheck",
                newName: "IX_InwardQualityCheck_GoodsReceiptId");

            migrationBuilder.RenameIndex(
                name: "IX_QualityCheck_DiePreparationId",
                table: "InwardQualityCheck",
                newName: "IX_InwardQualityCheck_DiePreparationId");

            migrationBuilder.RenameIndex(
                name: "IX_QualityCheck_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "InwardQualityCheck",
                newName: "IX_InwardQualityCheck_CompanyId_PlantId_IsDelete_CreatedOn");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionQualityCheck_StatusId",
                table: "FinishQualityCheck",
                newName: "IX_FinishQualityCheck_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionQualityCheck_PlantId_RequestKey",
                table: "FinishQualityCheck",
                newName: "IX_FinishQualityCheck_PlantId_RequestKey");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionQualityCheck_PlantId_CheckNo",
                table: "FinishQualityCheck",
                newName: "IX_FinishQualityCheck_PlantId_CheckNo");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionQualityCheck_HeadOfficeId_CompanyId_PlantId_IsDelete",
                table: "FinishQualityCheck",
                newName: "IX_FinishQualityCheck_HeadOfficeId_CompanyId_PlantId_IsDelete");

            migrationBuilder.RenameIndex(
                name: "IX_ProductionQualityCheck_CompanyId",
                table: "FinishQualityCheck",
                newName: "IX_FinishQualityCheck_CompanyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FinishQualityCheck",
                table: "FinishQualityCheck",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FinishQualityCheck_Company_CompanyId",
                table: "FinishQualityCheck",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FinishQualityCheck_HeadOffice_HeadOfficeId",
                table: "FinishQualityCheck",
                column: "HeadOfficeId",
                principalTable: "HeadOffice",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FinishQualityCheck_Plant_PlantId",
                table: "FinishQualityCheck",
                column: "PlantId",
                principalTable: "Plant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FinishQualityCheck_StatusMaster_StatusId",
                table: "FinishQualityCheck",
                column: "StatusId",
                principalTable: "StatusMaster",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NonConformance_InwardQualityCheck_QualityCheckId",
                table: "NonConformance",
                column: "QualityCheckId",
                principalTable: "InwardQualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QualityInspectionResult_InwardQualityCheck_QualityCheckId",
                table: "QualityInspectionResult",
                column: "QualityCheckId",
                principalTable: "InwardQualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QualityInspectionSample_InwardQualityCheck_QualityCheckId",
                table: "QualityInspectionSample",
                column: "QualityCheckId",
                principalTable: "InwardQualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QualityRelease_InwardQualityCheck_QualityCheckId",
                table: "QualityRelease",
                column: "QualityCheckId",
                principalTable: "InwardQualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FinishQualityCheck_Company_CompanyId",
                table: "FinishQualityCheck");

            migrationBuilder.DropForeignKey(
                name: "FK_FinishQualityCheck_HeadOffice_HeadOfficeId",
                table: "FinishQualityCheck");

            migrationBuilder.DropForeignKey(
                name: "FK_FinishQualityCheck_Plant_PlantId",
                table: "FinishQualityCheck");

            migrationBuilder.DropForeignKey(
                name: "FK_FinishQualityCheck_StatusMaster_StatusId",
                table: "FinishQualityCheck");

            migrationBuilder.DropForeignKey(
                name: "FK_NonConformance_InwardQualityCheck_QualityCheckId",
                table: "NonConformance");

            migrationBuilder.DropForeignKey(
                name: "FK_QualityInspectionResult_InwardQualityCheck_QualityCheckId",
                table: "QualityInspectionResult");

            migrationBuilder.DropForeignKey(
                name: "FK_QualityInspectionSample_InwardQualityCheck_QualityCheckId",
                table: "QualityInspectionSample");

            migrationBuilder.DropForeignKey(
                name: "FK_QualityRelease_InwardQualityCheck_QualityCheckId",
                table: "QualityRelease");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FinishQualityCheck",
                table: "FinishQualityCheck");

            migrationBuilder.RenameTable(
                name: "InwardQualityCheck",
                newName: "QualityCheck");

            migrationBuilder.RenameTable(
                name: "FinishQualityCheck",
                newName: "ProductionQualityCheck");

            migrationBuilder.RenameIndex(
                name: "IX_InwardQualityCheck_StatusId",
                table: "QualityCheck",
                newName: "IX_QualityCheck_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_InwardQualityCheck_PlantId",
                table: "QualityCheck",
                newName: "IX_QualityCheck_PlantId");

            migrationBuilder.RenameIndex(
                name: "IX_InwardQualityCheck_IsDelete_IsActive",
                table: "QualityCheck",
                newName: "IX_QualityCheck_IsDelete_IsActive");

            migrationBuilder.RenameIndex(
                name: "IX_InwardQualityCheck_InspectorUserId",
                table: "QualityCheck",
                newName: "IX_QualityCheck_InspectorUserId");

            migrationBuilder.RenameIndex(
                name: "IX_InwardQualityCheck_GoodsReceiptId",
                table: "QualityCheck",
                newName: "IX_QualityCheck_GoodsReceiptId");

            migrationBuilder.RenameIndex(
                name: "IX_InwardQualityCheck_DiePreparationId",
                table: "QualityCheck",
                newName: "IX_QualityCheck_DiePreparationId");

            migrationBuilder.RenameIndex(
                name: "IX_InwardQualityCheck_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "QualityCheck",
                newName: "IX_QualityCheck_CompanyId_PlantId_IsDelete_CreatedOn");

            migrationBuilder.RenameIndex(
                name: "IX_FinishQualityCheck_StatusId",
                table: "ProductionQualityCheck",
                newName: "IX_ProductionQualityCheck_StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_FinishQualityCheck_PlantId_RequestKey",
                table: "ProductionQualityCheck",
                newName: "IX_ProductionQualityCheck_PlantId_RequestKey");

            migrationBuilder.RenameIndex(
                name: "IX_FinishQualityCheck_PlantId_CheckNo",
                table: "ProductionQualityCheck",
                newName: "IX_ProductionQualityCheck_PlantId_CheckNo");

            migrationBuilder.RenameIndex(
                name: "IX_FinishQualityCheck_HeadOfficeId_CompanyId_PlantId_IsDelete",
                table: "ProductionQualityCheck",
                newName: "IX_ProductionQualityCheck_HeadOfficeId_CompanyId_PlantId_IsDelete");

            migrationBuilder.RenameIndex(
                name: "IX_FinishQualityCheck_CompanyId",
                table: "ProductionQualityCheck",
                newName: "IX_ProductionQualityCheck_CompanyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductionQualityCheck",
                table: "ProductionQualityCheck",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NonConformance_QualityCheck_QualityCheckId",
                table: "NonConformance",
                column: "QualityCheckId",
                principalTable: "QualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionQualityCheck_Company_CompanyId",
                table: "ProductionQualityCheck",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionQualityCheck_HeadOffice_HeadOfficeId",
                table: "ProductionQualityCheck",
                column: "HeadOfficeId",
                principalTable: "HeadOffice",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionQualityCheck_Plant_PlantId",
                table: "ProductionQualityCheck",
                column: "PlantId",
                principalTable: "Plant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionQualityCheck_StatusMaster_StatusId",
                table: "ProductionQualityCheck",
                column: "StatusId",
                principalTable: "StatusMaster",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QualityInspectionResult_QualityCheck_QualityCheckId",
                table: "QualityInspectionResult",
                column: "QualityCheckId",
                principalTable: "QualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QualityInspectionSample_QualityCheck_QualityCheckId",
                table: "QualityInspectionSample",
                column: "QualityCheckId",
                principalTable: "QualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QualityRelease_QualityCheck_QualityCheckId",
                table: "QualityRelease",
                column: "QualityCheckId",
                principalTable: "QualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
