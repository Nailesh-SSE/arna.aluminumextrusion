using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddModule07ProductionExecution : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BilletHeatingCharge",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ChargeNo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ProductionOrderId = table.Column<int>(type: "int", nullable: false),
                    MaterialIssueId = table.Column<int>(type: "int", nullable: false),
                    FurnaceMachineId = table.Column<int>(type: "int", nullable: false),
                    SupervisorUserId = table.Column<int>(type: "int", nullable: true),
                    OperatorUserId = table.Column<int>(type: "int", nullable: false),
                    TargetTemperature = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    ActualTemperature = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    TargetSoakTimeMinutes = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    ActualSoakTimeMinutes = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChargeWeight = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    ChargeWeightUomId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BilletHeatingCharge", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BilletHeatingCharge_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingCharge_FurnaceMachine",
                        column: x => x.FurnaceMachineId,
                        principalTable: "Machine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingCharge_MaterialIssue",
                        column: x => x.MaterialIssueId,
                        principalTable: "MaterialIssue",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingCharge_OperatorUser",
                        column: x => x.OperatorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingCharge_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingCharge_ProductionOrder",
                        column: x => x.ProductionOrderId,
                        principalTable: "ProductionOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingCharge_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingCharge_SupervisorUser",
                        column: x => x.SupervisorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingCharge_Uom",
                        column: x => x.ChargeWeightUomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobCard",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionOrderId = table.Column<int>(type: "int", nullable: false),
                    JobCardNo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    AssignedUserId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_JobCard", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobCard_AssignedUser",
                        column: x => x.AssignedUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobCard_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobCard_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobCard_ProductionOrder",
                        column: x => x.ProductionOrderId,
                        principalTable: "ProductionOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobCard_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionBatch",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionOrderItemId = table.Column<int>(type: "int", nullable: false),
                    BatchNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProfileId = table.Column<int>(type: "int", nullable: true),
                    AlloyId = table.Column<int>(type: "int", nullable: true),
                    TargetTemperId = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    RequiredLengthMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionBatch", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionBatch_Alloy",
                        column: x => x.AlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatch_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatch_Item",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatch_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatch_ProductionOrderItem",
                        column: x => x.ProductionOrderItemId,
                        principalTable: "ProductionOrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatch_Profile",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatch_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatch_Temper",
                        column: x => x.TargetTemperId,
                        principalTable: "Temper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionBatch_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionOperation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionOrderItemId = table.Column<int>(type: "int", nullable: false),
                    ProcessRouteStepId = table.Column<int>(type: "int", nullable: false),
                    SequenceNo = table.Column<int>(type: "int", nullable: false),
                    ProcessId = table.Column<int>(type: "int", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    PlannedStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PlannedEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionOperation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionOperation_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOperation_Machine",
                        column: x => x.MachineId,
                        principalTable: "Machine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOperation_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOperation_Process",
                        column: x => x.ProcessId,
                        principalTable: "ProcessMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOperation_ProcessRouteStep",
                        column: x => x.ProcessRouteStepId,
                        principalTable: "ProcessRouteStep",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOperation_ProductionOrderItem",
                        column: x => x.ProductionOrderItemId,
                        principalTable: "ProductionOrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOperation_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BilletHeatingChargeItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BilletHeatingChargeId = table.Column<int>(type: "int", nullable: false),
                    MaterialIssueItemId = table.Column<int>(type: "int", nullable: false),
                    RawMaterialLotId = table.Column<int>(type: "int", nullable: false),
                    AllocatedQuantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    AllocatedUomId = table.Column<int>(type: "int", nullable: false),
                    HeatedQuantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    HeatedUomId = table.Column<int>(type: "int", nullable: false),
                    NoOfBillets = table.Column<int>(type: "int", nullable: false),
                    BilletDiameter = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    BilletLength = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BilletHeatingChargeItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BilletHeatingChargeItem_AllocatedUom",
                        column: x => x.AllocatedUomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingChargeItem_Charge",
                        column: x => x.BilletHeatingChargeId,
                        principalTable: "BilletHeatingCharge",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingChargeItem_HeatedUom",
                        column: x => x.HeatedUomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingChargeItem_MaterialIssueItem",
                        column: x => x.MaterialIssueItemId,
                        principalTable: "MaterialIssueItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilletHeatingChargeItem_RawMaterialLot",
                        column: x => x.RawMaterialLotId,
                        principalTable: "RawMaterialLot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CuttingLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    OperatorEmployeeId = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequiredLengthMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuttingLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CuttingLog_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuttingLog_Machine",
                        column: x => x.MachineId,
                        principalTable: "Machine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuttingLog_Operation",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuttingLog_OperatorEmployee",
                        column: x => x.OperatorEmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuttingLog_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExtrusionRun",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    RunNo = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PressMachineId = table.Column<int>(type: "int", nullable: false),
                    DieId = table.Column<int>(type: "int", nullable: false),
                    OperatorUserId = table.Column<int>(type: "int", nullable: true),
                    SupervisorUserId = table.Column<int>(type: "int", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    PressBilletDiameter = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    BilletLengthMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    PressExitTemperature = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtrusionRun", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExtrusionRun_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRun_Die",
                        column: x => x.DieId,
                        principalTable: "DieMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRun_Operation",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRun_OperatorUser",
                        column: x => x.OperatorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRun_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRun_PressMachine",
                        column: x => x.PressMachineId,
                        principalTable: "Machine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRun_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRun_SupervisorUser",
                        column: x => x.SupervisorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JobCardOperation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobCardId = table.Column<int>(type: "int", nullable: false),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_JobCardOperation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobCardOperation_JobCard",
                        column: x => x.JobCardId,
                        principalTable: "JobCard",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobCardOperation_Operation",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobCardOperation_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionOperationOperator",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionOperationOperator", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionOperationOperator_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOperationOperator_Operation",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOperationOperator_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOperationOperator_User",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionOutput",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: false),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    OutputDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WarehouseLocationId = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_ProductionOutput", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionOutput_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOutput_Operation",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOutput_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOutput_ProductionBatch",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOutput_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOutput_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionOutput_WarehouseLocation",
                        column: x => x.WarehouseLocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductionRejection",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: true),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    ReasonCodeId = table.Column<int>(type: "int", nullable: false),
                    RejectedQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    RejectedWeight = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    RejectionDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductionRejection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductionRejection_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionRejection_Operation",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionRejection_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionRejection_ProductionBatch",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionRejection_ReasonCode",
                        column: x => x.ReasonCodeId,
                        principalTable: "ReasonCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductionRejection_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CuttingLogItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    CuttingLogId = table.Column<int>(type: "int", nullable: false),
                    ProductionBatchId = table.Column<int>(type: "int", nullable: false),
                    InputWeight = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    OutputLengthMm = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    OutputWeight = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    NoOfPieces = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_CuttingLogItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CuttingLogItem_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuttingLogItem_CuttingLog",
                        column: x => x.CuttingLogId,
                        principalTable: "CuttingLog",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuttingLogItem_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CuttingLogItem_ProductionBatch",
                        column: x => x.ProductionBatchId,
                        principalTable: "ProductionBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CoolingLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    ExtrusionRunId = table.Column<int>(type: "int", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: true),
                    OperatorUserId = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CoolingMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    InputTemperature = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    OutputTemperature = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    CoolingMedium = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TargetCoolingExitTemperature = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    TargetCoolingRate = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    ActualCoolingRate = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    FlowRate = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoolingLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CoolingLog_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoolingLog_ExtrusionRun",
                        column: x => x.ExtrusionRunId,
                        principalTable: "ExtrusionRun",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoolingLog_Machine",
                        column: x => x.MachineId,
                        principalTable: "Machine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoolingLog_Operation",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoolingLog_OperatorUser",
                        column: x => x.OperatorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CoolingLog_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExtrusionRunItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExtrusionRunId = table.Column<int>(type: "int", nullable: false),
                    BilletHeatingChargeItemId = table.Column<int>(type: "int", nullable: false),
                    SequenceNo = table.Column<int>(type: "int", nullable: false),
                    InputWeight = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    OutputWeight = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    ButtScrapWeight = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtrusionRunItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExtrusionRunItem_ChargeItem",
                        column: x => x.BilletHeatingChargeItemId,
                        principalTable: "BilletHeatingChargeItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRunItem_ExtrusionRun",
                        column: x => x.ExtrusionRunId,
                        principalTable: "ExtrusionRun",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRunItem_Status",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExtrusionRunParameter",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ExtrusionRunId = table.Column<int>(type: "int", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    ParameterCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TargetValue = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    ActualValue = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    RecordedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RecordedByUserId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtrusionRunParameter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExtrusionRunParameter_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRunParameter_ExtrusionRun",
                        column: x => x.ExtrusionRunId,
                        principalTable: "ExtrusionRun",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRunParameter_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRunParameter_RecordedByUser",
                        column: x => x.RecordedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtrusionRunParameter_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StretchingLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ExtrusionRunId = table.Column<int>(type: "int", nullable: false),
                    MachineId = table.Column<int>(type: "int", nullable: false),
                    ProductionOperationId = table.Column<int>(type: "int", nullable: false),
                    OperatorUserId = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InputLengthMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    OutputLengthMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    StretchPercent = table.Column<decimal>(type: "decimal(9,4)", nullable: true),
                    InputWeight = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    OutputWeight = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StretchingLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StretchingLog_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StretchingLog_ExtrusionRun",
                        column: x => x.ExtrusionRunId,
                        principalTable: "ExtrusionRun",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StretchingLog_Machine",
                        column: x => x.MachineId,
                        principalTable: "Machine",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StretchingLog_Operation",
                        column: x => x.ProductionOperationId,
                        principalTable: "ProductionOperation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StretchingLog_OperatorEmployee",
                        column: x => x.OperatorUserId,
                        principalTable: "Employee",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StretchingLog_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_ChargeWeightUomId",
                table: "BilletHeatingCharge",
                column: "ChargeWeightUomId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_FurnaceMachineId",
                table: "BilletHeatingCharge",
                column: "FurnaceMachineId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_MaterialIssueId",
                table: "BilletHeatingCharge",
                column: "MaterialIssueId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_OperatorUserId",
                table: "BilletHeatingCharge",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_PlantId",
                table: "BilletHeatingCharge",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_ProductionOrderId",
                table: "BilletHeatingCharge",
                column: "ProductionOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_StatusId",
                table: "BilletHeatingCharge",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_SupervisorUserId",
                table: "BilletHeatingCharge",
                column: "SupervisorUserId");

            migrationBuilder.CreateIndex(
                name: "UQ_BilletHeatingCharge_Company_Plant_ChargeNo",
                table: "BilletHeatingCharge",
                columns: new[] { "CompanyId", "PlantId", "ChargeNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingChargeItem_AllocatedUomId",
                table: "BilletHeatingChargeItem",
                column: "AllocatedUomId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingChargeItem_HeatedUomId",
                table: "BilletHeatingChargeItem",
                column: "HeatedUomId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingChargeItem_MaterialIssueItemId",
                table: "BilletHeatingChargeItem",
                column: "MaterialIssueItemId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingChargeItem_RawMaterialLotId",
                table: "BilletHeatingChargeItem",
                column: "RawMaterialLotId");

            migrationBuilder.CreateIndex(
                name: "UQ_BilletHeatingChargeItem_Charge_IssueItem",
                table: "BilletHeatingChargeItem",
                columns: new[] { "BilletHeatingChargeId", "MaterialIssueItemId" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_CompanyId",
                table: "CoolingLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_ExtrusionRunId",
                table: "CoolingLog",
                column: "ExtrusionRunId");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_MachineId",
                table: "CoolingLog",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_OperatorUserId",
                table: "CoolingLog",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_PlantId",
                table: "CoolingLog",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_ProductionOperationId",
                table: "CoolingLog",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_CompanyId",
                table: "CuttingLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_MachineId",
                table: "CuttingLog",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_OperatorEmployeeId",
                table: "CuttingLog",
                column: "OperatorEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_PlantId",
                table: "CuttingLog",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_ProductionOperationId",
                table: "CuttingLog",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLogItem_CompanyId",
                table: "CuttingLogItem",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLogItem_CuttingLogId",
                table: "CuttingLogItem",
                column: "CuttingLogId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLogItem_PlantId",
                table: "CuttingLogItem",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLogItem_ProductionBatchId",
                table: "CuttingLogItem",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_DieId",
                table: "ExtrusionRun",
                column: "DieId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_OperatorUserId",
                table: "ExtrusionRun",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_PlantId",
                table: "ExtrusionRun",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_PressMachineId",
                table: "ExtrusionRun",
                column: "PressMachineId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_ProductionOperationId",
                table: "ExtrusionRun",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_StatusId",
                table: "ExtrusionRun",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_SupervisorUserId",
                table: "ExtrusionRun",
                column: "SupervisorUserId");

            migrationBuilder.CreateIndex(
                name: "UQ_ExtrusionRun_Company_RunNo",
                table: "ExtrusionRun",
                columns: new[] { "CompanyId", "RunNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRunItem_BilletHeatingChargeItemId",
                table: "ExtrusionRunItem",
                column: "BilletHeatingChargeItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRunItem_StatusId",
                table: "ExtrusionRunItem",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "UQ_ExtrusionRunItem_RunId_SequenceNo",
                table: "ExtrusionRunItem",
                columns: new[] { "ExtrusionRunId", "SequenceNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRunParameter_CompanyId",
                table: "ExtrusionRunParameter",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRunParameter_ExtrusionRunId",
                table: "ExtrusionRunParameter",
                column: "ExtrusionRunId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRunParameter_PlantId",
                table: "ExtrusionRunParameter",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRunParameter_RecordedByUserId",
                table: "ExtrusionRunParameter",
                column: "RecordedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRunParameter_UomId",
                table: "ExtrusionRunParameter",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCard_AssignedUserId",
                table: "JobCard",
                column: "AssignedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCard_PlantId",
                table: "JobCard",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCard_ProductionOrderId",
                table: "JobCard",
                column: "ProductionOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCard_StatusId",
                table: "JobCard",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "UQ_JobCard_Company_JobCardNo",
                table: "JobCard",
                columns: new[] { "CompanyId", "JobCardNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_JobCardOperation_ProductionOperationId",
                table: "JobCardOperation",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCardOperation_StatusId",
                table: "JobCardOperation",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "UQ_JobCardOperation_JobCardId_OperationId",
                table: "JobCardOperation",
                columns: new[] { "JobCardId", "ProductionOperationId" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatch_AlloyId",
                table: "ProductionBatch",
                column: "AlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatch_ItemId",
                table: "ProductionBatch",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatch_PlantId",
                table: "ProductionBatch",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatch_ProductionOrderItemId",
                table: "ProductionBatch",
                column: "ProductionOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatch_ProfileId",
                table: "ProductionBatch",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatch_StatusId",
                table: "ProductionBatch",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatch_TargetTemperId",
                table: "ProductionBatch",
                column: "TargetTemperId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatch_UomId",
                table: "ProductionBatch",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "UQ_ProductionBatch_Company_Plant_BatchNo",
                table: "ProductionBatch",
                columns: new[] { "CompanyId", "PlantId", "BatchNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_CompanyId",
                table: "ProductionOperation",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_MachineId",
                table: "ProductionOperation",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_PlantId",
                table: "ProductionOperation",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_ProcessId",
                table: "ProductionOperation",
                column: "ProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_ProcessRouteStepId",
                table: "ProductionOperation",
                column: "ProcessRouteStepId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_ProductionOrderItemId",
                table: "ProductionOperation",
                column: "ProductionOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_StatusId",
                table: "ProductionOperation",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperationOperator_CompanyId",
                table: "ProductionOperationOperator",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperationOperator_PlantId",
                table: "ProductionOperationOperator",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperationOperator_ProductionOperationId",
                table: "ProductionOperationOperator",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperationOperator_UserId",
                table: "ProductionOperationOperator",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_CompanyId",
                table: "ProductionOutput",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_PlantId",
                table: "ProductionOutput",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_ProductionBatchId",
                table: "ProductionOutput",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_ProductionOperationId",
                table: "ProductionOutput",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_StatusId",
                table: "ProductionOutput",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_UomId",
                table: "ProductionOutput",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_WarehouseLocationId",
                table: "ProductionOutput",
                column: "WarehouseLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_CompanyId",
                table: "ProductionRejection",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_PlantId",
                table: "ProductionRejection",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_ProductionBatchId",
                table: "ProductionRejection",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_ProductionOperationId",
                table: "ProductionRejection",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_ReasonCodeId",
                table: "ProductionRejection",
                column: "ReasonCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_UomId",
                table: "ProductionRejection",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_CompanyId",
                table: "StretchingLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_ExtrusionRunId",
                table: "StretchingLog",
                column: "ExtrusionRunId");

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_MachineId",
                table: "StretchingLog",
                column: "MachineId");

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_OperatorUserId",
                table: "StretchingLog",
                column: "OperatorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_PlantId",
                table: "StretchingLog",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_ProductionOperationId",
                table: "StretchingLog",
                column: "ProductionOperationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CoolingLog");

            migrationBuilder.DropTable(
                name: "CuttingLogItem");

            migrationBuilder.DropTable(
                name: "ExtrusionRunItem");

            migrationBuilder.DropTable(
                name: "ExtrusionRunParameter");

            migrationBuilder.DropTable(
                name: "JobCardOperation");

            migrationBuilder.DropTable(
                name: "ProductionOperationOperator");

            migrationBuilder.DropTable(
                name: "ProductionOutput");

            migrationBuilder.DropTable(
                name: "ProductionRejection");

            migrationBuilder.DropTable(
                name: "StretchingLog");

            migrationBuilder.DropTable(
                name: "CuttingLog");

            migrationBuilder.DropTable(
                name: "BilletHeatingChargeItem");

            migrationBuilder.DropTable(
                name: "JobCard");

            migrationBuilder.DropTable(
                name: "ProductionBatch");

            migrationBuilder.DropTable(
                name: "ExtrusionRun");

            migrationBuilder.DropTable(
                name: "BilletHeatingCharge");

            migrationBuilder.DropTable(
                name: "ProductionOperation");
        }
    }
}
