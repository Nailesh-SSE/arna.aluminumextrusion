using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDownstreamProductionModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AgeingPlan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    PlanNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProfileId = table.Column<int>(type: "int", nullable: true),
                    TemperId = table.Column<int>(type: "int", nullable: true),
                    MachineProcessMappingId = table.Column<int>(type: "int", nullable: true),
                    TargetTemperature = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    SoakTimeMinutes = table.Column<int>(type: "int", nullable: true),
                    PlanDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    AgeingType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RampRate = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    CoolingMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_AgeingPlan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgeingPlan_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlan_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlan_MachineProcessMapping_MachineProcessMappingId",
                        column: x => x.MachineProcessMappingId,
                        principalTable: "MachineProcessMapping",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlan_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlan_ProfileMaster_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlan_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlan_Temper_TemperId",
                        column: x => x.TemperId,
                        principalTable: "Temper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BarcodeLabel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    BarcodeType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BarcodeValue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    LabelType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PrintedOn = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    PrintStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    EntityReferenceNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_BarcodeLabel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BarcodeLabel_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BarcodeLabel_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BarcodeLabel_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BatchGenealogy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ParentBatchId = table.Column<int>(type: "int", nullable: false),
                    ChildBatchId = table.Column<int>(type: "int", nullable: false),
                    GenealogyType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    TransactionDateTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    PerformedByUserId = table.Column<int>(type: "int", nullable: false),
                    EventKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BatchGenealogy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BatchGenealogy_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchGenealogy_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchGenealogy_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchGenealogy_ProductionBatch_ChildBatchId",
                        column: x => x.ChildBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchGenealogy_ProductionBatch_ParentBatchId",
                        column: x => x.ParentBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchGenealogy_ProductionOperation_ProductionOperationId",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchGenealogy_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BatchGenealogy_Users_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BilletCastMaster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    BilletCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AlloyId = table.Column<int>(type: "int", nullable: false),
                    DiameterMm = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    StandardLengthMm = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_BilletCastMaster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BilletCastMaster_Alloy_AlloyId",
                        column: x => x.AlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletCastMaster_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletCastMaster_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletCastMaster_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FinishedGoodsReceipt",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ReceiptNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductionOrderId = table.Column<int>(type: "int", nullable: false),
                    WarehouseLocationId = table.Column<int>(type: "int", nullable: false),
                    ReceiptDateTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ReceiptByUserId = table.Column<int>(type: "int", nullable: true),
                    WarehouseId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_FinishedGoodsReceipt", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceipt_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceipt_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceipt_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceipt_ProductionOrder_ProductionOrderId",
                        column: x => x.ProductionOrderId,
                        principalTable: "ProductionOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceipt_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceipt_Users_ReceiptByUserId",
                        column: x => x.ReceiptByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceipt_WarehouseLocation_WarehouseLocationId",
                        column: x => x.WarehouseLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceipt_Warehouse_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HomogenizationBatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    BatchNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FurnaceMachineProcessId = table.Column<int>(type: "int", nullable: false),
                    TargetTemperature = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    TargetSoakTimeMinutes = table.Column<int>(type: "int", nullable: false),
                    ActualPeakTemperature = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    ActualSoakTimeMinutes = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    OperatorUserId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_HomogenizationBatch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatch_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatch_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatch_MachineProcessMapping_FurnaceMachineProcessId",
                        column: x => x.FurnaceMachineProcessId,
                        principalTable: "MachineProcessMapping",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatch_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatch_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatch_Users_OperatorUserId",
                        column: x => x.OperatorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MeltingBatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HeatNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TargetAlloyId = table.Column<int>(type: "int", nullable: false),
                    ActualAlloyId = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    OperatorUserId = table.Column<int>(type: "int", nullable: true),
                    SupervisorUserId = table.Column<int>(type: "int", nullable: true),
                    TotalInputWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    TotalOutputWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    RejectedWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_MeltingBatch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeltingBatch_Alloy_ActualAlloyId",
                        column: x => x.ActualAlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingBatch_Alloy_TargetAlloyId",
                        column: x => x.TargetAlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingBatch_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingBatch_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingBatch_Machine_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingBatch_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingBatch_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingBatch_Users_OperatorUserId",
                        column: x => x.OperatorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingBatch_Users_SupervisorUserId",
                        column: x => x.SupervisorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackingOrder",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    PackingOrderNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SalesOrderId = table.Column<int>(type: "int", nullable: true),
                    ProductionOrderId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    PlannedDate = table.Column<DateOnly>(type: "date", nullable: true),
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
                    table.PrimaryKey("PK_PackingOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackingOrder_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrder_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrder_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrder_ProductionOrder_ProductionOrderId",
                        column: x => x.ProductionOrderId,
                        principalTable: "ProductionOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrder_SalesOrder_SalesOrderId",
                        column: x => x.SalesOrderId,
                        principalTable: "SalesOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrder_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackingSpecification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    PackingSpecificationCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PackingSpecificationName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    ProfileId = table.Column<int>(type: "int", nullable: true),
                    PackingTypeId = table.Column<int>(type: "int", nullable: false),
                    PackingBasis = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BundleQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    BundleQuantityUomId = table.Column<int>(type: "int", nullable: false),
                    LabelRequired = table.Column<bool>(type: "bit", nullable: false),
                    LabelInstruction = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SpecialInstruction = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_PackingSpecification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackingSpecification_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecification_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecification_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecification_ItemMaster_ItemId",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecification_PackingType_PackingTypeId",
                        column: x => x.PackingTypeId,
                        principalTable: "PackingType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecification_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecification_ProfileMaster_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecification_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecification_Uom_BundleQuantityUomId",
                        column: x => x.BundleQuantityUomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackingTypeMaterial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    PackingTypeId = table.Column<int>(type: "int", nullable: false),
                    PackingMaterialId = table.Column<int>(type: "int", nullable: false),
                    SequenceNo = table.Column<int>(type: "int", nullable: false),
                    StandardQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_PackingTypeMaterial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackingTypeMaterial_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingTypeMaterial_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingTypeMaterial_PackingMaterial_PackingMaterialId",
                        column: x => x.PackingMaterialId,
                        principalTable: "PackingMaterial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingTypeMaterial_PackingType_PackingTypeId",
                        column: x => x.PackingTypeId,
                        principalTable: "PackingType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingTypeMaterial_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingTypeMaterial_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionBatchRawMaterial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: false),
                    RawMaterialLotId = table.Column<int>(type: "int", nullable: false),
                    BilletHeatingChargeItemId = table.Column<int>(type: "int", nullable: true),
                    MaterialIssueItemId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    ExtrusionRunItemId = table.Column<int>(type: "int", nullable: false),
                    ConsumptionDateTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionBatchRawMaterial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionBatchRawMaterial_BilletHeatingChargeItem_BilletHeatingChargeItemId",
                        column: x => x.BilletHeatingChargeItemId,
                        principalTable: "BilletHeatingChargeItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatchRawMaterial_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatchRawMaterial_ExtrusionRunItem_ExtrusionRunItemId",
                        column: x => x.ExtrusionRunItemId,
                        principalTable: "ExtrusionRunItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatchRawMaterial_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatchRawMaterial_MaterialIssueItem_MaterialIssueItemId",
                        column: x => x.MaterialIssueItemId,
                        principalTable: "MaterialIssueItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatchRawMaterial_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatchRawMaterial_ProductionBatch_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatchRawMaterial_RawMaterialLot_RawMaterialLotId",
                        column: x => x.RawMaterialLotId,
                        principalTable: "RawMaterialLot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatchRawMaterial_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityInspectionSample",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    QualityCheckId = table.Column<int>(type: "int", nullable: false),
                    SampleNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    SampleIdentifier = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    UomId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_QualityInspectionSample", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityInspectionSample_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityInspectionSample_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityInspectionSample_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityInspectionSample_QualityCheck_QualityCheckId",
                        column: x => x.QualityCheckId,
                        principalTable: "QualityCheck",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityInspectionSample_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityParameterMaster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ParameterCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ParameterName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ParameterType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DefaultUomId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_QualityParameterMaster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityParameterMaster_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityParameterMaster_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityParameterMaster_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityParameterMaster_Uom_DefaultUomId",
                        column: x => x.DefaultUomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityPlan",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    QualityPlanCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProfileId = table.Column<int>(type: "int", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    VersionNo = table.Column<int>(type: "int", nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_QualityPlan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityPlan_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlan_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlan_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlan_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlan_ProfileMaster_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlan_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SurfaceTreatmentOrder",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    OrderNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SalesOrderId = table.Column<int>(type: "int", nullable: true),
                    FinishMasterId = table.Column<int>(type: "int", nullable: false),
                    TreatmentMasterId = table.Column<int>(type: "int", nullable: false),
                    VendorSupplierId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    RequiredDate = table.Column<DateOnly>(type: "date", nullable: true),
                    OperatorUserId = table.Column<int>(type: "int", nullable: true),
                    IsOutsourced = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_SurfaceTreatmentOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentOrder_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentOrder_FinishMaster_FinishMasterId",
                        column: x => x.FinishMasterId,
                        principalTable: "FinishMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentOrder_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentOrder_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentOrder_ProductionOperation_ProductionOperationId",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentOrder_SalesOrder_SalesOrderId",
                        column: x => x.SalesOrderId,
                        principalTable: "SalesOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentOrder_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentOrder_Supplier_VendorSupplierId",
                        column: x => x.VendorSupplierId,
                        principalTable: "Supplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentOrder_TreatmentMaster_TreatmentMasterId",
                        column: x => x.TreatmentMasterId,
                        principalTable: "TreatmentMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentOrder_Users_OperatorUserId",
                        column: x => x.OperatorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AgeingBatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FurnaceId = table.Column<int>(type: "int", nullable: true),
                    ChargeDate = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    ChargeShiftId = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    AgeingPlanId = table.Column<int>(type: "int", nullable: false),
                    TargetTemperature = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    TargetSoakTimeMinutes = table.Column<int>(type: "int", nullable: true),
                    ActualPeakTemperature = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    ActualSoakTimeMinutes = table.Column<int>(type: "int", nullable: true),
                    OperatorUserId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_AgeingBatch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgeingBatch_AgeingPlan_AgeingPlanId",
                        column: x => x.AgeingPlanId,
                        principalTable: "AgeingPlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatch_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatch_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatch_Machine_FurnaceId",
                        column: x => x.FurnaceId,
                        principalTable: "Machine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatch_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatch_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatch_Users_OperatorUserId",
                        column: x => x.OperatorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WIPBatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    WarehouseLocationId = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    BarcodeId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    WIPBatchNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductionOutputId = table.Column<int>(type: "int", nullable: true),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    ReceivedDateTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    ClosedDateTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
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
                    table.PrimaryKey("PK_WIPBatch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WIPBatch_BarcodeLabel_BarcodeId",
                        column: x => x.BarcodeId,
                        principalTable: "BarcodeLabel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPBatch_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPBatch_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPBatch_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPBatch_ProcessMaster_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "ProcessMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPBatch_ProductionBatch_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPBatch_ProductionOperation_ProductionOperationId",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPBatch_ProductionOutput_ProductionOutputId",
                        column: x => x.ProductionOutputId,
                        principalTable: "ProductionOutput",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPBatch_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPBatch_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPBatch_WarehouseLocation_WarehouseLocationId",
                        column: x => x.WarehouseLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CastingBatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    BatchNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    AlloyId = table.Column<int>(type: "int", nullable: false),
                    Diameter = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    OperatorUserId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    BilletCastMasterId = table.Column<int>(type: "int", nullable: false),
                    NoOfBillets = table.Column<int>(type: "int", nullable: true),
                    WarehouseLocationId = table.Column<int>(type: "int", nullable: true),
                    OutputQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    OutputUomId = table.Column<int>(type: "int", nullable: false),
                    LossWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    OutputLotId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_CastingBatch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CastingBatch_Alloy_AlloyId",
                        column: x => x.AlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingBatch_BilletCastMaster_BilletCastMasterId",
                        column: x => x.BilletCastMasterId,
                        principalTable: "BilletCastMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingBatch_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingBatch_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingBatch_Machine_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingBatch_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingBatch_RawMaterialLot_OutputLotId",
                        column: x => x.OutputLotId,
                        principalTable: "RawMaterialLot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingBatch_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingBatch_Uom_OutputUomId",
                        column: x => x.OutputUomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingBatch_Users_OperatorUserId",
                        column: x => x.OperatorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingBatch_WarehouseLocation_WarehouseLocationId",
                        column: x => x.WarehouseLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HomogenizationTemperatureLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    HomogenizationBatchId = table.Column<int>(type: "int", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    ZoneNo = table.Column<int>(type: "int", nullable: true),
                    Temperature = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    TargetTemperature = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    RecordedByUserId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomogenizationTemperatureLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HomogenizationTemperatureLog_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationTemperatureLog_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationTemperatureLog_HomogenizationBatch_HomogenizationBatchId",
                        column: x => x.HomogenizationBatchId,
                        principalTable: "HomogenizationBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationTemperatureLog_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationTemperatureLog_Users_RecordedByUserId",
                        column: x => x.RecordedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MeltingChemicalComposition",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    MeltingBatchId = table.Column<int>(type: "int", nullable: false),
                    SampleNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ChemicalKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ChemicalValue = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: true),
                    LowerLimit = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    UpperLimit = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    IsWithinSpecification = table.Column<bool>(type: "bit", nullable: false),
                    TestedByUserId = table.Column<int>(type: "int", nullable: false),
                    TestedOn = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeltingChemicalComposition", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeltingChemicalComposition_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingChemicalComposition_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingChemicalComposition_MeltingBatch_MeltingBatchId",
                        column: x => x.MeltingBatchId,
                        principalTable: "MeltingBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingChemicalComposition_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingChemicalComposition_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingChemicalComposition_Users_TestedByUserId",
                        column: x => x.TestedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MeltingObservation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    MeltingBatchId = table.Column<int>(type: "int", nullable: false),
                    ObservationCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ObservationValue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    UomId = table.Column<int>(type: "int", nullable: true),
                    ObservedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    ObservedByUserId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeltingObservation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeltingObservation_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingObservation_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingObservation_MeltingBatch_MeltingBatchId",
                        column: x => x.MeltingBatchId,
                        principalTable: "MeltingBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingObservation_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingObservation_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingObservation_Users_ObservedByUserId",
                        column: x => x.ObservedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MeltingProcessLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    MeltingBatchId = table.Column<int>(type: "int", nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_MeltingProcessLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeltingProcessLog_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingProcessLog_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingProcessLog_MeltingBatch_MeltingBatchId",
                        column: x => x.MeltingBatchId,
                        principalTable: "MeltingBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingProcessLog_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingProcessLog_ProcessMaster_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "ProcessMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingProcessLog_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackingSpecificationMaterial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    PackingSpecificationId = table.Column<int>(type: "int", nullable: false),
                    PackingMaterialId = table.Column<int>(type: "int", nullable: false),
                    SequenceNo = table.Column<int>(type: "int", nullable: false),
                    QuantityPerBundle = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    MaterialInstruction = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_PackingSpecificationMaterial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackingSpecificationMaterial_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecificationMaterial_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecificationMaterial_PackingMaterial_PackingMaterialId",
                        column: x => x.PackingMaterialId,
                        principalTable: "PackingMaterial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecificationMaterial_PackingSpecification_PackingSpecificationId",
                        column: x => x.PackingSpecificationId,
                        principalTable: "PackingSpecification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecificationMaterial_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingSpecificationMaterial_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityPlanCheckpoint",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    QualityPlanId = table.Column<int>(type: "int", nullable: false),
                    SequenceNo = table.Column<int>(type: "int", nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    CheckpointCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CheckpointName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    InspectionType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
                    SamplingMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_QualityPlanCheckpoint", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityPlanCheckpoint_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlanCheckpoint_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlanCheckpoint_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlanCheckpoint_ProcessMaster_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "ProcessMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlanCheckpoint_QualityPlan_QualityPlanId",
                        column: x => x.QualityPlanId,
                        principalTable: "QualityPlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AgeingTemperatureLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    AgeingBatchId = table.Column<int>(type: "int", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    ZoneNo = table.Column<int>(type: "int", nullable: true),
                    Temperature = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    TargetTemperature = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    RecordedByUserId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgeingTemperatureLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgeingTemperatureLog_AgeingBatch_AgeingBatchId",
                        column: x => x.AgeingBatchId,
                        principalTable: "AgeingBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingTemperatureLog_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingTemperatureLog_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingTemperatureLog_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingTemperatureLog_Users_RecordedByUserId",
                        column: x => x.RecordedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AgeingPlanItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    AgeingPlanId = table.Column<int>(type: "int", nullable: false),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: false),
                    TemperId = table.Column<int>(type: "int", nullable: true),
                    SourceWIPBatchId = table.Column<int>(type: "int", nullable: false),
                    PlannedQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    PlannedWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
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
                    table.PrimaryKey("PK_AgeingPlanItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgeingPlanItem_AgeingPlan_AgeingPlanId",
                        column: x => x.AgeingPlanId,
                        principalTable: "AgeingPlan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlanItem_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlanItem_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlanItem_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlanItem_ProductionBatch_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlanItem_Temper_TemperId",
                        column: x => x.TemperId,
                        principalTable: "Temper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlanItem_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingPlanItem_WIPBatch_SourceWIPBatchId",
                        column: x => x.SourceWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NonConformance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    NCRNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RawMaterialLotId = table.Column<int>(type: "int", nullable: true),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: true),
                    QualityCheckId = table.Column<int>(type: "int", nullable: true),
                    ProcessId = table.Column<int>(type: "int", nullable: true),
                    ReasonCodeId = table.Column<int>(type: "int", nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Disposition = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    RaisedByUserId = table.Column<int>(type: "int", nullable: false),
                    WIPBatchId = table.Column<int>(type: "int", nullable: true),
                    AffectedQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    UomId = table.Column<int>(type: "int", nullable: true),
                    AffectedWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    ProductionRejectionId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_NonConformance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NonConformance_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_ProcessMaster_ProcessId",
                        column: x => x.ProcessId,
                        principalTable: "ProcessMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_ProductionBatch_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_ProductionRejection_ProductionRejectionId",
                        column: x => x.ProductionRejectionId,
                        principalTable: "ProductionRejection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_QualityCheck_QualityCheckId",
                        column: x => x.QualityCheckId,
                        principalTable: "QualityCheck",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_RawMaterialLot_RawMaterialLotId",
                        column: x => x.RawMaterialLotId,
                        principalTable: "RawMaterialLot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_ReasonCode_ReasonCodeId",
                        column: x => x.ReasonCodeId,
                        principalTable: "ReasonCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_Users_RaisedByUserId",
                        column: x => x.RaisedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NonConformance_WIPBatch_WIPBatchId",
                        column: x => x.WIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityRelease",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: false),
                    ReleaseNo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    ReleasedByUserId = table.Column<int>(type: "int", nullable: false),
                    ReleasedQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    ReleasedWeight = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    QualityCheckId = table.Column<int>(type: "int", nullable: false),
                    WIPBatchId = table.Column<int>(type: "int", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityRelease", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityRelease_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityRelease_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityRelease_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityRelease_ProductionBatch_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityRelease_QualityCheck_QualityCheckId",
                        column: x => x.QualityCheckId,
                        principalTable: "QualityCheck",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityRelease_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityRelease_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityRelease_Users_ReleasedByUserId",
                        column: x => x.ReleasedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityRelease_WIPBatch_WIPBatchId",
                        column: x => x.WIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScrapRecovery",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionRejectionId = table.Column<int>(type: "int", nullable: false),
                    DestinationItemId = table.Column<int>(type: "int", nullable: false),
                    RecoveryNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WIPBatchId = table.Column<int>(type: "int", nullable: true),
                    RecoveryQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    RecoveryWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    WarehouseLocationId = table.Column<int>(type: "int", nullable: false),
                    RecoveryDateTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    RecoveredByUserId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_ScrapRecovery", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScrapRecovery_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScrapRecovery_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScrapRecovery_ItemMaster_DestinationItemId",
                        column: x => x.DestinationItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScrapRecovery_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScrapRecovery_ProductionRejection_ProductionRejectionId",
                        column: x => x.ProductionRejectionId,
                        principalTable: "ProductionRejection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScrapRecovery_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScrapRecovery_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScrapRecovery_Users_RecoveredByUserId",
                        column: x => x.RecoveredByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScrapRecovery_WIPBatch_WIPBatchId",
                        column: x => x.WIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScrapRecovery_WarehouseLocation_WarehouseLocationId",
                        column: x => x.WarehouseLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SurfaceTreatmentItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    SurfaceTreatmentOrderId = table.Column<int>(type: "int", nullable: false),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: false),
                    InputQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    InputWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    RequiredColourCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OutputQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    OutputWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    SourceWIPBatchId = table.Column<int>(type: "int", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    OutputWIPBatchId = table.Column<int>(type: "int", nullable: true),
                    ProductionRejectionId = table.Column<int>(type: "int", nullable: true),
                    CoatingWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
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
                    table.PrimaryKey("PK_SurfaceTreatmentItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentItem_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentItem_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentItem_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentItem_ProductionBatch_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentItem_ProductionRejection_ProductionRejectionId",
                        column: x => x.ProductionRejectionId,
                        principalTable: "ProductionRejection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentItem_SurfaceTreatmentOrder_SurfaceTreatmentOrderId",
                        column: x => x.SurfaceTreatmentOrderId,
                        principalTable: "SurfaceTreatmentOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentItem_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentItem_WIPBatch_OutputWIPBatchId",
                        column: x => x.OutputWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentItem_WIPBatch_SourceWIPBatchId",
                        column: x => x.SourceWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WIPTransfer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    TransferNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceWIPBatchId = table.Column<int>(type: "int", nullable: false),
                    FromProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    ToProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    FromLocationId = table.Column<int>(type: "int", nullable: true),
                    ToLocationId = table.Column<int>(type: "int", nullable: true),
                    TransferQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    TransferWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    TransferDateTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    TransferredByUserId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ReasonCodeId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_WIPTransfer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_ProductionOperation_FromProductionOperationId",
                        column: x => x.FromProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_ProductionOperation_ToProductionOperationId",
                        column: x => x.ToProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_ReasonCode_ReasonCodeId",
                        column: x => x.ReasonCodeId,
                        principalTable: "ReasonCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_Users_TransferredByUserId",
                        column: x => x.TransferredByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_WIPBatch_SourceWIPBatchId",
                        column: x => x.SourceWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_WarehouseLocation_FromLocationId",
                        column: x => x.FromLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransfer_WarehouseLocation_ToLocationId",
                        column: x => x.ToLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CastingChemicalComposition",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    CastingBatchId = table.Column<int>(type: "int", nullable: false),
                    SampleNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ChemicalKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ChemicalValue = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    IsWithinSpecification = table.Column<bool>(type: "bit", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    LowerLimit = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    UpperLimit = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    TestedByUserId = table.Column<int>(type: "int", nullable: false),
                    TestedOn = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CastingChemicalComposition", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CastingChemicalComposition_CastingBatch_CastingBatchId",
                        column: x => x.CastingBatchId,
                        principalTable: "CastingBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingChemicalComposition_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingChemicalComposition_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingChemicalComposition_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingChemicalComposition_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingChemicalComposition_Users_TestedByUserId",
                        column: x => x.TestedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CastingRejection",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    CastingBatchId = table.Column<int>(type: "int", nullable: false),
                    ReasonCodeId = table.Column<int>(type: "int", nullable: false),
                    RejectionWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    RejectionDate = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CastingRejection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CastingRejection_CastingBatch_CastingBatchId",
                        column: x => x.CastingBatchId,
                        principalTable: "CastingBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingRejection_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingRejection_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingRejection_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CastingRejection_ReasonCode_ReasonCodeId",
                        column: x => x.ReasonCodeId,
                        principalTable: "ReasonCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HomogenizationBatchItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    HomogenizationBatchId = table.Column<int>(type: "int", nullable: false),
                    CastingBatchId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    WarehouseLocationId = table.Column<int>(type: "int", nullable: true),
                    OutputWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    LossWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    OutputLotId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_HomogenizationBatchItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatchItem_CastingBatch_CastingBatchId",
                        column: x => x.CastingBatchId,
                        principalTable: "CastingBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatchItem_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatchItem_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatchItem_HomogenizationBatch_HomogenizationBatchId",
                        column: x => x.HomogenizationBatchId,
                        principalTable: "HomogenizationBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatchItem_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatchItem_RawMaterialLot_OutputLotId",
                        column: x => x.OutputLotId,
                        principalTable: "RawMaterialLot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatchItem_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HomogenizationBatchItem_WarehouseLocation_WarehouseLocationId",
                        column: x => x.WarehouseLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MeltingOutput",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    MeltingBatchId = table.Column<int>(type: "int", nullable: false),
                    OutputType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CastingBatchId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    OutputDateTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    ReasonCodeId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeltingOutput", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeltingOutput_CastingBatch_CastingBatchId",
                        column: x => x.CastingBatchId,
                        principalTable: "CastingBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingOutput_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingOutput_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingOutput_ItemMaster_ItemId",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingOutput_MeltingBatch_MeltingBatchId",
                        column: x => x.MeltingBatchId,
                        principalTable: "MeltingBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingOutput_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingOutput_ReasonCode_ReasonCodeId",
                        column: x => x.ReasonCodeId,
                        principalTable: "ReasonCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingOutput_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityPlanCheckpointParameter",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    QualityPlanCheckpointId = table.Column<int>(type: "int", nullable: false),
                    QualityParameterId = table.Column<int>(type: "int", nullable: false),
                    SequenceNo = table.Column<int>(type: "int", nullable: false),
                    LowerLimit = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    UpperLimit = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    TargetValue = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    SpecificationText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SamplingQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    SamplingUomId = table.Column<int>(type: "int", nullable: true),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_QualityPlanCheckpointParameter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityPlanCheckpointParameter_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlanCheckpointParameter_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlanCheckpointParameter_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlanCheckpointParameter_QualityParameterMaster_QualityParameterId",
                        column: x => x.QualityParameterId,
                        principalTable: "QualityParameterMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlanCheckpointParameter_QualityPlanCheckpoint_QualityPlanCheckpointId",
                        column: x => x.QualityPlanCheckpointId,
                        principalTable: "QualityPlanCheckpoint",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityPlanCheckpointParameter_Uom_SamplingUomId",
                        column: x => x.SamplingUomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AgeingBatchItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    AgeingBatchId = table.Column<int>(type: "int", nullable: false),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: false),
                    SourceWIPBatchId = table.Column<int>(type: "int", nullable: false),
                    ChargeQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    ChargeWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    TemperId = table.Column<int>(type: "int", nullable: true),
                    AgeingPlanItemId = table.Column<int>(type: "int", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    OutputQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    OutputWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    OutputWIPBatchId = table.Column<int>(type: "int", nullable: true),
                    ProductionRejectionId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_AgeingBatchItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgeingBatchItem_AgeingBatch_AgeingBatchId",
                        column: x => x.AgeingBatchId,
                        principalTable: "AgeingBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatchItem_AgeingPlanItem_AgeingPlanItemId",
                        column: x => x.AgeingPlanItemId,
                        principalTable: "AgeingPlanItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatchItem_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatchItem_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatchItem_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatchItem_ProductionBatch_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatchItem_ProductionRejection_ProductionRejectionId",
                        column: x => x.ProductionRejectionId,
                        principalTable: "ProductionRejection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatchItem_Temper_TemperId",
                        column: x => x.TemperId,
                        principalTable: "Temper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatchItem_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatchItem_WIPBatch_OutputWIPBatchId",
                        column: x => x.OutputWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgeingBatchItem_WIPBatch_SourceWIPBatchId",
                        column: x => x.SourceWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReworkOrder",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ReworkNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NonConformanceId = table.Column<int>(type: "int", nullable: false),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: false),
                    ReworkProcessId = table.Column<int>(type: "int", nullable: false),
                    PlannedQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    PlannedByUserId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    SourceWIPBatchId = table.Column<int>(type: "int", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    PlannedWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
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
                    table.PrimaryKey("PK_ReworkOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReworkOrder_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkOrder_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkOrder_NonConformance_NonConformanceId",
                        column: x => x.NonConformanceId,
                        principalTable: "NonConformance",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkOrder_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkOrder_ProcessMaster_ReworkProcessId",
                        column: x => x.ReworkProcessId,
                        principalTable: "ProcessMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkOrder_ProductionBatch_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkOrder_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkOrder_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkOrder_Users_PlannedByUserId",
                        column: x => x.PlannedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkOrder_WIPBatch_SourceWIPBatchId",
                        column: x => x.SourceWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackingOrderItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    PackingOrderId = table.Column<int>(type: "int", nullable: false),
                    LineNo = table.Column<int>(type: "int", nullable: false),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    PackingTypeId = table.Column<int>(type: "int", nullable: false),
                    RequiredQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    PackingSpecificationId = table.Column<int>(type: "int", nullable: true),
                    RequiredLengthMm = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CustomerSpecification = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    QualityReleaseId = table.Column<int>(type: "int", nullable: false),
                    SourceWIPBatchId = table.Column<int>(type: "int", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_PackingOrderItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_ItemMaster_ItemId",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_PackingOrder_PackingOrderId",
                        column: x => x.PackingOrderId,
                        principalTable: "PackingOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_PackingSpecification_PackingSpecificationId",
                        column: x => x.PackingSpecificationId,
                        principalTable: "PackingSpecification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_PackingType_PackingTypeId",
                        column: x => x.PackingTypeId,
                        principalTable: "PackingType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_ProductionBatch_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_QualityRelease_QualityReleaseId",
                        column: x => x.QualityReleaseId,
                        principalTable: "QualityRelease",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingOrderItem_WIPBatch_SourceWIPBatchId",
                        column: x => x.SourceWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MeltingRawMaterial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    MeltingBatchId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    RawMaterialLotId = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    ScrapRecoveryId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_MeltingRawMaterial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeltingRawMaterial_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingRawMaterial_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingRawMaterial_ItemMaster_ItemId",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingRawMaterial_MeltingBatch_MeltingBatchId",
                        column: x => x.MeltingBatchId,
                        principalTable: "MeltingBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingRawMaterial_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingRawMaterial_RawMaterialLot_RawMaterialLotId",
                        column: x => x.RawMaterialLotId,
                        principalTable: "RawMaterialLot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingRawMaterial_ScrapRecovery_ScrapRecoveryId",
                        column: x => x.ScrapRecoveryId,
                        principalTable: "ScrapRecovery",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeltingRawMaterial_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SurfaceTreatmentProcessLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    SurfaceTreatmentOrderId = table.Column<int>(type: "int", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: true),
                    SequenceNo = table.Column<int>(type: "int", nullable: false),
                    TreatmentMasterId = table.Column<int>(type: "int", nullable: false),
                    OperatorUserId = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    InputQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    OutputQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    InputWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    OutputWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    ParameterData = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    SurfaceTreatmentItemId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SurfaceTreatmentProcessLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentProcessLog_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentProcessLog_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentProcessLog_Machine_MachineId",
                        column: x => x.MachineId,
                        principalTable: "Machine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentProcessLog_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentProcessLog_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentProcessLog_SurfaceTreatmentItem_SurfaceTreatmentItemId",
                        column: x => x.SurfaceTreatmentItemId,
                        principalTable: "SurfaceTreatmentItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentProcessLog_SurfaceTreatmentOrder_SurfaceTreatmentOrderId",
                        column: x => x.SurfaceTreatmentOrderId,
                        principalTable: "SurfaceTreatmentOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentProcessLog_TreatmentMaster_TreatmentMasterId",
                        column: x => x.TreatmentMasterId,
                        principalTable: "TreatmentMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceTreatmentProcessLog_Users_OperatorUserId",
                        column: x => x.OperatorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SurfaceVendorMovement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    SurfaceTreatmentItemId = table.Column<int>(type: "int", nullable: false),
                    MovementType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DispatchId = table.Column<int>(type: "int", nullable: true),
                    DocumentNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    MovementDateTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    PerformedByUserId = table.Column<int>(type: "int", nullable: false),
                    RequestKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurfaceVendorMovement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SurfaceVendorMovement_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceVendorMovement_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceVendorMovement_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceVendorMovement_SurfaceTreatmentItem_SurfaceTreatmentItemId",
                        column: x => x.SurfaceTreatmentItemId,
                        principalTable: "SurfaceTreatmentItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceVendorMovement_SurfaceVendorMovement_DispatchId",
                        column: x => x.DispatchId,
                        principalTable: "SurfaceVendorMovement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceVendorMovement_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SurfaceVendorMovement_Users_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WIPTransferReceipt",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ReceiptNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WIPTransferId = table.Column<int>(type: "int", nullable: false),
                    DestinationWIPBatchId = table.Column<int>(type: "int", nullable: false),
                    ReceivedQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    ReceivedWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    ReceivedByUserId = table.Column<int>(type: "int", nullable: false),
                    ReceivedDateTime = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    ReasonCodeId = table.Column<int>(type: "int", nullable: true),
                    RequestKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReversalOfReceiptId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WIPTransferReceipt", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WIPTransferReceipt_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransferReceipt_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransferReceipt_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransferReceipt_ReasonCode_ReasonCodeId",
                        column: x => x.ReasonCodeId,
                        principalTable: "ReasonCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransferReceipt_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransferReceipt_Users_ReceivedByUserId",
                        column: x => x.ReceivedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransferReceipt_WIPBatch_DestinationWIPBatchId",
                        column: x => x.DestinationWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransferReceipt_WIPTransferReceipt_ReversalOfReceiptId",
                        column: x => x.ReversalOfReceiptId,
                        principalTable: "WIPTransferReceipt",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransferReceipt_WIPTransfer_WIPTransferId",
                        column: x => x.WIPTransferId,
                        principalTable: "WIPTransfer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityInspectionResult",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    QualityCheckId = table.Column<int>(type: "int", nullable: false),
                    TestCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MeasuredValue = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    TextValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UomId = table.Column<int>(type: "int", nullable: true),
                    LowerLimit = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    UpperLimit = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    ResultStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    QualityParameterId = table.Column<int>(type: "int", nullable: false),
                    QualityInspectionSampleId = table.Column<int>(type: "int", nullable: true),
                    QualityPlanCheckpointParameterId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_QualityInspectionResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityInspectionResult_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityInspectionResult_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityInspectionResult_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityInspectionResult_QualityCheck_QualityCheckId",
                        column: x => x.QualityCheckId,
                        principalTable: "QualityCheck",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityInspectionResult_QualityInspectionSample_QualityInspectionSampleId",
                        column: x => x.QualityInspectionSampleId,
                        principalTable: "QualityInspectionSample",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityInspectionResult_QualityParameterMaster_QualityParameterId",
                        column: x => x.QualityParameterId,
                        principalTable: "QualityParameterMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityInspectionResult_QualityPlanCheckpointParameter_QualityPlanCheckpointParameterId",
                        column: x => x.QualityPlanCheckpointParameterId,
                        principalTable: "QualityPlanCheckpointParameter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityInspectionResult_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReworkResult",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ReworkOrderId = table.Column<int>(type: "int", nullable: false),
                    CompletionDate = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    GoodQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    RejectedQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    CompletedByUserId = table.Column<int>(type: "int", nullable: false),
                    GoodWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    RejectedWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    OutputWIPBatchId = table.Column<int>(type: "int", nullable: true),
                    ProductionRejectionId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReworkResult", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReworkResult_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkResult_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkResult_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkResult_ProductionRejection_ProductionRejectionId",
                        column: x => x.ProductionRejectionId,
                        principalTable: "ProductionRejection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkResult_ReworkOrder_ReworkOrderId",
                        column: x => x.ReworkOrderId,
                        principalTable: "ReworkOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkResult_Users_CompletedByUserId",
                        column: x => x.CompletedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReworkResult_WIPBatch_OutputWIPBatchId",
                        column: x => x.OutputWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bundle",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    BundleNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PackingOrderId = table.Column<int>(type: "int", nullable: false),
                    SalesOrderItemId = table.Column<int>(type: "int", nullable: true),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    PackingSpecificationId = table.Column<int>(type: "int", nullable: true),
                    ProfileId = table.Column<int>(type: "int", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    PackingTypeId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    NetWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    GrossWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    BarcodeId = table.Column<int>(type: "int", nullable: true),
                    PackedByUserId = table.Column<int>(type: "int", nullable: true),
                    PackedOn = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    PackingOrderItemId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_Bundle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bundle_BarcodeLabel_BarcodeId",
                        column: x => x.BarcodeId,
                        principalTable: "BarcodeLabel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_Customer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_ItemMaster_ItemId",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_PackingOrderItem_PackingOrderItemId",
                        column: x => x.PackingOrderItemId,
                        principalTable: "PackingOrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_PackingOrder_PackingOrderId",
                        column: x => x.PackingOrderId,
                        principalTable: "PackingOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_PackingSpecification_PackingSpecificationId",
                        column: x => x.PackingSpecificationId,
                        principalTable: "PackingSpecification",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_PackingType_PackingTypeId",
                        column: x => x.PackingTypeId,
                        principalTable: "PackingType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_ProductionBatch_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_ProfileMaster_ProfileId",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_SalesOrderItem_SalesOrderItemId",
                        column: x => x.SalesOrderItemId,
                        principalTable: "SalesOrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_StatusMaster_StatusId",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bundle_Users_PackedByUserId",
                        column: x => x.PackedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WIPTransaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    WIPBatchId = table.Column<int>(type: "int", nullable: false),
                    TransactionType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FromProcessId = table.Column<int>(type: "int", nullable: true),
                    ToProcessId = table.Column<int>(type: "int", nullable: true),
                    FromLocationId = table.Column<int>(type: "int", nullable: true),
                    ToLocationId = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    PerformedByUserId = table.Column<int>(type: "int", nullable: false),
                    ReasonCodeId = table.Column<int>(type: "int", nullable: true),
                    ReferenceNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TransactionNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RelatedWIPBatchId = table.Column<int>(type: "int", nullable: true),
                    Direction = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EventKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LegNo = table.Column<int>(type: "int", nullable: false),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: true),
                    ProductionOutputId = table.Column<int>(type: "int", nullable: true),
                    ProductionRejectionId = table.Column<int>(type: "int", nullable: true),
                    WIPTransferId = table.Column<int>(type: "int", nullable: true),
                    WIPTransferReceiptId = table.Column<int>(type: "int", nullable: true),
                    ReversalOfTransactionId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WIPTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_ProcessMaster_FromProcessId",
                        column: x => x.FromProcessId,
                        principalTable: "ProcessMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_ProcessMaster_ToProcessId",
                        column: x => x.ToProcessId,
                        principalTable: "ProcessMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_ProductionOperation_ProductionOperationId",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_ProductionOutput_ProductionOutputId",
                        column: x => x.ProductionOutputId,
                        principalTable: "ProductionOutput",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_ProductionRejection_ProductionRejectionId",
                        column: x => x.ProductionRejectionId,
                        principalTable: "ProductionRejection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_ReasonCode_ReasonCodeId",
                        column: x => x.ReasonCodeId,
                        principalTable: "ReasonCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_Users_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_WIPBatch_RelatedWIPBatchId",
                        column: x => x.RelatedWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_WIPBatch_WIPBatchId",
                        column: x => x.WIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_WIPTransaction_ReversalOfTransactionId",
                        column: x => x.ReversalOfTransactionId,
                        principalTable: "WIPTransaction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_WIPTransferReceipt_WIPTransferReceiptId",
                        column: x => x.WIPTransferReceiptId,
                        principalTable: "WIPTransferReceipt",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_WIPTransfer_WIPTransferId",
                        column: x => x.WIPTransferId,
                        principalTable: "WIPTransfer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_WarehouseLocation_FromLocationId",
                        column: x => x.FromLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WIPTransaction_WarehouseLocation_ToLocationId",
                        column: x => x.ToLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityMeasurement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    QualityInspectionResultId = table.Column<int>(type: "int", nullable: false),
                    MeasurementPoint = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReadingSequence = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    MeasuredAt = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    MeasuredByUserId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityMeasurement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityMeasurement_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityMeasurement_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityMeasurement_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityMeasurement_QualityInspectionResult_QualityInspectionResultId",
                        column: x => x.QualityInspectionResultId,
                        principalTable: "QualityInspectionResult",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityMeasurement_Users_MeasuredByUserId",
                        column: x => x.MeasuredByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BundleItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    BundleId = table.Column<int>(type: "int", nullable: false),
                    PieceNo = table.Column<int>(type: "int", nullable: false),
                    LengthMm = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    QualityStatusId = table.Column<int>(type: "int", nullable: true),
                    SourceWIPBatchId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_BundleItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BundleItem_Bundle_BundleId",
                        column: x => x.BundleId,
                        principalTable: "Bundle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BundleItem_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BundleItem_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BundleItem_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BundleItem_StatusMaster_QualityStatusId",
                        column: x => x.QualityStatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BundleItem_WIPBatch_SourceWIPBatchId",
                        column: x => x.SourceWIPBatchId,
                        principalTable: "WIPBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BundleTareWeight",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    BundleId = table.Column<int>(type: "int", nullable: false),
                    PackingMaterialId = table.Column<int>(type: "int", nullable: true),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_BundleTareWeight", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BundleTareWeight_Bundle_BundleId",
                        column: x => x.BundleId,
                        principalTable: "Bundle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BundleTareWeight_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BundleTareWeight_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BundleTareWeight_PackingMaterial_PackingMaterialId",
                        column: x => x.PackingMaterialId,
                        principalTable: "PackingMaterial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BundleTareWeight_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BundleTareWeight_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FinishedGoodsReceiptItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    FinishedGoodsReceiptId = table.Column<int>(type: "int", nullable: false),
                    BundleId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    QualityReleaseId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_FinishedGoodsReceiptItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceiptItem_Bundle_BundleId",
                        column: x => x.BundleId,
                        principalTable: "Bundle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceiptItem_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceiptItem_FinishedGoodsReceipt_FinishedGoodsReceiptId",
                        column: x => x.FinishedGoodsReceiptId,
                        principalTable: "FinishedGoodsReceipt",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceiptItem_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceiptItem_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceiptItem_QualityRelease_QualityReleaseId",
                        column: x => x.QualityReleaseId,
                        principalTable: "QualityRelease",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsReceiptItem_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackingMaterialUsage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    BundleId = table.Column<int>(type: "int", nullable: false),
                    PackingMaterialId = table.Column<int>(type: "int", nullable: false),
                    StockBalanceId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    RequestKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReversalOfUsageId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackingMaterialUsage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackingMaterialUsage_Bundle_BundleId",
                        column: x => x.BundleId,
                        principalTable: "Bundle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingMaterialUsage_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingMaterialUsage_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingMaterialUsage_PackingMaterialUsage_ReversalOfUsageId",
                        column: x => x.ReversalOfUsageId,
                        principalTable: "PackingMaterialUsage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingMaterialUsage_PackingMaterial_PackingMaterialId",
                        column: x => x.PackingMaterialId,
                        principalTable: "PackingMaterial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingMaterialUsage_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingMaterialUsage_StockBalance_StockBalanceId",
                        column: x => x.StockBalanceId,
                        principalTable: "StockBalance",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingMaterialUsage_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackingVerification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    BundleId = table.Column<int>(type: "int", nullable: false),
                    VerifiedByUserId = table.Column<int>(type: "int", nullable: false),
                    VerifiedOn = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    ResultStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    VerifiedQuantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    VerifiedWeight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackingVerification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackingVerification_Bundle_BundleId",
                        column: x => x.BundleId,
                        principalTable: "Bundle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingVerification_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingVerification_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingVerification_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingVerification_Users_VerifiedByUserId",
                        column: x => x.VerifiedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FinishedGoodsTransaction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    BundleId = table.Column<int>(type: "int", nullable: false),
                    TransactionType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FromLocationId = table.Column<int>(type: "int", nullable: true),
                    ToLocationId = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    PerformedByUserId = table.Column<int>(type: "int", nullable: false),
                    WarehouseId = table.Column<int>(type: "int", nullable: false),
                    FinishedGoodsReceiptItemId = table.Column<int>(type: "int", nullable: true),
                    ReversalOfTransactionId = table.Column<int>(type: "int", nullable: true),
                    RequestKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinishedGoodsTransaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsTransaction_Bundle_BundleId",
                        column: x => x.BundleId,
                        principalTable: "Bundle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsTransaction_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsTransaction_FinishedGoodsReceiptItem_FinishedGoodsReceiptItemId",
                        column: x => x.FinishedGoodsReceiptItemId,
                        principalTable: "FinishedGoodsReceiptItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsTransaction_FinishedGoodsTransaction_ReversalOfTransactionId",
                        column: x => x.ReversalOfTransactionId,
                        principalTable: "FinishedGoodsTransaction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsTransaction_HeadOffice_HeadOfficeId",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsTransaction_Plant_PlantId",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsTransaction_Uom_UomId",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsTransaction_Users_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsTransaction_WarehouseLocation_FromLocationId",
                        column: x => x.FromLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsTransaction_WarehouseLocation_ToLocationId",
                        column: x => x.ToLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishedGoodsTransaction_Warehouse_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatch_AgeingPlanId",
                table: "AgeingBatch",
                column: "AgeingPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatch_CompanyId_PlantId_Code",
                table: "AgeingBatch",
                columns: new[] { "CompanyId", "PlantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatch_FurnaceId",
                table: "AgeingBatch",
                column: "FurnaceId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatch_HeadOfficeId",
                table: "AgeingBatch",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatch_OperatorUserId",
                table: "AgeingBatch",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatch_PlantId",
                table: "AgeingBatch",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatch_StatusId",
                table: "AgeingBatch",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatchItem_AgeingBatchId",
                table: "AgeingBatchItem",
                column: "AgeingBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatchItem_AgeingPlanItemId",
                table: "AgeingBatchItem",
                column: "AgeingPlanItemId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatchItem_CompanyId",
                table: "AgeingBatchItem",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatchItem_HeadOfficeId",
                table: "AgeingBatchItem",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatchItem_OutputWIPBatchId",
                table: "AgeingBatchItem",
                column: "OutputWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatchItem_PlantId",
                table: "AgeingBatchItem",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatchItem_ProductionBatchId",
                table: "AgeingBatchItem",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatchItem_ProductionRejectionId",
                table: "AgeingBatchItem",
                column: "ProductionRejectionId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatchItem_SourceWIPBatchId",
                table: "AgeingBatchItem",
                column: "SourceWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatchItem_TemperId",
                table: "AgeingBatchItem",
                column: "TemperId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingBatchItem_UomId",
                table: "AgeingBatchItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlan_CompanyId_PlantId_PlanNo",
                table: "AgeingPlan",
                columns: new[] { "CompanyId", "PlantId", "PlanNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlan_HeadOfficeId",
                table: "AgeingPlan",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlan_MachineProcessMappingId",
                table: "AgeingPlan",
                column: "MachineProcessMappingId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlan_PlantId",
                table: "AgeingPlan",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlan_ProfileId",
                table: "AgeingPlan",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlan_StatusId",
                table: "AgeingPlan",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlan_TemperId",
                table: "AgeingPlan",
                column: "TemperId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlanItem_AgeingPlanId",
                table: "AgeingPlanItem",
                column: "AgeingPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlanItem_CompanyId",
                table: "AgeingPlanItem",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlanItem_HeadOfficeId",
                table: "AgeingPlanItem",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlanItem_PlantId",
                table: "AgeingPlanItem",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlanItem_ProductionBatchId",
                table: "AgeingPlanItem",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlanItem_SourceWIPBatchId",
                table: "AgeingPlanItem",
                column: "SourceWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlanItem_TemperId",
                table: "AgeingPlanItem",
                column: "TemperId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingPlanItem_UomId",
                table: "AgeingPlanItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingTemperatureLog_AgeingBatchId",
                table: "AgeingTemperatureLog",
                column: "AgeingBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingTemperatureLog_CompanyId",
                table: "AgeingTemperatureLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingTemperatureLog_HeadOfficeId",
                table: "AgeingTemperatureLog",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingTemperatureLog_PlantId",
                table: "AgeingTemperatureLog",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_AgeingTemperatureLog_RecordedByUserId",
                table: "AgeingTemperatureLog",
                column: "RecordedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BarcodeLabel_CompanyId",
                table: "BarcodeLabel",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BarcodeLabel_HeadOfficeId",
                table: "BarcodeLabel",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_BarcodeLabel_PlantId",
                table: "BarcodeLabel",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchGenealogy_ChildBatchId",
                table: "BatchGenealogy",
                column: "ChildBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchGenealogy_CompanyId",
                table: "BatchGenealogy",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchGenealogy_HeadOfficeId",
                table: "BatchGenealogy",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchGenealogy_ParentBatchId",
                table: "BatchGenealogy",
                column: "ParentBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchGenealogy_PerformedByUserId",
                table: "BatchGenealogy",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchGenealogy_PlantId",
                table: "BatchGenealogy",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchGenealogy_ProductionOperationId",
                table: "BatchGenealogy",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_BatchGenealogy_UomId",
                table: "BatchGenealogy",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletCastMaster_AlloyId",
                table: "BilletCastMaster",
                column: "AlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletCastMaster_CompanyId",
                table: "BilletCastMaster",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletCastMaster_HeadOfficeId",
                table: "BilletCastMaster",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletCastMaster_PlantId_BilletCode",
                table: "BilletCastMaster",
                columns: new[] { "PlantId", "BilletCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_BarcodeId",
                table: "Bundle",
                column: "BarcodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_CompanyId",
                table: "Bundle",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_CustomerId",
                table: "Bundle",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_HeadOfficeId",
                table: "Bundle",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_ItemId",
                table: "Bundle",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_PackedByUserId",
                table: "Bundle",
                column: "PackedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_PackingOrderId",
                table: "Bundle",
                column: "PackingOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_PackingOrderItemId",
                table: "Bundle",
                column: "PackingOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_PackingSpecificationId",
                table: "Bundle",
                column: "PackingSpecificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_PackingTypeId",
                table: "Bundle",
                column: "PackingTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_PlantId_BundleNo",
                table: "Bundle",
                columns: new[] { "PlantId", "BundleNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_ProductionBatchId",
                table: "Bundle",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_ProfileId",
                table: "Bundle",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_SalesOrderItemId",
                table: "Bundle",
                column: "SalesOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_StatusId",
                table: "Bundle",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Bundle_UomId",
                table: "Bundle",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_BundleItem_BundleId_PieceNo",
                table: "BundleItem",
                columns: new[] { "BundleId", "PieceNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BundleItem_CompanyId",
                table: "BundleItem",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BundleItem_HeadOfficeId",
                table: "BundleItem",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_BundleItem_PlantId",
                table: "BundleItem",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_BundleItem_QualityStatusId",
                table: "BundleItem",
                column: "QualityStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_BundleItem_SourceWIPBatchId",
                table: "BundleItem",
                column: "SourceWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_BundleTareWeight_BundleId",
                table: "BundleTareWeight",
                column: "BundleId");

            migrationBuilder.CreateIndex(
                name: "IX_BundleTareWeight_CompanyId",
                table: "BundleTareWeight",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BundleTareWeight_HeadOfficeId",
                table: "BundleTareWeight",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_BundleTareWeight_PackingMaterialId",
                table: "BundleTareWeight",
                column: "PackingMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_BundleTareWeight_PlantId",
                table: "BundleTareWeight",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_BundleTareWeight_UomId",
                table: "BundleTareWeight",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingBatch_AlloyId",
                table: "CastingBatch",
                column: "AlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingBatch_BilletCastMasterId",
                table: "CastingBatch",
                column: "BilletCastMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingBatch_CompanyId_PlantId_BatchNo",
                table: "CastingBatch",
                columns: new[] { "CompanyId", "PlantId", "BatchNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CastingBatch_HeadOfficeId",
                table: "CastingBatch",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingBatch_MachineId",
                table: "CastingBatch",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingBatch_OperatorUserId",
                table: "CastingBatch",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingBatch_OutputLotId",
                table: "CastingBatch",
                column: "OutputLotId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingBatch_OutputUomId",
                table: "CastingBatch",
                column: "OutputUomId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingBatch_PlantId",
                table: "CastingBatch",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingBatch_StatusId",
                table: "CastingBatch",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingBatch_WarehouseLocationId",
                table: "CastingBatch",
                column: "WarehouseLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingChemicalComposition_CastingBatchId_SampleNo_ChemicalKey",
                table: "CastingChemicalComposition",
                columns: new[] { "CastingBatchId", "SampleNo", "ChemicalKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CastingChemicalComposition_CompanyId",
                table: "CastingChemicalComposition",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingChemicalComposition_HeadOfficeId",
                table: "CastingChemicalComposition",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingChemicalComposition_PlantId",
                table: "CastingChemicalComposition",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingChemicalComposition_TestedByUserId",
                table: "CastingChemicalComposition",
                column: "TestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingChemicalComposition_UomId",
                table: "CastingChemicalComposition",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingRejection_CastingBatchId",
                table: "CastingRejection",
                column: "CastingBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingRejection_CompanyId",
                table: "CastingRejection",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingRejection_HeadOfficeId",
                table: "CastingRejection",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingRejection_PlantId",
                table: "CastingRejection",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingRejection_ReasonCodeId",
                table: "CastingRejection",
                column: "ReasonCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceipt_CompanyId",
                table: "FinishedGoodsReceipt",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceipt_HeadOfficeId",
                table: "FinishedGoodsReceipt",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceipt_PlantId_ReceiptNo",
                table: "FinishedGoodsReceipt",
                columns: new[] { "PlantId", "ReceiptNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceipt_ProductionOrderId",
                table: "FinishedGoodsReceipt",
                column: "ProductionOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceipt_ReceiptByUserId",
                table: "FinishedGoodsReceipt",
                column: "ReceiptByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceipt_StatusId",
                table: "FinishedGoodsReceipt",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceipt_WarehouseId",
                table: "FinishedGoodsReceipt",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceipt_WarehouseLocationId",
                table: "FinishedGoodsReceipt",
                column: "WarehouseLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceiptItem_BundleId",
                table: "FinishedGoodsReceiptItem",
                column: "BundleId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceiptItem_CompanyId",
                table: "FinishedGoodsReceiptItem",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceiptItem_FinishedGoodsReceiptId",
                table: "FinishedGoodsReceiptItem",
                column: "FinishedGoodsReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceiptItem_HeadOfficeId",
                table: "FinishedGoodsReceiptItem",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceiptItem_PlantId",
                table: "FinishedGoodsReceiptItem",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceiptItem_QualityReleaseId",
                table: "FinishedGoodsReceiptItem",
                column: "QualityReleaseId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsReceiptItem_UomId",
                table: "FinishedGoodsReceiptItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsTransaction_BundleId",
                table: "FinishedGoodsTransaction",
                column: "BundleId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsTransaction_CompanyId",
                table: "FinishedGoodsTransaction",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsTransaction_FinishedGoodsReceiptItemId",
                table: "FinishedGoodsTransaction",
                column: "FinishedGoodsReceiptItemId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsTransaction_FromLocationId",
                table: "FinishedGoodsTransaction",
                column: "FromLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsTransaction_HeadOfficeId",
                table: "FinishedGoodsTransaction",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsTransaction_PerformedByUserId",
                table: "FinishedGoodsTransaction",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsTransaction_PlantId_RequestKey",
                table: "FinishedGoodsTransaction",
                columns: new[] { "PlantId", "RequestKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsTransaction_ReversalOfTransactionId",
                table: "FinishedGoodsTransaction",
                column: "ReversalOfTransactionId",
                unique: true,
                filter: "[ReversalOfTransactionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsTransaction_ToLocationId",
                table: "FinishedGoodsTransaction",
                column: "ToLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsTransaction_UomId",
                table: "FinishedGoodsTransaction",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishedGoodsTransaction_WarehouseId",
                table: "FinishedGoodsTransaction",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatch_CompanyId_PlantId_BatchNo",
                table: "HomogenizationBatch",
                columns: new[] { "CompanyId", "PlantId", "BatchNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatch_FurnaceMachineProcessId",
                table: "HomogenizationBatch",
                column: "FurnaceMachineProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatch_HeadOfficeId",
                table: "HomogenizationBatch",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatch_OperatorUserId",
                table: "HomogenizationBatch",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatch_PlantId",
                table: "HomogenizationBatch",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatch_StatusId",
                table: "HomogenizationBatch",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatchItem_CastingBatchId",
                table: "HomogenizationBatchItem",
                column: "CastingBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatchItem_CompanyId",
                table: "HomogenizationBatchItem",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatchItem_HeadOfficeId",
                table: "HomogenizationBatchItem",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatchItem_HomogenizationBatchId",
                table: "HomogenizationBatchItem",
                column: "HomogenizationBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatchItem_OutputLotId",
                table: "HomogenizationBatchItem",
                column: "OutputLotId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatchItem_PlantId",
                table: "HomogenizationBatchItem",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatchItem_UomId",
                table: "HomogenizationBatchItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationBatchItem_WarehouseLocationId",
                table: "HomogenizationBatchItem",
                column: "WarehouseLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationTemperatureLog_CompanyId",
                table: "HomogenizationTemperatureLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationTemperatureLog_HeadOfficeId",
                table: "HomogenizationTemperatureLog",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationTemperatureLog_HomogenizationBatchId",
                table: "HomogenizationTemperatureLog",
                column: "HomogenizationBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationTemperatureLog_PlantId",
                table: "HomogenizationTemperatureLog",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_HomogenizationTemperatureLog_RecordedByUserId",
                table: "HomogenizationTemperatureLog",
                column: "RecordedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingBatch_ActualAlloyId",
                table: "MeltingBatch",
                column: "ActualAlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingBatch_CompanyId_HeatNo",
                table: "MeltingBatch",
                columns: new[] { "CompanyId", "HeatNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MeltingBatch_CompanyId_PlantId_Code",
                table: "MeltingBatch",
                columns: new[] { "CompanyId", "PlantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MeltingBatch_HeadOfficeId",
                table: "MeltingBatch",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingBatch_MachineId",
                table: "MeltingBatch",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingBatch_OperatorUserId",
                table: "MeltingBatch",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingBatch_PlantId",
                table: "MeltingBatch",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingBatch_StatusId",
                table: "MeltingBatch",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingBatch_SupervisorUserId",
                table: "MeltingBatch",
                column: "SupervisorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingBatch_TargetAlloyId",
                table: "MeltingBatch",
                column: "TargetAlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingChemicalComposition_CompanyId",
                table: "MeltingChemicalComposition",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingChemicalComposition_HeadOfficeId",
                table: "MeltingChemicalComposition",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingChemicalComposition_MeltingBatchId_SampleNo_ChemicalKey",
                table: "MeltingChemicalComposition",
                columns: new[] { "MeltingBatchId", "SampleNo", "ChemicalKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MeltingChemicalComposition_PlantId",
                table: "MeltingChemicalComposition",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingChemicalComposition_TestedByUserId",
                table: "MeltingChemicalComposition",
                column: "TestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingChemicalComposition_UomId",
                table: "MeltingChemicalComposition",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingObservation_CompanyId",
                table: "MeltingObservation",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingObservation_HeadOfficeId",
                table: "MeltingObservation",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingObservation_MeltingBatchId",
                table: "MeltingObservation",
                column: "MeltingBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingObservation_ObservedByUserId",
                table: "MeltingObservation",
                column: "ObservedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingObservation_PlantId",
                table: "MeltingObservation",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingObservation_UomId",
                table: "MeltingObservation",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingOutput_CastingBatchId",
                table: "MeltingOutput",
                column: "CastingBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingOutput_CompanyId",
                table: "MeltingOutput",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingOutput_HeadOfficeId",
                table: "MeltingOutput",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingOutput_ItemId",
                table: "MeltingOutput",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingOutput_MeltingBatchId",
                table: "MeltingOutput",
                column: "MeltingBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingOutput_PlantId",
                table: "MeltingOutput",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingOutput_ReasonCodeId",
                table: "MeltingOutput",
                column: "ReasonCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingOutput_UomId",
                table: "MeltingOutput",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingProcessLog_CompanyId",
                table: "MeltingProcessLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingProcessLog_HeadOfficeId",
                table: "MeltingProcessLog",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingProcessLog_MeltingBatchId",
                table: "MeltingProcessLog",
                column: "MeltingBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingProcessLog_PlantId",
                table: "MeltingProcessLog",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingProcessLog_ProcessId",
                table: "MeltingProcessLog",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingProcessLog_UserId",
                table: "MeltingProcessLog",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingRawMaterial_CompanyId",
                table: "MeltingRawMaterial",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingRawMaterial_HeadOfficeId",
                table: "MeltingRawMaterial",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingRawMaterial_ItemId",
                table: "MeltingRawMaterial",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingRawMaterial_MeltingBatchId",
                table: "MeltingRawMaterial",
                column: "MeltingBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingRawMaterial_PlantId",
                table: "MeltingRawMaterial",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingRawMaterial_RawMaterialLotId",
                table: "MeltingRawMaterial",
                column: "RawMaterialLotId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingRawMaterial_ScrapRecoveryId",
                table: "MeltingRawMaterial",
                column: "ScrapRecoveryId");

            migrationBuilder.CreateIndex(
                name: "IX_MeltingRawMaterial_UomId",
                table: "MeltingRawMaterial",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_CompanyId",
                table: "NonConformance",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_HeadOfficeId",
                table: "NonConformance",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_PlantId_NCRNo",
                table: "NonConformance",
                columns: new[] { "PlantId", "NCRNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_ProcessId",
                table: "NonConformance",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_ProductionBatchId",
                table: "NonConformance",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_ProductionRejectionId",
                table: "NonConformance",
                column: "ProductionRejectionId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_QualityCheckId",
                table: "NonConformance",
                column: "QualityCheckId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_RaisedByUserId",
                table: "NonConformance",
                column: "RaisedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_RawMaterialLotId",
                table: "NonConformance",
                column: "RawMaterialLotId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_ReasonCodeId",
                table: "NonConformance",
                column: "ReasonCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_StatusId",
                table: "NonConformance",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_UomId",
                table: "NonConformance",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_NonConformance_WIPBatchId",
                table: "NonConformance",
                column: "WIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingMaterialUsage_BundleId",
                table: "PackingMaterialUsage",
                column: "BundleId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingMaterialUsage_CompanyId",
                table: "PackingMaterialUsage",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingMaterialUsage_HeadOfficeId",
                table: "PackingMaterialUsage",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingMaterialUsage_PackingMaterialId",
                table: "PackingMaterialUsage",
                column: "PackingMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingMaterialUsage_PlantId_RequestKey",
                table: "PackingMaterialUsage",
                columns: new[] { "PlantId", "RequestKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackingMaterialUsage_ReversalOfUsageId",
                table: "PackingMaterialUsage",
                column: "ReversalOfUsageId",
                unique: true,
                filter: "[ReversalOfUsageId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PackingMaterialUsage_StockBalanceId",
                table: "PackingMaterialUsage",
                column: "StockBalanceId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingMaterialUsage_UomId",
                table: "PackingMaterialUsage",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrder_CompanyId",
                table: "PackingOrder",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrder_HeadOfficeId",
                table: "PackingOrder",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrder_PlantId_PackingOrderNo",
                table: "PackingOrder",
                columns: new[] { "PlantId", "PackingOrderNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrder_PlantId_RequestKey",
                table: "PackingOrder",
                columns: new[] { "PlantId", "RequestKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrder_ProductionOrderId",
                table: "PackingOrder",
                column: "ProductionOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrder_SalesOrderId",
                table: "PackingOrder",
                column: "SalesOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrder_StatusId",
                table: "PackingOrder",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_CompanyId",
                table: "PackingOrderItem",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_HeadOfficeId",
                table: "PackingOrderItem",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_ItemId",
                table: "PackingOrderItem",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_PackingOrderId_LineNo",
                table: "PackingOrderItem",
                columns: new[] { "PackingOrderId", "LineNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_PackingSpecificationId",
                table: "PackingOrderItem",
                column: "PackingSpecificationId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_PackingTypeId",
                table: "PackingOrderItem",
                column: "PackingTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_PlantId",
                table: "PackingOrderItem",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_ProductionBatchId",
                table: "PackingOrderItem",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_QualityReleaseId",
                table: "PackingOrderItem",
                column: "QualityReleaseId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_SourceWIPBatchId",
                table: "PackingOrderItem",
                column: "SourceWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_StatusId",
                table: "PackingOrderItem",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingOrderItem_UomId",
                table: "PackingOrderItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecification_BundleQuantityUomId",
                table: "PackingSpecification",
                column: "BundleQuantityUomId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecification_CompanyId",
                table: "PackingSpecification",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecification_CustomerId",
                table: "PackingSpecification",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecification_HeadOfficeId",
                table: "PackingSpecification",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecification_ItemId",
                table: "PackingSpecification",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecification_PackingTypeId",
                table: "PackingSpecification",
                column: "PackingTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecification_PlantId_PackingSpecificationCode_EffectiveFrom",
                table: "PackingSpecification",
                columns: new[] { "PlantId", "PackingSpecificationCode", "EffectiveFrom" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecification_ProfileId",
                table: "PackingSpecification",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecification_StatusId",
                table: "PackingSpecification",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecificationMaterial_CompanyId",
                table: "PackingSpecificationMaterial",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecificationMaterial_HeadOfficeId",
                table: "PackingSpecificationMaterial",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecificationMaterial_PackingMaterialId",
                table: "PackingSpecificationMaterial",
                column: "PackingMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecificationMaterial_PackingSpecificationId_SequenceNo",
                table: "PackingSpecificationMaterial",
                columns: new[] { "PackingSpecificationId", "SequenceNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecificationMaterial_PlantId",
                table: "PackingSpecificationMaterial",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingSpecificationMaterial_UomId",
                table: "PackingSpecificationMaterial",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingTypeMaterial_CompanyId",
                table: "PackingTypeMaterial",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingTypeMaterial_HeadOfficeId",
                table: "PackingTypeMaterial",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingTypeMaterial_PackingMaterialId",
                table: "PackingTypeMaterial",
                column: "PackingMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingTypeMaterial_PackingTypeId_SequenceNo",
                table: "PackingTypeMaterial",
                columns: new[] { "PackingTypeId", "SequenceNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackingTypeMaterial_PlantId",
                table: "PackingTypeMaterial",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingTypeMaterial_UomId",
                table: "PackingTypeMaterial",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingVerification_BundleId",
                table: "PackingVerification",
                column: "BundleId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingVerification_CompanyId",
                table: "PackingVerification",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingVerification_HeadOfficeId",
                table: "PackingVerification",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingVerification_PlantId",
                table: "PackingVerification",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingVerification_VerifiedByUserId",
                table: "PackingVerification",
                column: "VerifiedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatchRawMaterial_BilletHeatingChargeItemId",
                table: "ProductionBatchRawMaterial",
                column: "BilletHeatingChargeItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatchRawMaterial_CompanyId",
                table: "ProductionBatchRawMaterial",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatchRawMaterial_ExtrusionRunItemId",
                table: "ProductionBatchRawMaterial",
                column: "ExtrusionRunItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatchRawMaterial_HeadOfficeId",
                table: "ProductionBatchRawMaterial",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatchRawMaterial_MaterialIssueItemId",
                table: "ProductionBatchRawMaterial",
                column: "MaterialIssueItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatchRawMaterial_PlantId",
                table: "ProductionBatchRawMaterial",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatchRawMaterial_ProductionBatchId",
                table: "ProductionBatchRawMaterial",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatchRawMaterial_RawMaterialLotId",
                table: "ProductionBatchRawMaterial",
                column: "RawMaterialLotId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatchRawMaterial_UomId",
                table: "ProductionBatchRawMaterial",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionResult_CompanyId",
                table: "QualityInspectionResult",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionResult_HeadOfficeId",
                table: "QualityInspectionResult",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionResult_PlantId",
                table: "QualityInspectionResult",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionResult_QualityCheckId",
                table: "QualityInspectionResult",
                column: "QualityCheckId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionResult_QualityInspectionSampleId",
                table: "QualityInspectionResult",
                column: "QualityInspectionSampleId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionResult_QualityParameterId",
                table: "QualityInspectionResult",
                column: "QualityParameterId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionResult_QualityPlanCheckpointParameterId",
                table: "QualityInspectionResult",
                column: "QualityPlanCheckpointParameterId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionResult_UomId",
                table: "QualityInspectionResult",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionSample_CompanyId",
                table: "QualityInspectionSample",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionSample_HeadOfficeId",
                table: "QualityInspectionSample",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionSample_PlantId",
                table: "QualityInspectionSample",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionSample_QualityCheckId",
                table: "QualityInspectionSample",
                column: "QualityCheckId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityInspectionSample_UomId",
                table: "QualityInspectionSample",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityMeasurement_CompanyId",
                table: "QualityMeasurement",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityMeasurement_HeadOfficeId",
                table: "QualityMeasurement",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityMeasurement_MeasuredByUserId",
                table: "QualityMeasurement",
                column: "MeasuredByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityMeasurement_PlantId",
                table: "QualityMeasurement",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityMeasurement_QualityInspectionResultId_MeasurementPoint_ReadingSequence",
                table: "QualityMeasurement",
                columns: new[] { "QualityInspectionResultId", "MeasurementPoint", "ReadingSequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QualityParameterMaster_CompanyId",
                table: "QualityParameterMaster",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityParameterMaster_DefaultUomId",
                table: "QualityParameterMaster",
                column: "DefaultUomId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityParameterMaster_HeadOfficeId",
                table: "QualityParameterMaster",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityParameterMaster_PlantId_ParameterCode",
                table: "QualityParameterMaster",
                columns: new[] { "PlantId", "ParameterCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlan_CompanyId",
                table: "QualityPlan",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlan_CustomerId",
                table: "QualityPlan",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlan_HeadOfficeId",
                table: "QualityPlan",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlan_PlantId_QualityPlanCode_VersionNo",
                table: "QualityPlan",
                columns: new[] { "PlantId", "QualityPlanCode", "VersionNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlan_ProfileId",
                table: "QualityPlan",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlan_StatusId",
                table: "QualityPlan",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpoint_CompanyId",
                table: "QualityPlanCheckpoint",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpoint_HeadOfficeId",
                table: "QualityPlanCheckpoint",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpoint_PlantId",
                table: "QualityPlanCheckpoint",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpoint_ProcessId",
                table: "QualityPlanCheckpoint",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpoint_QualityPlanId_CheckpointCode",
                table: "QualityPlanCheckpoint",
                columns: new[] { "QualityPlanId", "CheckpointCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpoint_QualityPlanId_SequenceNo",
                table: "QualityPlanCheckpoint",
                columns: new[] { "QualityPlanId", "SequenceNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpointParameter_CompanyId",
                table: "QualityPlanCheckpointParameter",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpointParameter_HeadOfficeId",
                table: "QualityPlanCheckpointParameter",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpointParameter_PlantId",
                table: "QualityPlanCheckpointParameter",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpointParameter_QualityParameterId",
                table: "QualityPlanCheckpointParameter",
                column: "QualityParameterId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpointParameter_QualityPlanCheckpointId_SequenceNo",
                table: "QualityPlanCheckpointParameter",
                columns: new[] { "QualityPlanCheckpointId", "SequenceNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QualityPlanCheckpointParameter_SamplingUomId",
                table: "QualityPlanCheckpointParameter",
                column: "SamplingUomId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityRelease_CompanyId",
                table: "QualityRelease",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityRelease_HeadOfficeId",
                table: "QualityRelease",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityRelease_PlantId_ReleaseNo",
                table: "QualityRelease",
                columns: new[] { "PlantId", "ReleaseNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QualityRelease_ProductionBatchId",
                table: "QualityRelease",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityRelease_QualityCheckId",
                table: "QualityRelease",
                column: "QualityCheckId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityRelease_ReleasedByUserId",
                table: "QualityRelease",
                column: "ReleasedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityRelease_StatusId",
                table: "QualityRelease",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityRelease_UomId",
                table: "QualityRelease",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityRelease_WIPBatchId",
                table: "QualityRelease",
                column: "WIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkOrder_CompanyId",
                table: "ReworkOrder",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkOrder_HeadOfficeId",
                table: "ReworkOrder",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkOrder_NonConformanceId",
                table: "ReworkOrder",
                column: "NonConformanceId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkOrder_PlannedByUserId",
                table: "ReworkOrder",
                column: "PlannedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkOrder_PlantId_ReworkNo",
                table: "ReworkOrder",
                columns: new[] { "PlantId", "ReworkNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReworkOrder_ProductionBatchId",
                table: "ReworkOrder",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkOrder_ReworkProcessId",
                table: "ReworkOrder",
                column: "ReworkProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkOrder_SourceWIPBatchId",
                table: "ReworkOrder",
                column: "SourceWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkOrder_StatusId",
                table: "ReworkOrder",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkOrder_UomId",
                table: "ReworkOrder",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkResult_CompanyId",
                table: "ReworkResult",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkResult_CompletedByUserId",
                table: "ReworkResult",
                column: "CompletedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkResult_HeadOfficeId",
                table: "ReworkResult",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkResult_OutputWIPBatchId",
                table: "ReworkResult",
                column: "OutputWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkResult_PlantId",
                table: "ReworkResult",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkResult_ProductionRejectionId",
                table: "ReworkResult",
                column: "ProductionRejectionId");

            migrationBuilder.CreateIndex(
                name: "IX_ReworkResult_ReworkOrderId",
                table: "ReworkResult",
                column: "ReworkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapRecovery_CompanyId",
                table: "ScrapRecovery",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapRecovery_DestinationItemId",
                table: "ScrapRecovery",
                column: "DestinationItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapRecovery_HeadOfficeId",
                table: "ScrapRecovery",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapRecovery_PlantId_RecoveryNo",
                table: "ScrapRecovery",
                columns: new[] { "PlantId", "RecoveryNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ScrapRecovery_ProductionRejectionId",
                table: "ScrapRecovery",
                column: "ProductionRejectionId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapRecovery_RecoveredByUserId",
                table: "ScrapRecovery",
                column: "RecoveredByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapRecovery_StatusId",
                table: "ScrapRecovery",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapRecovery_UomId",
                table: "ScrapRecovery",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapRecovery_WarehouseLocationId",
                table: "ScrapRecovery",
                column: "WarehouseLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ScrapRecovery_WIPBatchId",
                table: "ScrapRecovery",
                column: "WIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentItem_CompanyId",
                table: "SurfaceTreatmentItem",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentItem_HeadOfficeId",
                table: "SurfaceTreatmentItem",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentItem_OutputWIPBatchId",
                table: "SurfaceTreatmentItem",
                column: "OutputWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentItem_PlantId",
                table: "SurfaceTreatmentItem",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentItem_ProductionBatchId",
                table: "SurfaceTreatmentItem",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentItem_ProductionRejectionId",
                table: "SurfaceTreatmentItem",
                column: "ProductionRejectionId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentItem_SourceWIPBatchId",
                table: "SurfaceTreatmentItem",
                column: "SourceWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentItem_SurfaceTreatmentOrderId",
                table: "SurfaceTreatmentItem",
                column: "SurfaceTreatmentOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentItem_UomId",
                table: "SurfaceTreatmentItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentOrder_CompanyId",
                table: "SurfaceTreatmentOrder",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentOrder_FinishMasterId",
                table: "SurfaceTreatmentOrder",
                column: "FinishMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentOrder_HeadOfficeId",
                table: "SurfaceTreatmentOrder",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentOrder_OperatorUserId",
                table: "SurfaceTreatmentOrder",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentOrder_PlantId_OrderNo",
                table: "SurfaceTreatmentOrder",
                columns: new[] { "PlantId", "OrderNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentOrder_PlantId_RequestKey",
                table: "SurfaceTreatmentOrder",
                columns: new[] { "PlantId", "RequestKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentOrder_ProductionOperationId",
                table: "SurfaceTreatmentOrder",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentOrder_SalesOrderId",
                table: "SurfaceTreatmentOrder",
                column: "SalesOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentOrder_StatusId",
                table: "SurfaceTreatmentOrder",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentOrder_TreatmentMasterId",
                table: "SurfaceTreatmentOrder",
                column: "TreatmentMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentOrder_VendorSupplierId",
                table: "SurfaceTreatmentOrder",
                column: "VendorSupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentProcessLog_CompanyId",
                table: "SurfaceTreatmentProcessLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentProcessLog_HeadOfficeId",
                table: "SurfaceTreatmentProcessLog",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentProcessLog_MachineId",
                table: "SurfaceTreatmentProcessLog",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentProcessLog_OperatorUserId",
                table: "SurfaceTreatmentProcessLog",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentProcessLog_PlantId",
                table: "SurfaceTreatmentProcessLog",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentProcessLog_StatusId",
                table: "SurfaceTreatmentProcessLog",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentProcessLog_SurfaceTreatmentItemId_SequenceNo",
                table: "SurfaceTreatmentProcessLog",
                columns: new[] { "SurfaceTreatmentItemId", "SequenceNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentProcessLog_SurfaceTreatmentOrderId",
                table: "SurfaceTreatmentProcessLog",
                column: "SurfaceTreatmentOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceTreatmentProcessLog_TreatmentMasterId",
                table: "SurfaceTreatmentProcessLog",
                column: "TreatmentMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceVendorMovement_CompanyId",
                table: "SurfaceVendorMovement",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceVendorMovement_DispatchId",
                table: "SurfaceVendorMovement",
                column: "DispatchId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceVendorMovement_HeadOfficeId",
                table: "SurfaceVendorMovement",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceVendorMovement_PerformedByUserId",
                table: "SurfaceVendorMovement",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceVendorMovement_PlantId_RequestKey",
                table: "SurfaceVendorMovement",
                columns: new[] { "PlantId", "RequestKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceVendorMovement_SurfaceTreatmentItemId",
                table: "SurfaceVendorMovement",
                column: "SurfaceTreatmentItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SurfaceVendorMovement_UomId",
                table: "SurfaceVendorMovement",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPBatch_BarcodeId",
                table: "WIPBatch",
                column: "BarcodeId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPBatch_CompanyId",
                table: "WIPBatch",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPBatch_HeadOfficeId",
                table: "WIPBatch",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPBatch_PlantId_WIPBatchNo",
                table: "WIPBatch",
                columns: new[] { "PlantId", "WIPBatchNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WIPBatch_ProcessId",
                table: "WIPBatch",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPBatch_ProductionBatchId",
                table: "WIPBatch",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPBatch_ProductionOperationId",
                table: "WIPBatch",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPBatch_ProductionOutputId",
                table: "WIPBatch",
                column: "ProductionOutputId",
                unique: true,
                filter: "[ProductionOutputId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WIPBatch_StatusId",
                table: "WIPBatch",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPBatch_UomId",
                table: "WIPBatch",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPBatch_WarehouseLocationId",
                table: "WIPBatch",
                column: "WarehouseLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_CompanyId",
                table: "WIPTransaction",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_FromLocationId",
                table: "WIPTransaction",
                column: "FromLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_FromProcessId",
                table: "WIPTransaction",
                column: "FromProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_HeadOfficeId",
                table: "WIPTransaction",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_PerformedByUserId",
                table: "WIPTransaction",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_PlantId_EventKey_LegNo",
                table: "WIPTransaction",
                columns: new[] { "PlantId", "EventKey", "LegNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_PlantId_TransactionNo",
                table: "WIPTransaction",
                columns: new[] { "PlantId", "TransactionNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_ProductionOperationId",
                table: "WIPTransaction",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_ProductionOutputId",
                table: "WIPTransaction",
                column: "ProductionOutputId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_ProductionRejectionId",
                table: "WIPTransaction",
                column: "ProductionRejectionId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_ReasonCodeId",
                table: "WIPTransaction",
                column: "ReasonCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_RelatedWIPBatchId",
                table: "WIPTransaction",
                column: "RelatedWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_ReversalOfTransactionId",
                table: "WIPTransaction",
                column: "ReversalOfTransactionId",
                unique: true,
                filter: "[ReversalOfTransactionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_ToLocationId",
                table: "WIPTransaction",
                column: "ToLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_ToProcessId",
                table: "WIPTransaction",
                column: "ToProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_UomId",
                table: "WIPTransaction",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_WIPBatchId",
                table: "WIPTransaction",
                column: "WIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_WIPTransferId",
                table: "WIPTransaction",
                column: "WIPTransferId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransaction_WIPTransferReceiptId",
                table: "WIPTransaction",
                column: "WIPTransferReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_CompanyId",
                table: "WIPTransfer",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_FromLocationId",
                table: "WIPTransfer",
                column: "FromLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_FromProductionOperationId",
                table: "WIPTransfer",
                column: "FromProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_HeadOfficeId",
                table: "WIPTransfer",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_PlantId_RequestKey",
                table: "WIPTransfer",
                columns: new[] { "PlantId", "RequestKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_PlantId_TransferNo",
                table: "WIPTransfer",
                columns: new[] { "PlantId", "TransferNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_ReasonCodeId",
                table: "WIPTransfer",
                column: "ReasonCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_SourceWIPBatchId",
                table: "WIPTransfer",
                column: "SourceWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_StatusId",
                table: "WIPTransfer",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_ToLocationId",
                table: "WIPTransfer",
                column: "ToLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_ToProductionOperationId",
                table: "WIPTransfer",
                column: "ToProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_TransferredByUserId",
                table: "WIPTransfer",
                column: "TransferredByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransfer_UomId",
                table: "WIPTransfer",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransferReceipt_CompanyId",
                table: "WIPTransferReceipt",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransferReceipt_DestinationWIPBatchId",
                table: "WIPTransferReceipt",
                column: "DestinationWIPBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransferReceipt_HeadOfficeId",
                table: "WIPTransferReceipt",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransferReceipt_PlantId_ReceiptNo",
                table: "WIPTransferReceipt",
                columns: new[] { "PlantId", "ReceiptNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransferReceipt_PlantId_RequestKey",
                table: "WIPTransferReceipt",
                columns: new[] { "PlantId", "RequestKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransferReceipt_ReasonCodeId",
                table: "WIPTransferReceipt",
                column: "ReasonCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransferReceipt_ReceivedByUserId",
                table: "WIPTransferReceipt",
                column: "ReceivedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransferReceipt_ReversalOfReceiptId",
                table: "WIPTransferReceipt",
                column: "ReversalOfReceiptId",
                unique: true,
                filter: "[ReversalOfReceiptId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransferReceipt_UomId",
                table: "WIPTransferReceipt",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_WIPTransferReceipt_WIPTransferId",
                table: "WIPTransferReceipt",
                column: "WIPTransferId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AgeingBatchItem");

            migrationBuilder.DropTable(
                name: "AgeingTemperatureLog");

            migrationBuilder.DropTable(
                name: "BatchGenealogy");

            migrationBuilder.DropTable(
                name: "BundleItem");

            migrationBuilder.DropTable(
                name: "BundleTareWeight");

            migrationBuilder.DropTable(
                name: "CastingChemicalComposition");

            migrationBuilder.DropTable(
                name: "CastingRejection");

            migrationBuilder.DropTable(
                name: "FinishedGoodsTransaction");

            migrationBuilder.DropTable(
                name: "HomogenizationBatchItem");

            migrationBuilder.DropTable(
                name: "HomogenizationTemperatureLog");

            migrationBuilder.DropTable(
                name: "MeltingChemicalComposition");

            migrationBuilder.DropTable(
                name: "MeltingObservation");

            migrationBuilder.DropTable(
                name: "MeltingOutput");

            migrationBuilder.DropTable(
                name: "MeltingProcessLog");

            migrationBuilder.DropTable(
                name: "MeltingRawMaterial");

            migrationBuilder.DropTable(
                name: "PackingMaterialUsage");

            migrationBuilder.DropTable(
                name: "PackingSpecificationMaterial");

            migrationBuilder.DropTable(
                name: "PackingTypeMaterial");

            migrationBuilder.DropTable(
                name: "PackingVerification");

            migrationBuilder.DropTable(
                name: "ProductionBatchRawMaterial");

            migrationBuilder.DropTable(
                name: "QualityMeasurement");

            migrationBuilder.DropTable(
                name: "ReworkResult");

            migrationBuilder.DropTable(
                name: "SurfaceTreatmentProcessLog");

            migrationBuilder.DropTable(
                name: "SurfaceVendorMovement");

            migrationBuilder.DropTable(
                name: "WIPTransaction");

            migrationBuilder.DropTable(
                name: "AgeingPlanItem");

            migrationBuilder.DropTable(
                name: "AgeingBatch");

            migrationBuilder.DropTable(
                name: "FinishedGoodsReceiptItem");

            migrationBuilder.DropTable(
                name: "HomogenizationBatch");

            migrationBuilder.DropTable(
                name: "CastingBatch");

            migrationBuilder.DropTable(
                name: "MeltingBatch");

            migrationBuilder.DropTable(
                name: "ScrapRecovery");

            migrationBuilder.DropTable(
                name: "QualityInspectionResult");

            migrationBuilder.DropTable(
                name: "ReworkOrder");

            migrationBuilder.DropTable(
                name: "SurfaceTreatmentItem");

            migrationBuilder.DropTable(
                name: "WIPTransferReceipt");

            migrationBuilder.DropTable(
                name: "AgeingPlan");

            migrationBuilder.DropTable(
                name: "Bundle");

            migrationBuilder.DropTable(
                name: "FinishedGoodsReceipt");

            migrationBuilder.DropTable(
                name: "BilletCastMaster");

            migrationBuilder.DropTable(
                name: "QualityInspectionSample");

            migrationBuilder.DropTable(
                name: "QualityPlanCheckpointParameter");

            migrationBuilder.DropTable(
                name: "NonConformance");

            migrationBuilder.DropTable(
                name: "SurfaceTreatmentOrder");

            migrationBuilder.DropTable(
                name: "WIPTransfer");

            migrationBuilder.DropTable(
                name: "PackingOrderItem");

            migrationBuilder.DropTable(
                name: "QualityParameterMaster");

            migrationBuilder.DropTable(
                name: "QualityPlanCheckpoint");

            migrationBuilder.DropTable(
                name: "PackingOrder");

            migrationBuilder.DropTable(
                name: "PackingSpecification");

            migrationBuilder.DropTable(
                name: "QualityRelease");

            migrationBuilder.DropTable(
                name: "QualityPlan");

            migrationBuilder.DropTable(
                name: "WIPBatch");

            migrationBuilder.DropTable(
                name: "BarcodeLabel");
        }
    }
}
