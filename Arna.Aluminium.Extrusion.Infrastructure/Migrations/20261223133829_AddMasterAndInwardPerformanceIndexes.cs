using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterAndInwardPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Warehouse_CompanyId",
                table: "Warehouse");

            migrationBuilder.DropIndex(
                name: "IX_SalesOrder_CustomerId",
                table: "SalesOrder");

            migrationBuilder.DropIndex(
                name: "IX_ProcessRouteMaster_CompanyId",
                table: "ProcessRouteMaster");

            migrationBuilder.DropIndex(
                name: "IX_Machine_CompanyId",
                table: "Machine");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseLocation_WarehouseId_IsDelete_IsActive",
                table: "WarehouseLocation",
                columns: new[] { "WarehouseId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_CompanyId_PlantId_IsDelete_IsActive",
                table: "Warehouse",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Uom_CompanyId_IsDelete_IsActive",
                table: "Uom",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentMaster_CompanyId_IsDelete_IsActive",
                table: "TreatmentMaster",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Temper_CompanyId_IsDelete_IsActive",
                table: "Temper",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_CompanyId_IsDelete_IsActive",
                table: "Supplier",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrder_CustomerId_IsDelete",
                table: "SalesOrder",
                columns: new[] { "CustomerId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_ReasonCode_CompanyId_IsDelete_IsActive",
                table: "ReasonCode",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheck_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "QualityCheck",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheck_IsDelete_IsActive",
                table: "QualityCheck",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ProfileMaster_CompanyId_IsDelete_IsActive",
                table: "ProfileMaster",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrder_CompanyId_PlantId_IsDelete_StatusId",
                table: "ProductionOrder",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "StatusId" });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessRouteMaster_CompanyId_IsDelete_IsActive",
                table: "ProcessRouteMaster",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ProcessMaster_CompanyId_IsDelete_IsActive",
                table: "ProcessMaster",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_PackingType_CompanyId_IsDelete_IsActive",
                table: "PackingType",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Machine_CompanyId_PlantId_IsDelete_IsActive",
                table: "Machine",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ItemMaster_CompanyId_IsDelete_IsActive",
                table: "ItemMaster",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_InwardReturn_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "InwardReturn",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_InwardReturn_IsDelete_IsActive",
                table: "InwardReturn",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptItem_GoodsReceiptId_IsDelete",
                table: "GoodsReceiptItem",
                columns: new[] { "GoodsReceiptId", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipt_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "GoodsReceipt",
                columns: new[] { "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipt_IsDelete_IsActive",
                table: "GoodsReceipt",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_FinishMaster_CompanyId_IsDelete_IsActive",
                table: "FinishMaster",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Customer_CompanyId_IsDelete_IsActive",
                table: "Customer",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Category_CompanyId_IsDelete_IsActive",
                table: "Category",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterial_CompanyId_IsDelete_IsActive",
                table: "BillOfMaterial",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Alloy_CompanyId_IsDelete_IsActive",
                table: "Alloy",
                columns: new[] { "CompanyId", "IsDelete", "IsActive" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WarehouseLocation_WarehouseId_IsDelete_IsActive",
                table: "WarehouseLocation");

            migrationBuilder.DropIndex(
                name: "IX_Warehouse_CompanyId_PlantId_IsDelete_IsActive",
                table: "Warehouse");

            migrationBuilder.DropIndex(
                name: "IX_Uom_CompanyId_IsDelete_IsActive",
                table: "Uom");

            migrationBuilder.DropIndex(
                name: "IX_TreatmentMaster_CompanyId_IsDelete_IsActive",
                table: "TreatmentMaster");

            migrationBuilder.DropIndex(
                name: "IX_Temper_CompanyId_IsDelete_IsActive",
                table: "Temper");

            migrationBuilder.DropIndex(
                name: "IX_Supplier_CompanyId_IsDelete_IsActive",
                table: "Supplier");

            migrationBuilder.DropIndex(
                name: "IX_SalesOrder_CustomerId_IsDelete",
                table: "SalesOrder");

            migrationBuilder.DropIndex(
                name: "IX_ReasonCode_CompanyId_IsDelete_IsActive",
                table: "ReasonCode");

            migrationBuilder.DropIndex(
                name: "IX_QualityCheck_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "QualityCheck");

            migrationBuilder.DropIndex(
                name: "IX_QualityCheck_IsDelete_IsActive",
                table: "QualityCheck");

            migrationBuilder.DropIndex(
                name: "IX_ProfileMaster_CompanyId_IsDelete_IsActive",
                table: "ProfileMaster");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOrder_CompanyId_PlantId_IsDelete_StatusId",
                table: "ProductionOrder");

            migrationBuilder.DropIndex(
                name: "IX_ProcessRouteMaster_CompanyId_IsDelete_IsActive",
                table: "ProcessRouteMaster");

            migrationBuilder.DropIndex(
                name: "IX_ProcessMaster_CompanyId_IsDelete_IsActive",
                table: "ProcessMaster");

            migrationBuilder.DropIndex(
                name: "IX_PackingType_CompanyId_IsDelete_IsActive",
                table: "PackingType");

            migrationBuilder.DropIndex(
                name: "IX_Machine_CompanyId_PlantId_IsDelete_IsActive",
                table: "Machine");

            migrationBuilder.DropIndex(
                name: "IX_ItemMaster_CompanyId_IsDelete_IsActive",
                table: "ItemMaster");

            migrationBuilder.DropIndex(
                name: "IX_InwardReturn_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "InwardReturn");

            migrationBuilder.DropIndex(
                name: "IX_InwardReturn_IsDelete_IsActive",
                table: "InwardReturn");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceiptItem_GoodsReceiptId_IsDelete",
                table: "GoodsReceiptItem");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceipt_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "GoodsReceipt");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceipt_IsDelete_IsActive",
                table: "GoodsReceipt");

            migrationBuilder.DropIndex(
                name: "IX_FinishMaster_CompanyId_IsDelete_IsActive",
                table: "FinishMaster");

            migrationBuilder.DropIndex(
                name: "IX_Customer_CompanyId_IsDelete_IsActive",
                table: "Customer");

            migrationBuilder.DropIndex(
                name: "IX_Category_CompanyId_IsDelete_IsActive",
                table: "Category");

            migrationBuilder.DropIndex(
                name: "IX_BillOfMaterial_CompanyId_IsDelete_IsActive",
                table: "BillOfMaterial");

            migrationBuilder.DropIndex(
                name: "IX_Alloy_CompanyId_IsDelete_IsActive",
                table: "Alloy");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_CompanyId",
                table: "Warehouse",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrder_CustomerId",
                table: "SalesOrder",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessRouteMaster_CompanyId",
                table: "ProcessRouteMaster",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Machine_CompanyId",
                table: "Machine",
                column: "CompanyId");
        }
    }
}
