using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddExtrusionConcurrencyAndSequences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_StretchingLog_CompanyId",
                table: "StretchingLog");

            migrationBuilder.DropIndex(
                name: "IX_StretchingLog_ExtrusionRunId",
                table: "StretchingLog");

            migrationBuilder.DropIndex(
                name: "IX_StretchingLog_OperatorUserId",
                table: "StretchingLog");

            migrationBuilder.DropIndex(
                name: "IX_StretchingLog_ProductionOperationId",
                table: "StretchingLog");

            migrationBuilder.DropIndex(
                name: "IX_ProductionRejection_CompanyId",
                table: "ProductionRejection");

            migrationBuilder.DropIndex(
                name: "IX_ProductionRejection_ProductionBatchId",
                table: "ProductionRejection");

            migrationBuilder.DropIndex(
                name: "IX_ProductionRejection_ProductionOperationId",
                table: "ProductionRejection");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOutput_CompanyId",
                table: "ProductionOutput");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOutput_ProductionBatchId",
                table: "ProductionOutput");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOutput_ProductionOperationId",
                table: "ProductionOutput");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOperationOperator_ProductionOperationId",
                table: "ProductionOperationOperator");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOperation_CompanyId",
                table: "ProductionOperation");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOperation_ProductionOrderItemId",
                table: "ProductionOperation");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOperation_StatusId",
                table: "ProductionOperation");

            migrationBuilder.DropIndex(
                name: "IX_ProductionBatch_ProductionOrderItemId",
                table: "ProductionBatch");

            migrationBuilder.DropIndex(
                name: "IX_JobCardWorker_ProductionOperationId",
                table: "JobCardWorker");

            migrationBuilder.DropIndex(
                name: "IX_JobCardOperation_ProductionOperationId",
                table: "JobCardOperation");

            migrationBuilder.DropIndex(
                name: "IX_JobCard_ProductionOrderId",
                table: "JobCard");

            migrationBuilder.DropIndex(
                name: "IX_ExtrusionRunItem_BilletHeatingChargeItemId",
                table: "ExtrusionRunItem");

            migrationBuilder.DropIndex(
                name: "IX_ExtrusionRun_OperatorUserId",
                table: "ExtrusionRun");

            migrationBuilder.DropIndex(
                name: "IX_ExtrusionRun_ProductionOperationId",
                table: "ExtrusionRun");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLogItem_CuttingLogId",
                table: "CuttingLogItem");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLogItem_ProductionBatchId",
                table: "CuttingLogItem");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLog_CompanyId",
                table: "CuttingLog");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLog_OperatorUserId",
                table: "CuttingLog");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLog_ProductionOperationId",
                table: "CuttingLog");

            migrationBuilder.DropIndex(
                name: "IX_CoolingLog_CompanyId",
                table: "CoolingLog");

            migrationBuilder.DropIndex(
                name: "IX_CoolingLog_ExtrusionRunId",
                table: "CoolingLog");

            migrationBuilder.DropIndex(
                name: "IX_CoolingLog_OperatorUserId",
                table: "CoolingLog");

            migrationBuilder.DropIndex(
                name: "IX_CoolingLog_ProductionOperationId",
                table: "CoolingLog");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingChargeItem_MaterialIssueItemId",
                table: "BilletHeatingChargeItem");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingCharge_OperatorUserId",
                table: "BilletHeatingCharge");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingCharge_ProductionOperationId",
                table: "BilletHeatingCharge");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingCharge_ProductionOrderId",
                table: "BilletHeatingCharge");

            migrationBuilder.AddColumn<DateTime>(
                name: "ClaimedAtUtc",
                table: "StretchingLog",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClaimedByUserId",
                table: "StretchingLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "StretchingLog",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "ProductionOperation",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AllocatedQuantity",
                table: "JobCardWorker",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "JobCard",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClaimedAtUtc",
                table: "ExtrusionRun",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClaimedByUserId",
                table: "ExtrusionRun",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "ExtrusionRun",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClaimedAtUtc",
                table: "CuttingLog",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClaimedByUserId",
                table: "CuttingLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "CuttingLog",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClaimedAtUtc",
                table: "CoolingLog",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClaimedByUserId",
                table: "CoolingLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "CoolingLog",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClaimedAtUtc",
                table: "BilletHeatingCharge",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClaimedByUserId",
                table: "BilletHeatingCharge",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "BilletHeatingCharge",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DocumentSequence",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    Prefix = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PeriodKey = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LastNumber = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentSequence", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "TechnicalFeasibilityReview",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "StretchingLog",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_ExtrusionRunId_IsDelete",
                table: "StretchingLog",
                columns: new[] { "ExtrusionRunId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_OperatorUserId_IsDelete_IsActive",
                table: "StretchingLog",
                columns: new[] { "OperatorUserId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_ProductionOperationId_IsDelete",
                table: "StretchingLog",
                columns: new[] { "ProductionOperationId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrder_CompanyId_PlantId_IsDelete_OrderDate_Id",
                table: "SalesOrder",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "OrderDate", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_CompanyId_PlantId_IsDelete_RejectionDateTime",
                table: "ProductionRejection",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "RejectionDateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_ProductionBatchId_IsDelete",
                table: "ProductionRejection",
                columns: new[] { "ProductionBatchId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_ProductionOperationId_IsDelete",
                table: "ProductionRejection",
                columns: new[] { "ProductionOperationId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_CompanyId_PlantId_IsDelete_OutputDateTime",
                table: "ProductionOutput",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "OutputDateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_ProductionBatchId_IsDelete",
                table: "ProductionOutput",
                columns: new[] { "ProductionBatchId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_ProductionOperationId_IsDelete",
                table: "ProductionOutput",
                columns: new[] { "ProductionOperationId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrder_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "ProductionOrder",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperationOperator_ProductionOperationId_UserId_IsDelete_IsActive",
                table: "ProductionOperationOperator",
                columns: new[] { "ProductionOperationId", "UserId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "ProductionOperation",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_ProductionOrderItemId_IsDelete",
                table: "ProductionOperation",
                columns: new[] { "ProductionOrderItemId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_StatusId_IsDelete",
                table: "ProductionOperation",
                columns: new[] { "StatusId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatch_ProductionOrderItemId_IsDelete",
                table: "ProductionBatch",
                columns: new[] { "ProductionOrderItemId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReservation_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "MaterialReservation",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequest_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "MaterialRequest",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssue_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "MaterialIssue",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_JobCardWorker_JobCardId_UserId_IsDelete_IsActive",
                table: "JobCardWorker",
                columns: new[] { "JobCardId", "UserId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_JobCardWorker_ProductionOperationId_UserId_IsDelete_IsActive",
                table: "JobCardWorker",
                columns: new[] { "ProductionOperationId", "UserId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_JobCardOperation_JobCardId_IsDelete",
                table: "JobCardOperation",
                columns: new[] { "JobCardId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_JobCardOperation_ProductionOperationId_IsDelete",
                table: "JobCardOperation",
                columns: new[] { "ProductionOperationId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_JobCard_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "JobCard",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_JobCard_ProductionOrderId_IsDelete",
                table: "JobCard",
                columns: new[] { "ProductionOrderId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRunItem_BilletHeatingChargeItemId_IsDelete",
                table: "ExtrusionRunItem",
                columns: new[] { "BilletHeatingChargeItemId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRunItem_ExtrusionRunId_IsDelete",
                table: "ExtrusionRunItem",
                columns: new[] { "ExtrusionRunId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "ExtrusionRun",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_OperatorUserId_IsDelete_IsActive",
                table: "ExtrusionRun",
                columns: new[] { "OperatorUserId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_ProductionOperationId_IsDelete_StatusId",
                table: "ExtrusionRun",
                columns: new[] { "ProductionOperationId", "IsDelete", "StatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "DieTrial",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_DiePreparation_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "DiePreparation",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_DieBluePrints_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "DieBluePrints",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLogItem_CuttingLogId_IsDelete",
                table: "CuttingLogItem",
                columns: new[] { "CuttingLogId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLogItem_ProductionBatchId_IsDelete",
                table: "CuttingLogItem",
                columns: new[] { "ProductionBatchId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "CuttingLog",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_OperatorUserId_IsDelete_IsActive",
                table: "CuttingLog",
                columns: new[] { "OperatorUserId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_ProductionOperationId_IsDelete",
                table: "CuttingLog",
                columns: new[] { "ProductionOperationId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "CoolingLog",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_ExtrusionRunId_IsDelete",
                table: "CoolingLog",
                columns: new[] { "ExtrusionRunId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_OperatorUserId_IsDelete_IsActive",
                table: "CoolingLog",
                columns: new[] { "OperatorUserId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_ProductionOperationId_IsDelete",
                table: "CoolingLog",
                columns: new[] { "ProductionOperationId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingChargeItem_BilletHeatingChargeId_IsDelete",
                table: "BilletHeatingChargeItem",
                columns: new[] { "BilletHeatingChargeId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingChargeItem_MaterialIssueItemId_IsDelete",
                table: "BilletHeatingChargeItem",
                columns: new[] { "MaterialIssueItemId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "BilletHeatingCharge",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_OperatorUserId_IsDelete_IsActive",
                table: "BilletHeatingCharge",
                columns: new[] { "OperatorUserId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_ProductionOperationId_IsDelete",
                table: "BilletHeatingCharge",
                columns: new[] { "ProductionOperationId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_ProductionOrderId_IsDelete_StatusId",
                table: "BilletHeatingCharge",
                columns: new[] { "ProductionOrderId", "IsDelete", "StatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_DocumentSequence_CompanyId_PlantId_Prefix_PeriodKey",
                table: "DocumentSequence",
                columns: new[] { "CompanyId", "PlantId", "Prefix", "PeriodKey" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentSequence");

            migrationBuilder.DropIndex(
                name: "IX_TechnicalFeasibilityReview_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "TechnicalFeasibilityReview");

            migrationBuilder.DropIndex(
                name: "IX_StretchingLog_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "StretchingLog");

            migrationBuilder.DropIndex(
                name: "IX_StretchingLog_ExtrusionRunId_IsDelete",
                table: "StretchingLog");

            migrationBuilder.DropIndex(
                name: "IX_StretchingLog_OperatorUserId_IsDelete_IsActive",
                table: "StretchingLog");

            migrationBuilder.DropIndex(
                name: "IX_StretchingLog_ProductionOperationId_IsDelete",
                table: "StretchingLog");

            migrationBuilder.DropIndex(
                name: "IX_SalesOrder_CompanyId_PlantId_IsDelete_OrderDate_Id",
                table: "SalesOrder");

            migrationBuilder.DropIndex(
                name: "IX_ProductionRejection_CompanyId_PlantId_IsDelete_RejectionDateTime",
                table: "ProductionRejection");

            migrationBuilder.DropIndex(
                name: "IX_ProductionRejection_ProductionBatchId_IsDelete",
                table: "ProductionRejection");

            migrationBuilder.DropIndex(
                name: "IX_ProductionRejection_ProductionOperationId_IsDelete",
                table: "ProductionRejection");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOutput_CompanyId_PlantId_IsDelete_OutputDateTime",
                table: "ProductionOutput");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOutput_ProductionBatchId_IsDelete",
                table: "ProductionOutput");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOutput_ProductionOperationId_IsDelete",
                table: "ProductionOutput");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOrder_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "ProductionOrder");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOperationOperator_ProductionOperationId_UserId_IsDelete_IsActive",
                table: "ProductionOperationOperator");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOperation_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "ProductionOperation");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOperation_ProductionOrderItemId_IsDelete",
                table: "ProductionOperation");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOperation_StatusId_IsDelete",
                table: "ProductionOperation");

            migrationBuilder.DropIndex(
                name: "IX_ProductionBatch_ProductionOrderItemId_IsDelete",
                table: "ProductionBatch");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReservation_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "MaterialReservation");

            migrationBuilder.DropIndex(
                name: "IX_MaterialRequest_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "MaterialRequest");

            migrationBuilder.DropIndex(
                name: "IX_MaterialIssue_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "MaterialIssue");

            migrationBuilder.DropIndex(
                name: "IX_JobCardWorker_JobCardId_UserId_IsDelete_IsActive",
                table: "JobCardWorker");

            migrationBuilder.DropIndex(
                name: "IX_JobCardWorker_ProductionOperationId_UserId_IsDelete_IsActive",
                table: "JobCardWorker");

            migrationBuilder.DropIndex(
                name: "IX_JobCardOperation_JobCardId_IsDelete",
                table: "JobCardOperation");

            migrationBuilder.DropIndex(
                name: "IX_JobCardOperation_ProductionOperationId_IsDelete",
                table: "JobCardOperation");

            migrationBuilder.DropIndex(
                name: "IX_JobCard_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "JobCard");

            migrationBuilder.DropIndex(
                name: "IX_JobCard_ProductionOrderId_IsDelete",
                table: "JobCard");

            migrationBuilder.DropIndex(
                name: "IX_ExtrusionRunItem_BilletHeatingChargeItemId_IsDelete",
                table: "ExtrusionRunItem");

            migrationBuilder.DropIndex(
                name: "IX_ExtrusionRunItem_ExtrusionRunId_IsDelete",
                table: "ExtrusionRunItem");

            migrationBuilder.DropIndex(
                name: "IX_ExtrusionRun_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "ExtrusionRun");

            migrationBuilder.DropIndex(
                name: "IX_ExtrusionRun_OperatorUserId_IsDelete_IsActive",
                table: "ExtrusionRun");

            migrationBuilder.DropIndex(
                name: "IX_ExtrusionRun_ProductionOperationId_IsDelete_StatusId",
                table: "ExtrusionRun");

            migrationBuilder.DropIndex(
                name: "IX_DieTrial_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "DieTrial");

            migrationBuilder.DropIndex(
                name: "IX_DiePreparation_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "DiePreparation");

            migrationBuilder.DropIndex(
                name: "IX_DieBluePrints_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "DieBluePrints");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLogItem_CuttingLogId_IsDelete",
                table: "CuttingLogItem");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLogItem_ProductionBatchId_IsDelete",
                table: "CuttingLogItem");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLog_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "CuttingLog");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLog_OperatorUserId_IsDelete_IsActive",
                table: "CuttingLog");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLog_ProductionOperationId_IsDelete",
                table: "CuttingLog");

            migrationBuilder.DropIndex(
                name: "IX_CoolingLog_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "CoolingLog");

            migrationBuilder.DropIndex(
                name: "IX_CoolingLog_ExtrusionRunId_IsDelete",
                table: "CoolingLog");

            migrationBuilder.DropIndex(
                name: "IX_CoolingLog_OperatorUserId_IsDelete_IsActive",
                table: "CoolingLog");

            migrationBuilder.DropIndex(
                name: "IX_CoolingLog_ProductionOperationId_IsDelete",
                table: "CoolingLog");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingChargeItem_BilletHeatingChargeId_IsDelete",
                table: "BilletHeatingChargeItem");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingChargeItem_MaterialIssueItemId_IsDelete",
                table: "BilletHeatingChargeItem");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingCharge_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "BilletHeatingCharge");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingCharge_OperatorUserId_IsDelete_IsActive",
                table: "BilletHeatingCharge");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingCharge_ProductionOperationId_IsDelete",
                table: "BilletHeatingCharge");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingCharge_ProductionOrderId_IsDelete_StatusId",
                table: "BilletHeatingCharge");

            migrationBuilder.DropColumn(
                name: "ClaimedAtUtc",
                table: "StretchingLog");

            migrationBuilder.DropColumn(
                name: "ClaimedByUserId",
                table: "StretchingLog");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "StretchingLog");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "ProductionOperation");

            migrationBuilder.DropColumn(
                name: "AllocatedQuantity",
                table: "JobCardWorker");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "JobCard");

            migrationBuilder.DropColumn(
                name: "ClaimedAtUtc",
                table: "ExtrusionRun");

            migrationBuilder.DropColumn(
                name: "ClaimedByUserId",
                table: "ExtrusionRun");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "ExtrusionRun");

            migrationBuilder.DropColumn(
                name: "ClaimedAtUtc",
                table: "CuttingLog");

            migrationBuilder.DropColumn(
                name: "ClaimedByUserId",
                table: "CuttingLog");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "CuttingLog");

            migrationBuilder.DropColumn(
                name: "ClaimedAtUtc",
                table: "CoolingLog");

            migrationBuilder.DropColumn(
                name: "ClaimedByUserId",
                table: "CoolingLog");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "CoolingLog");

            migrationBuilder.DropColumn(
                name: "ClaimedAtUtc",
                table: "BilletHeatingCharge");

            migrationBuilder.DropColumn(
                name: "ClaimedByUserId",
                table: "BilletHeatingCharge");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "BilletHeatingCharge");

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_CompanyId",
                table: "StretchingLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_ExtrusionRunId",
                table: "StretchingLog",
                column: "ExtrusionRunId");

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_OperatorUserId",
                table: "StretchingLog",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_ProductionOperationId",
                table: "StretchingLog",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_CompanyId",
                table: "ProductionRejection",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_ProductionBatchId",
                table: "ProductionRejection",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_ProductionOperationId",
                table: "ProductionRejection",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_CompanyId",
                table: "ProductionOutput",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_ProductionBatchId",
                table: "ProductionOutput",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_ProductionOperationId",
                table: "ProductionOutput",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperationOperator_ProductionOperationId",
                table: "ProductionOperationOperator",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_CompanyId",
                table: "ProductionOperation",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_ProductionOrderItemId",
                table: "ProductionOperation",
                column: "ProductionOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_StatusId",
                table: "ProductionOperation",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatch_ProductionOrderItemId",
                table: "ProductionBatch",
                column: "ProductionOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCardWorker_ProductionOperationId",
                table: "JobCardWorker",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCardOperation_ProductionOperationId",
                table: "JobCardOperation",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCard_ProductionOrderId",
                table: "JobCard",
                column: "ProductionOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRunItem_BilletHeatingChargeItemId",
                table: "ExtrusionRunItem",
                column: "BilletHeatingChargeItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_OperatorUserId",
                table: "ExtrusionRun",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_ProductionOperationId",
                table: "ExtrusionRun",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLogItem_CuttingLogId",
                table: "CuttingLogItem",
                column: "CuttingLogId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLogItem_ProductionBatchId",
                table: "CuttingLogItem",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_CompanyId",
                table: "CuttingLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_OperatorUserId",
                table: "CuttingLog",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_ProductionOperationId",
                table: "CuttingLog",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_CompanyId",
                table: "CoolingLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_ExtrusionRunId",
                table: "CoolingLog",
                column: "ExtrusionRunId");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_OperatorUserId",
                table: "CoolingLog",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_ProductionOperationId",
                table: "CoolingLog",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingChargeItem_MaterialIssueItemId",
                table: "BilletHeatingChargeItem",
                column: "MaterialIssueItemId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_OperatorUserId",
                table: "BilletHeatingCharge",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_ProductionOperationId",
                table: "BilletHeatingCharge",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_ProductionOrderId",
                table: "BilletHeatingCharge",
                column: "ProductionOrderId");
        }
    }
}
