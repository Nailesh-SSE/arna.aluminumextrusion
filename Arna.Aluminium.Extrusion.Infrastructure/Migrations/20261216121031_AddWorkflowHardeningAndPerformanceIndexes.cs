using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkflowHardeningAndPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MaterialReservation_CompanyId",
                table: "MaterialReservation");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "StockBalance",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "RawMaterialLot",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_CompanyId_PlantId_IsDelete",
                table: "TechnicalFeasibilityReview",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_IsDelete_IsActive",
                table: "TechnicalFeasibilityReview",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_StockBalance_CompanyId_PlantId_IsDelete",
                table: "StockBalance",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_StockBalance_IsDelete_IsActive",
                table: "StockBalance",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_StatusMaster_StatusGroup_StatusCode_CompanyId",
                table: "StatusMaster",
                columns: new[] { "StatusGroup", "StatusCode", "CompanyId" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderItem_IsDelete_IsActive",
                table: "SalesOrderItem",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderItem_SalesOrderId",
                table: "SalesOrderItem",
                column: "SalesOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrder_CompanyId_PlantId_IsDelete",
                table: "SalesOrder",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrder_IsDelete_IsActive",
                table: "SalesOrder",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialLot_CompanyId_PlantId_IsDelete",
                table: "RawMaterialLot",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialLot_IsDelete_IsActive",
                table: "RawMaterialLot",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_IsDelete_IsActive",
                table: "ProductionOrderItem",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_ProductionOrderId",
                table: "ProductionOrderItem",
                column: "ProductionOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrder_CompanyId_PlantId_IsDelete",
                table: "ProductionOrder",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrder_IsDelete_IsActive",
                table: "ProductionOrder",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReservation_CompanyId_PlantId_IsDelete",
                table: "MaterialReservation",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReservation_IsDelete_IsActive",
                table: "MaterialReservation",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequestItem_IsDelete_IsActive",
                table: "MaterialRequestItem",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequestItem_MaterialRequestId",
                table: "MaterialRequestItem",
                column: "MaterialRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequest_CompanyId_PlantId_IsDelete",
                table: "MaterialRequest",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequest_IsDelete_IsActive",
                table: "MaterialRequest",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueItem_IsDelete_IsActive",
                table: "MaterialIssueItem",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssue_CompanyId_PlantId_IsDelete",
                table: "MaterialIssue",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssue_IsDelete_IsActive",
                table: "MaterialIssue",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_CompanyId_PlantId_IsDelete",
                table: "DieTrial",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_IsDelete_IsActive",
                table: "DieTrial",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_DiePreparation_CompanyId_PlantId_IsDelete",
                table: "DiePreparation",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_DiePreparation_IsDelete_IsActive",
                table: "DiePreparation",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_DieMaster_CompanyId_PlantId_IsDelete",
                table: "DieMaster",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_DieMaster_IsDelete_IsActive",
                table: "DieMaster",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_DieBluePrints_CompanyId_PlantId_IsDelete",
                table: "DieBluePrints",
                columns: new[] { "CompanyId", "PlantId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_DieBluePrints_IsDelete_IsActive",
                table: "DieBluePrints",
                columns: new[] { "IsDelete", "IsActive" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TechnicalFeasibilityReview_CompanyId_PlantId_IsDelete",
                table: "TechnicalFeasibilityReview");

            migrationBuilder.DropIndex(
                name: "IX_TechnicalFeasibilityReview_IsDelete_IsActive",
                table: "TechnicalFeasibilityReview");

            migrationBuilder.DropIndex(
                name: "IX_StockBalance_CompanyId_PlantId_IsDelete",
                table: "StockBalance");

            migrationBuilder.DropIndex(
                name: "IX_StockBalance_IsDelete_IsActive",
                table: "StockBalance");

            migrationBuilder.DropIndex(
                name: "IX_StatusMaster_StatusGroup_StatusCode_CompanyId",
                table: "StatusMaster");

            migrationBuilder.DropIndex(
                name: "IX_SalesOrderItem_IsDelete_IsActive",
                table: "SalesOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_SalesOrderItem_SalesOrderId",
                table: "SalesOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_SalesOrder_CompanyId_PlantId_IsDelete",
                table: "SalesOrder");

            migrationBuilder.DropIndex(
                name: "IX_SalesOrder_IsDelete_IsActive",
                table: "SalesOrder");

            migrationBuilder.DropIndex(
                name: "IX_RawMaterialLot_CompanyId_PlantId_IsDelete",
                table: "RawMaterialLot");

            migrationBuilder.DropIndex(
                name: "IX_RawMaterialLot_IsDelete_IsActive",
                table: "RawMaterialLot");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOrderItem_IsDelete_IsActive",
                table: "ProductionOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOrderItem_ProductionOrderId",
                table: "ProductionOrderItem");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOrder_CompanyId_PlantId_IsDelete",
                table: "ProductionOrder");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOrder_IsDelete_IsActive",
                table: "ProductionOrder");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReservation_CompanyId_PlantId_IsDelete",
                table: "MaterialReservation");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReservation_IsDelete_IsActive",
                table: "MaterialReservation");

            migrationBuilder.DropIndex(
                name: "IX_MaterialRequestItem_IsDelete_IsActive",
                table: "MaterialRequestItem");

            migrationBuilder.DropIndex(
                name: "IX_MaterialRequestItem_MaterialRequestId",
                table: "MaterialRequestItem");

            migrationBuilder.DropIndex(
                name: "IX_MaterialRequest_CompanyId_PlantId_IsDelete",
                table: "MaterialRequest");

            migrationBuilder.DropIndex(
                name: "IX_MaterialRequest_IsDelete_IsActive",
                table: "MaterialRequest");

            migrationBuilder.DropIndex(
                name: "IX_MaterialIssueItem_IsDelete_IsActive",
                table: "MaterialIssueItem");

            migrationBuilder.DropIndex(
                name: "IX_MaterialIssue_CompanyId_PlantId_IsDelete",
                table: "MaterialIssue");

            migrationBuilder.DropIndex(
                name: "IX_MaterialIssue_IsDelete_IsActive",
                table: "MaterialIssue");

            migrationBuilder.DropIndex(
                name: "IX_DieTrial_CompanyId_PlantId_IsDelete",
                table: "DieTrial");

            migrationBuilder.DropIndex(
                name: "IX_DieTrial_IsDelete_IsActive",
                table: "DieTrial");

            migrationBuilder.DropIndex(
                name: "IX_DiePreparation_CompanyId_PlantId_IsDelete",
                table: "DiePreparation");

            migrationBuilder.DropIndex(
                name: "IX_DiePreparation_IsDelete_IsActive",
                table: "DiePreparation");

            migrationBuilder.DropIndex(
                name: "IX_DieMaster_CompanyId_PlantId_IsDelete",
                table: "DieMaster");

            migrationBuilder.DropIndex(
                name: "IX_DieMaster_IsDelete_IsActive",
                table: "DieMaster");

            migrationBuilder.DropIndex(
                name: "IX_DieBluePrints_CompanyId_PlantId_IsDelete",
                table: "DieBluePrints");

            migrationBuilder.DropIndex(
                name: "IX_DieBluePrints_IsDelete_IsActive",
                table: "DieBluePrints");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "StockBalance");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "RawMaterialLot");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReservation_CompanyId",
                table: "MaterialReservation",
                column: "CompanyId");
        }
    }
}
