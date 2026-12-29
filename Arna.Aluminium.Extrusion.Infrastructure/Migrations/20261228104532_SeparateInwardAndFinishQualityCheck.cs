using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeparateInwardAndFinishQualityCheck : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.DropColumn(
                name: "AgeingBatchItemId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "DieTrialId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "HeadOfficeId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "InspectedQuantity",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "InspectedWeight",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "OverallResult",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "ProductionBatchId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "ProductionOperationId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "QualityPlanCheckpointId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "RawMaterialLotId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "RequestKey",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "ReworkResultId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "SubjectType",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "SurfaceTreatmentItemId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "SurfaceTreatmentOrderId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "UomId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "WIPBatchId",
                table: "InwardQualityCheck");

            migrationBuilder.AddForeignKey(
                name: "FK_NonConformance_FinishQualityCheck_QualityCheckId",
                table: "NonConformance",
                column: "QualityCheckId",
                principalTable: "FinishQualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QualityInspectionResult_FinishQualityCheck_QualityCheckId",
                table: "QualityInspectionResult",
                column: "QualityCheckId",
                principalTable: "FinishQualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QualityInspectionSample_FinishQualityCheck_QualityCheckId",
                table: "QualityInspectionSample",
                column: "QualityCheckId",
                principalTable: "FinishQualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QualityRelease_FinishQualityCheck_QualityCheckId",
                table: "QualityRelease",
                column: "QualityCheckId",
                principalTable: "FinishQualityCheck",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NonConformance_FinishQualityCheck_QualityCheckId",
                table: "NonConformance");

            migrationBuilder.DropForeignKey(
                name: "FK_QualityInspectionResult_FinishQualityCheck_QualityCheckId",
                table: "QualityInspectionResult");

            migrationBuilder.DropForeignKey(
                name: "FK_QualityInspectionSample_FinishQualityCheck_QualityCheckId",
                table: "QualityInspectionSample");

            migrationBuilder.DropForeignKey(
                name: "FK_QualityRelease_FinishQualityCheck_QualityCheckId",
                table: "QualityRelease");

            migrationBuilder.AddColumn<int>(
                name: "AgeingBatchItemId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DieTrialId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HeadOfficeId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InspectedQuantity",
                table: "InwardQualityCheck",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InspectedWeight",
                table: "InwardQualityCheck",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OverallResult",
                table: "InwardQualityCheck",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductionBatchId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductionOperationId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QualityPlanCheckpointId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RawMaterialLotId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RequestKey",
                table: "InwardQualityCheck",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReworkResultId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "InwardQualityCheck",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubjectType",
                table: "InwardQualityCheck",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SurfaceTreatmentItemId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SurfaceTreatmentOrderId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UomId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WIPBatchId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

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
    }
}
