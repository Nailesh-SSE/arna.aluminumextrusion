using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddQualityCheckInwardReturnAndNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DieId",
                table: "GoodsReceiptItem",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "TechnicalFeasibilityReviewId",
                table: "DieTrial",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "AttachmentData",
                table: "DieTrial",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReasonCodeId",
                table: "DieTrial",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsQaVerified",
                table: "DieMaster",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "DieMaster",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestedCorrection",
                table: "DieBluePrints",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AppNotification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: true),
                    RecipientUserId = table.Column<int>(type: "int", nullable: true),
                    TargetRoleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    NotificationType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "INFO"),
                    ReferenceEntity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReferenceId = table.Column<int>(type: "int", nullable: true),
                    ActionUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ReadOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TriggeredByUserId = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppNotification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppNotification_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppNotification_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppNotification_RecipientUser",
                        column: x => x.RecipientUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityCheck",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    CheckNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CheckType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    GoodsReceiptId = table.Column<int>(type: "int", nullable: true),
                    DiePreparationId = table.Column<int>(type: "int", nullable: true),
                    InspectorUserId = table.Column<int>(type: "int", nullable: true),
                    CheckDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    IsConditionalApproval = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CertificateNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AttachmentData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityCheck", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityCheck_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityCheck_DiePreparation",
                        column: x => x.DiePreparationId,
                        principalTable: "DiePreparation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityCheck_GoodsReceipt",
                        column: x => x.GoodsReceiptId,
                        principalTable: "GoodsReceipt",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityCheck_InspectorUser",
                        column: x => x.InspectorUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityCheck_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityCheck_StatusMaster",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InwardReturn",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    ReturnNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReturnType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    QualityCheckId = table.Column<int>(type: "int", nullable: true),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DispatchedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VehicleNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    GatePassNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ApprovedByUserId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InwardReturn", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InwardReturn_ApprovedByUser",
                        column: x => x.ApprovedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InwardReturn_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InwardReturn_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InwardReturn_QualityCheck",
                        column: x => x.QualityCheckId,
                        principalTable: "QualityCheck",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InwardReturn_StatusMaster",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InwardReturn_Supplier",
                        column: x => x.SupplierId,
                        principalTable: "Supplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityCheckItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QualityCheckId = table.Column<int>(type: "int", nullable: false),
                    LineNo = table.Column<int>(type: "int", nullable: false),
                    GoodsReceiptItemId = table.Column<int>(type: "int", nullable: true),
                    RawMaterialLotId = table.Column<int>(type: "int", nullable: true),
                    SampledQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false, defaultValue: 0m),
                    AcceptedQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false, defaultValue: 0m),
                    RejectedQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false, defaultValue: 0m),
                    AcceptedWeightKg = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    RejectedWeightKg = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    ReasonCodeId = table.Column<int>(type: "int", nullable: true),
                    Disposition = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "PENDING"),
                    IsReleasedToStock = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityCheckItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityCheckItem_GoodsReceiptItem",
                        column: x => x.GoodsReceiptItemId,
                        principalTable: "GoodsReceiptItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityCheckItem_QualityCheck",
                        column: x => x.QualityCheckId,
                        principalTable: "QualityCheck",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityCheckItem_RawMaterialLot",
                        column: x => x.RawMaterialLotId,
                        principalTable: "RawMaterialLot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityCheckItem_ReasonCode",
                        column: x => x.ReasonCodeId,
                        principalTable: "ReasonCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualityCheckItem_StatusMaster",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InwardReturnItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InwardReturnId = table.Column<int>(type: "int", nullable: false),
                    LineNo = table.Column<int>(type: "int", nullable: false),
                    QualityCheckItemId = table.Column<int>(type: "int", nullable: true),
                    RawMaterialLotId = table.Column<int>(type: "int", nullable: true),
                    ReturnQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    ReturnWeightKg = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    ReasonCodeId = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InwardReturnItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InwardReturnItem_InwardReturn",
                        column: x => x.InwardReturnId,
                        principalTable: "InwardReturn",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InwardReturnItem_QualityCheckItem",
                        column: x => x.QualityCheckItemId,
                        principalTable: "QualityCheckItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InwardReturnItem_RawMaterialLot",
                        column: x => x.RawMaterialLotId,
                        principalTable: "RawMaterialLot",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InwardReturnItem_ReasonCode",
                        column: x => x.ReasonCodeId,
                        principalTable: "ReasonCode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QualityCheckParameter",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QualityCheckItemId = table.Column<int>(type: "int", nullable: false),
                    ParameterName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ExpectedSpec = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MeasuredValue = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsPassed = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityCheckParameter", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualityCheckParameter_QualityCheckItem",
                        column: x => x.QualityCheckItemId,
                        principalTable: "QualityCheckItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptItem_DieId",
                table: "GoodsReceiptItem",
                column: "DieId");

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_ReasonCodeId",
                table: "DieTrial",
                column: "ReasonCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_DieMaster_SupplierId",
                table: "DieMaster",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_AppNotification_CompanyId",
                table: "AppNotification",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AppNotification_PlantId",
                table: "AppNotification",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppNotification_User_Read",
                table: "AppNotification",
                columns: new[] { "RecipientUserId", "CompanyId", "IsRead" },
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_InwardReturn_ApprovedByUserId",
                table: "InwardReturn",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_InwardReturn_PlantId",
                table: "InwardReturn",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_InwardReturn_QualityCheckId",
                table: "InwardReturn",
                column: "QualityCheckId");

            migrationBuilder.CreateIndex(
                name: "IX_InwardReturn_StatusId",
                table: "InwardReturn",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_InwardReturn_SupplierId",
                table: "InwardReturn",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "UQ_InwardReturn_Company_ReturnNo",
                table: "InwardReturn",
                columns: new[] { "CompanyId", "ReturnNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_InwardReturnItem_QualityCheckItemId",
                table: "InwardReturnItem",
                column: "QualityCheckItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InwardReturnItem_RawMaterialLotId",
                table: "InwardReturnItem",
                column: "RawMaterialLotId");

            migrationBuilder.CreateIndex(
                name: "IX_InwardReturnItem_ReasonCodeId",
                table: "InwardReturnItem",
                column: "ReasonCodeId");

            migrationBuilder.CreateIndex(
                name: "UQ_InwardReturnItem_ReturnId_LineNo",
                table: "InwardReturnItem",
                columns: new[] { "InwardReturnId", "LineNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheck_DiePreparationId",
                table: "QualityCheck",
                column: "DiePreparationId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheck_GoodsReceiptId",
                table: "QualityCheck",
                column: "GoodsReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheck_InspectorUserId",
                table: "QualityCheck",
                column: "InspectorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheck_PlantId",
                table: "QualityCheck",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheck_Scope_Status",
                table: "QualityCheck",
                columns: new[] { "CompanyId", "PlantId", "StatusId", "CheckType" },
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheck_StatusId",
                table: "QualityCheck",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "UQ_QualityCheck_Company_CheckNo",
                table: "QualityCheck",
                columns: new[] { "CompanyId", "CheckNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheckItem_GoodsReceiptItemId",
                table: "QualityCheckItem",
                column: "GoodsReceiptItemId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheckItem_RawMaterialLotId",
                table: "QualityCheckItem",
                column: "RawMaterialLotId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheckItem_ReasonCodeId",
                table: "QualityCheckItem",
                column: "ReasonCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheckItem_StatusId",
                table: "QualityCheckItem",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "UQ_QualityCheckItem_CheckId_LineNo",
                table: "QualityCheckItem",
                columns: new[] { "QualityCheckId", "LineNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheckParameter_QualityCheckItemId",
                table: "QualityCheckParameter",
                column: "QualityCheckItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_DieMaster_Supplier",
                table: "DieMaster",
                column: "SupplierId",
                principalTable: "Supplier",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DieTrial_ReasonCode",
                table: "DieTrial",
                column: "ReasonCodeId",
                principalTable: "ReasonCode",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceiptItem_DieMaster",
                table: "GoodsReceiptItem",
                column: "DieId",
                principalTable: "DieMaster",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DieMaster_Supplier",
                table: "DieMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_DieTrial_ReasonCode",
                table: "DieTrial");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceiptItem_DieMaster",
                table: "GoodsReceiptItem");

            migrationBuilder.DropTable(
                name: "AppNotification");

            migrationBuilder.DropTable(
                name: "InwardReturnItem");

            migrationBuilder.DropTable(
                name: "QualityCheckParameter");

            migrationBuilder.DropTable(
                name: "InwardReturn");

            migrationBuilder.DropTable(
                name: "QualityCheckItem");

            migrationBuilder.DropTable(
                name: "QualityCheck");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceiptItem_DieId",
                table: "GoodsReceiptItem");

            migrationBuilder.DropIndex(
                name: "IX_DieTrial_ReasonCodeId",
                table: "DieTrial");

            migrationBuilder.DropIndex(
                name: "IX_DieMaster_SupplierId",
                table: "DieMaster");

            migrationBuilder.DropColumn(
                name: "DieId",
                table: "GoodsReceiptItem");

            migrationBuilder.DropColumn(
                name: "AttachmentData",
                table: "DieTrial");

            migrationBuilder.DropColumn(
                name: "ReasonCodeId",
                table: "DieTrial");

            migrationBuilder.DropColumn(
                name: "IsQaVerified",
                table: "DieMaster");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "DieMaster");

            migrationBuilder.DropColumn(
                name: "RequestedCorrection",
                table: "DieBluePrints");

            migrationBuilder.AlterColumn<int>(
                name: "TechnicalFeasibilityReviewId",
                table: "DieTrial",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
