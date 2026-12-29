using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddModule05InventoryAndProductionOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DrawingImage",
                table: "ProfileMaster",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProductionOrder",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionOrderNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SalesOrderId = table.Column<int>(type: "int", nullable: true),
                    OrderType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PlannedStartDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PlannedFinishDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ReleasedByUserId = table.Column<int>(type: "int", nullable: true),
                    ReleasedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionOrder_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrder_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrder_ReleasedByUser",
                        column: x => x.ReleasedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrder_SalesOrder",
                        column: x => x.SalesOrderId,
                        principalTable: "SalesOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrder_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Supplier",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    SupplierCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContactPerson = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GstNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PanNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PaymentTerms = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Supplier_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialRequest",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    RequestNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductionOrderId = table.Column<int>(type: "int", nullable: true),
                    RequestedByUserId = table.Column<int>(type: "int", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialRequest", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialRequest_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequest_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequest_ProductionOrder",
                        column: x => x.ProductionOrderId,
                        principalTable: "ProductionOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequest_RequestedByUser",
                        column: x => x.RequestedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequest_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionOrderItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductionOrderId = table.Column<int>(type: "int", nullable: false),
                    LineNo = table.Column<int>(type: "int", nullable: false),
                    SalesOrderItemId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    ProfileId = table.Column<int>(type: "int", nullable: true),
                    AlloyId = table.Column<int>(type: "int", nullable: true),
                    TemperId = table.Column<int>(type: "int", nullable: true),
                    RequiredLengthMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    PlannedQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DrawingRevision = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ProfileRevisionNo = table.Column<int>(type: "int", nullable: true),
                    BOMId = table.Column<int>(type: "int", nullable: true),
                    ProcessRouteId = table.Column<int>(type: "int", nullable: false),
                    TechnicalFeasibilityReviewId = table.Column<int>(type: "int", nullable: true),
                    DieId = table.Column<int>(type: "int", nullable: true),
                    FinishMasterId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionOrderItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_Alloy",
                        column: x => x.AlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_BOM",
                        column: x => x.BOMId,
                        principalTable: "BillOfMaterial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_DieMaster",
                        column: x => x.DieId,
                        principalTable: "DieMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_FinishMaster",
                        column: x => x.FinishMasterId,
                        principalTable: "FinishMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_ItemMaster",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_ProcessRoute",
                        column: x => x.ProcessRouteId,
                        principalTable: "ProcessRouteMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_ProductionOrder",
                        column: x => x.ProductionOrderId,
                        principalTable: "ProductionOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_ProfileMaster",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_SalesOrderItem",
                        column: x => x.SalesOrderItemId,
                        principalTable: "SalesOrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_TechnicalReview",
                        column: x => x.TechnicalFeasibilityReviewId,
                        principalTable: "TechnicalFeasibilityReview",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_Temper",
                        column: x => x.TemperId,
                        principalTable: "Temper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOrderItem_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceipt",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    GoodsReceiptNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    ReceiptDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PackingSlipNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VehicleNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ReceivedByUserId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceipt", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsReceipt_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceipt_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceipt_ReceivedByUser",
                        column: x => x.ReceivedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceipt_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceipt_Supplier",
                        column: x => x.SupplierId,
                        principalTable: "Supplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialIssue",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    IssueNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MaterialRequestId = table.Column<int>(type: "int", nullable: true),
                    ProductionOrderId = table.Column<int>(type: "int", nullable: true),
                    IssuedByUserId = table.Column<int>(type: "int", nullable: false),
                    IssueDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialIssue", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialIssue_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssue_IssuedByUser",
                        column: x => x.IssuedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssue_MaterialRequest",
                        column: x => x.MaterialRequestId,
                        principalTable: "MaterialRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssue_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssue_ProductionOrder",
                        column: x => x.ProductionOrderId,
                        principalTable: "ProductionOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssue_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialRequestItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaterialRequestId = table.Column<int>(type: "int", nullable: false),
                    LineNo = table.Column<int>(type: "int", nullable: false),
                    ProductionOrderItemId = table.Column<int>(type: "int", nullable: true),
                    BillOfMaterialItemId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    AlloyId = table.Column<int>(type: "int", nullable: true),
                    RequestedQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    RequestedWeight = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    RequiredByProcessId = table.Column<int>(type: "int", nullable: true),
                    RequiredByDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Priority = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialRequestItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialRequestItem_Alloy",
                        column: x => x.AlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequestItem_BOMItem",
                        column: x => x.BillOfMaterialItemId,
                        principalTable: "BillOfMaterialItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequestItem_ItemMaster",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequestItem_MaterialRequest",
                        column: x => x.MaterialRequestId,
                        principalTable: "MaterialRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequestItem_ProcessMaster",
                        column: x => x.RequiredByProcessId,
                        principalTable: "ProcessMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequestItem_ProductionOrderItem",
                        column: x => x.ProductionOrderItemId,
                        principalTable: "ProductionOrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialRequestItem_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceiptItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GoodsReceiptId = table.Column<int>(type: "int", nullable: false),
                    LineNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    AlloyId = table.Column<int>(type: "int", nullable: true),
                    ReceivedQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    ReceivedWeightKg = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    HeatNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DiameterMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    LengthMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    WarehouseId = table.Column<int>(type: "int", nullable: true),
                    WarehouseLocationId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceiptItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptItem_Alloy",
                        column: x => x.AlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptItem_GoodsReceipt",
                        column: x => x.GoodsReceiptId,
                        principalTable: "GoodsReceipt",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptItem_ItemMaster",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptItem_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptItem_Warehouse",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceiptItem_WarehouseLocation",
                        column: x => x.WarehouseLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RawMaterialLot",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    LotNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GoodsReceiptItemId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    AlloyId = table.Column<int>(type: "int", nullable: false),
                    HeatNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: true),
                    DiameterMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    CutLengthMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    ReceivedPieces = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    CurrentPieces = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    ReceivedWeightKg = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    CurrentWeightKg = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawMaterialLot", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RawMaterialLot_Alloy",
                        column: x => x.AlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawMaterialLot_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawMaterialLot_GoodsReceiptItem",
                        column: x => x.GoodsReceiptItemId,
                        principalTable: "GoodsReceiptItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawMaterialLot_ItemMaster",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawMaterialLot_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawMaterialLot_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RawMaterialLot_Supplier",
                        column: x => x.SupplierId,
                        principalTable: "Supplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialIssueItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaterialIssueId = table.Column<int>(type: "int", nullable: false),
                    LineNo = table.Column<int>(type: "int", nullable: false),
                    MaterialRequestItemId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    RawMaterialLotId = table.Column<int>(type: "int", nullable: true),
                    WarehouseId = table.Column<int>(type: "int", nullable: false),
                    WarehouseLocationId = table.Column<int>(type: "int", nullable: true),
                    IssuedQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    IssuedWeightKg = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialIssueItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialIssueItem_ItemMaster",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssueItem_MaterialIssue",
                        column: x => x.MaterialIssueId,
                        principalTable: "MaterialIssue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssueItem_MaterialRequestItem",
                        column: x => x.MaterialRequestItemId,
                        principalTable: "MaterialRequestItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssueItem_RawMaterialLot",
                        column: x => x.RawMaterialLotId,
                        principalTable: "RawMaterialLot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssueItem_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssueItem_Warehouse",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialIssueItem_WarehouseLocation",
                        column: x => x.WarehouseLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialReservation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    MaterialRequestItemId = table.Column<int>(type: "int", nullable: false),
                    RawMaterialLotId = table.Column<int>(type: "int", nullable: true),
                    WarehouseId = table.Column<int>(type: "int", nullable: false),
                    ReservedQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    ReservedWeightKg = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialReservation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialReservation_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialReservation_MaterialRequestItem",
                        column: x => x.MaterialRequestItemId,
                        principalTable: "MaterialRequestItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialReservation_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialReservation_RawMaterialLot",
                        column: x => x.RawMaterialLotId,
                        principalTable: "RawMaterialLot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialReservation_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialReservation_Warehouse",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StockBalance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    WarehouseId = table.Column<int>(type: "int", nullable: false),
                    WarehouseLocationId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    RawMaterialLotId = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    WeightKg = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    ReservedQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false, defaultValue: 0m),
                    ReservedWeightKg = table.Column<decimal>(type: "decimal(18,6)", nullable: true, defaultValue: 0m),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    LastMovementDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockBalance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockBalance_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockBalance_ItemMaster",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockBalance_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockBalance_RawMaterialLot",
                        column: x => x.RawMaterialLotId,
                        principalTable: "RawMaterialLot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockBalance_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockBalance_Warehouse",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockBalance_WarehouseLocation",
                        column: x => x.WarehouseLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipt_PlantId",
                table: "GoodsReceipt",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipt_ReceivedByUserId",
                table: "GoodsReceipt",
                column: "ReceivedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipt_StatusId",
                table: "GoodsReceipt",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipt_SupplierId",
                table: "GoodsReceipt",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "UQ_GoodsReceipt_Company_Plant_ReceiptNo",
                table: "GoodsReceipt",
                columns: new[] { "CompanyId", "PlantId", "GoodsReceiptNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptItem_AlloyId",
                table: "GoodsReceiptItem",
                column: "AlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptItem_ItemId",
                table: "GoodsReceiptItem",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptItem_UomId",
                table: "GoodsReceiptItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptItem_WarehouseId",
                table: "GoodsReceiptItem",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptItem_WarehouseLocationId",
                table: "GoodsReceiptItem",
                column: "WarehouseLocationId");

            migrationBuilder.CreateIndex(
                name: "UQ_GoodsReceiptItem_ReceiptId_LineNo",
                table: "GoodsReceiptItem",
                columns: new[] { "GoodsReceiptId", "LineNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssue_IssuedByUserId",
                table: "MaterialIssue",
                column: "IssuedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssue_MaterialRequestId",
                table: "MaterialIssue",
                column: "MaterialRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssue_PlantId",
                table: "MaterialIssue",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssue_ProductionOrderId",
                table: "MaterialIssue",
                column: "ProductionOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssue_StatusId",
                table: "MaterialIssue",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "UQ_MaterialIssue_Company_Plant_IssueNo",
                table: "MaterialIssue",
                columns: new[] { "CompanyId", "PlantId", "IssueNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueItem_ItemId",
                table: "MaterialIssueItem",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueItem_MaterialRequestItemId",
                table: "MaterialIssueItem",
                column: "MaterialRequestItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueItem_RawMaterialLotId",
                table: "MaterialIssueItem",
                column: "RawMaterialLotId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueItem_UomId",
                table: "MaterialIssueItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueItem_WarehouseId",
                table: "MaterialIssueItem",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssueItem_WarehouseLocationId",
                table: "MaterialIssueItem",
                column: "WarehouseLocationId");

            migrationBuilder.CreateIndex(
                name: "UQ_MaterialIssueItem_IssueId_LineNo",
                table: "MaterialIssueItem",
                columns: new[] { "MaterialIssueId", "LineNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequest_PlantId",
                table: "MaterialRequest",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequest_ProductionOrderId",
                table: "MaterialRequest",
                column: "ProductionOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequest_RequestedByUserId",
                table: "MaterialRequest",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequest_StatusId",
                table: "MaterialRequest",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "UQ_MaterialRequest_Company_Plant_RequestNo",
                table: "MaterialRequest",
                columns: new[] { "CompanyId", "PlantId", "RequestNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequestItem_AlloyId",
                table: "MaterialRequestItem",
                column: "AlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequestItem_BillOfMaterialItemId",
                table: "MaterialRequestItem",
                column: "BillOfMaterialItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequestItem_ItemId",
                table: "MaterialRequestItem",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequestItem_ProductionOrderItemId",
                table: "MaterialRequestItem",
                column: "ProductionOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequestItem_RequiredByProcessId",
                table: "MaterialRequestItem",
                column: "RequiredByProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequestItem_UomId",
                table: "MaterialRequestItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "UQ_MaterialRequestItem_RequestId_LineNo",
                table: "MaterialRequestItem",
                columns: new[] { "MaterialRequestId", "LineNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReservation_CompanyId",
                table: "MaterialReservation",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReservation_MaterialRequestItemId",
                table: "MaterialReservation",
                column: "MaterialRequestItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReservation_PlantId",
                table: "MaterialReservation",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReservation_RawMaterialLotId",
                table: "MaterialReservation",
                column: "RawMaterialLotId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReservation_StatusId",
                table: "MaterialReservation",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReservation_WarehouseId",
                table: "MaterialReservation",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrder_PlantId",
                table: "ProductionOrder",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrder_ReleasedByUserId",
                table: "ProductionOrder",
                column: "ReleasedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrder_SalesOrderId",
                table: "ProductionOrder",
                column: "SalesOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrder_StatusId",
                table: "ProductionOrder",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "UQ_ProductionOrder_CompanyId_OrderNo",
                table: "ProductionOrder",
                columns: new[] { "CompanyId", "ProductionOrderNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_AlloyId",
                table: "ProductionOrderItem",
                column: "AlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_BOMId",
                table: "ProductionOrderItem",
                column: "BOMId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_DieId",
                table: "ProductionOrderItem",
                column: "DieId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_FinishMasterId",
                table: "ProductionOrderItem",
                column: "FinishMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_ItemId",
                table: "ProductionOrderItem",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_ProcessRouteId",
                table: "ProductionOrderItem",
                column: "ProcessRouteId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_ProfileId",
                table: "ProductionOrderItem",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_SalesOrderItemId",
                table: "ProductionOrderItem",
                column: "SalesOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_TechnicalFeasibilityReviewId",
                table: "ProductionOrderItem",
                column: "TechnicalFeasibilityReviewId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_TemperId",
                table: "ProductionOrderItem",
                column: "TemperId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrderItem_UomId",
                table: "ProductionOrderItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "UQ_ProductionOrderItem_OrderId_LineNo",
                table: "ProductionOrderItem",
                columns: new[] { "ProductionOrderId", "LineNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialLot_AlloyId",
                table: "RawMaterialLot",
                column: "AlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialLot_GoodsReceiptItemId",
                table: "RawMaterialLot",
                column: "GoodsReceiptItemId");

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialLot_ItemId",
                table: "RawMaterialLot",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialLot_PlantId",
                table: "RawMaterialLot",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialLot_StatusId",
                table: "RawMaterialLot",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialLot_SupplierId",
                table: "RawMaterialLot",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "UQ_RawMaterialLot_Company_Plant_LotNumber",
                table: "RawMaterialLot",
                columns: new[] { "CompanyId", "PlantId", "LotNumber" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_StockBalance_ItemId",
                table: "StockBalance",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_StockBalance_Location_Item_Lot",
                table: "StockBalance",
                columns: new[] { "CompanyId", "PlantId", "WarehouseId", "WarehouseLocationId", "ItemId", "RawMaterialLotId" },
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_StockBalance_PlantId",
                table: "StockBalance",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_StockBalance_RawMaterialLotId",
                table: "StockBalance",
                column: "RawMaterialLotId");

            migrationBuilder.CreateIndex(
                name: "IX_StockBalance_UomId",
                table: "StockBalance",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_StockBalance_WarehouseId",
                table: "StockBalance",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_StockBalance_WarehouseLocationId",
                table: "StockBalance",
                column: "WarehouseLocationId");

            migrationBuilder.CreateIndex(
                name: "UQ_Supplier_CompanyId_SupplierCode",
                table: "Supplier",
                columns: new[] { "CompanyId", "SupplierCode" },
                unique: true,
                filter: "[IsDelete] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaterialIssueItem");

            migrationBuilder.DropTable(
                name: "MaterialReservation");

            migrationBuilder.DropTable(
                name: "StockBalance");

            migrationBuilder.DropTable(
                name: "MaterialIssue");

            migrationBuilder.DropTable(
                name: "MaterialRequestItem");

            migrationBuilder.DropTable(
                name: "RawMaterialLot");

            migrationBuilder.DropTable(
                name: "MaterialRequest");

            migrationBuilder.DropTable(
                name: "ProductionOrderItem");

            migrationBuilder.DropTable(
                name: "GoodsReceiptItem");

            migrationBuilder.DropTable(
                name: "ProductionOrder");

            migrationBuilder.DropTable(
                name: "GoodsReceipt");

            migrationBuilder.DropTable(
                name: "Supplier");

            migrationBuilder.DropColumn(
                name: "DrawingImage",
                table: "ProfileMaster");
        }
    }
}
