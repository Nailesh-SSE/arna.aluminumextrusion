using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddModule03And04Tables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BillOfMaterial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    BOMCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BOMName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ParentItemId = table.Column<int>(type: "int", nullable: false),
                    ProfileId = table.Column<int>(type: "int", nullable: true),
                    VersionNo = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    BaseQuantity = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    BaseUomId = table.Column<int>(type: "int", nullable: false),
                    ProcessRouteId = table.Column<int>(type: "int", nullable: true),
                    EffectiveFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EffectiveTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillOfMaterial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BillOfMaterial_BaseUom",
                        column: x => x.BaseUomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterial_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterial_ParentItem",
                        column: x => x.ParentItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterial_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterial_ProcessRouteMaster",
                        column: x => x.ProcessRouteId,
                        principalTable: "ProcessRouteMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterial_ProfileMaster",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterial_StatusMaster",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Customer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    CustomerCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BusinessName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContactPersonName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PhoneNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GSTNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Customer_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BillOfMaterialItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BillOfMaterialId = table.Column<int>(type: "int", nullable: false),
                    LineNo = table.Column<int>(type: "int", nullable: false),
                    ComponentItemId = table.Column<int>(type: "int", nullable: false),
                    AlloyId = table.Column<int>(type: "int", nullable: true),
                    QuantityPerBase = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    ScrapPercent = table.Column<decimal>(type: "decimal(9,4)", nullable: false, defaultValue: 0m),
                    IssueStageProcessId = table.Column<int>(type: "int", nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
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
                    table.PrimaryKey("PK_BillOfMaterialItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BillOfMaterialItem_Alloy",
                        column: x => x.AlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterialItem_BillOfMaterial",
                        column: x => x.BillOfMaterialId,
                        principalTable: "BillOfMaterial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BillOfMaterialItem_ComponentItem",
                        column: x => x.ComponentItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterialItem_ProcessMaster",
                        column: x => x.IssueStageProcessId,
                        principalTable: "ProcessMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BillOfMaterialItem_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BOMDieAssignment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BillOfMaterialId = table.Column<int>(type: "int", nullable: false),
                    DieId = table.Column<int>(type: "int", nullable: false),
                    PriorityNo = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    EffectiveFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EffectiveTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BOMDieAssignment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BOMDieAssignment_BillOfMaterial",
                        column: x => x.BillOfMaterialId,
                        principalTable: "BillOfMaterial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BOMDieAssignment_DieMaster",
                        column: x => x.DieId,
                        principalTable: "DieMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CustomerDeliveryAddress",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    AddressType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    CountryCode = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false, defaultValue: "IN"),
                    Pincode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerDeliveryAddress", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerDeliveryAddress_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerDeliveryAddress_Customer",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerDeliveryAddress_State",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SalesOrder",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    OrderNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    ShipToAddressId = table.Column<int>(type: "int", nullable: false),
                    CustomerPONo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequiredDeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SalesOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesOrder_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesOrder_Customer",
                        column: x => x.CustomerId,
                        principalTable: "Customer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesOrder_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesOrder_ShipToAddress",
                        column: x => x.ShipToAddressId,
                        principalTable: "CustomerDeliveryAddress",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesOrder_StatusMaster",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SalesOrderItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalesOrderId = table.Column<int>(type: "int", nullable: false),
                    LineNo = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    ProfileId = table.Column<int>(type: "int", nullable: true),
                    AlloyId = table.Column<int>(type: "int", nullable: true),
                    TemperId = table.Column<int>(type: "int", nullable: true),
                    FinishMasterId = table.Column<int>(type: "int", nullable: true),
                    RequiredLengthMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    OrderQuantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    CustomerSpecification = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    DrawingRevision = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    DrawingDocumentPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesOrderItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalesOrderItem_Alloy",
                        column: x => x.AlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesOrderItem_FinishMaster",
                        column: x => x.FinishMasterId,
                        principalTable: "FinishMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesOrderItem_ItemMaster",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesOrderItem_ProfileMaster",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesOrderItem_SalesOrder",
                        column: x => x.SalesOrderId,
                        principalTable: "SalesOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SalesOrderItem_StatusMaster",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesOrderItem_Temper",
                        column: x => x.TemperId,
                        principalTable: "Temper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesOrderItem_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TechnicalFeasibilityReview",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    SalesOrderItemId = table.Column<int>(type: "int", nullable: false),
                    ReviewNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReviewedByEmployeeId = table.Column<int>(type: "int", nullable: false),
                    ReviewDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    TechnicalReport = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequiredAlloyId = table.Column<int>(type: "int", nullable: true),
                    RequiredTemperId = table.Column<int>(type: "int", nullable: true),
                    RequiredDieId = table.Column<int>(type: "int", nullable: true),
                    RequiredBOMId = table.Column<int>(type: "int", nullable: true),
                    RequiredProcessRouteId = table.Column<int>(type: "int", nullable: true),
                    RequiredFinishMasterId = table.Column<int>(type: "int", nullable: true),
                    NewCustomProfileRequired = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    NewCustomDieRequired = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Remarks = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ReportDocumentPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TechnicalFeasibilityReview", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TechnicalFeasibilityReview_Alloy",
                        column: x => x.RequiredAlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalFeasibilityReview_BOM",
                        column: x => x.RequiredBOMId,
                        principalTable: "BillOfMaterial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalFeasibilityReview_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalFeasibilityReview_DieMaster",
                        column: x => x.RequiredDieId,
                        principalTable: "DieMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalFeasibilityReview_Employee",
                        column: x => x.ReviewedByEmployeeId,
                        principalTable: "Employee",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalFeasibilityReview_FinishMaster",
                        column: x => x.RequiredFinishMasterId,
                        principalTable: "FinishMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalFeasibilityReview_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalFeasibilityReview_ProcessRouteMaster",
                        column: x => x.RequiredProcessRouteId,
                        principalTable: "ProcessRouteMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalFeasibilityReview_SalesOrderItem",
                        column: x => x.SalesOrderItemId,
                        principalTable: "SalesOrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalFeasibilityReview_StatusMaster",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TechnicalFeasibilityReview_Temper",
                        column: x => x.RequiredTemperId,
                        principalTable: "Temper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterial_BaseUomId",
                table: "BillOfMaterial",
                column: "BaseUomId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterial_ParentItemId",
                table: "BillOfMaterial",
                column: "ParentItemId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterial_ProcessRouteId",
                table: "BillOfMaterial",
                column: "ProcessRouteId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterial_ProfileId",
                table: "BillOfMaterial",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterial_StatusId",
                table: "BillOfMaterial",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "UQ_BillOfMaterial_Default",
                table: "BillOfMaterial",
                columns: new[] { "PlantId", "ParentItemId" },
                unique: true,
                filter: "[IsDefault] = 1 AND [IsActive] = 1 AND [IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "UQ_BillOfMaterial_Version",
                table: "BillOfMaterial",
                columns: new[] { "CompanyId", "BOMCode", "VersionNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterialItem_AlloyId",
                table: "BillOfMaterialItem",
                column: "AlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterialItem_ComponentItemId",
                table: "BillOfMaterialItem",
                column: "ComponentItemId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterialItem_IssueStageProcessId",
                table: "BillOfMaterialItem",
                column: "IssueStageProcessId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterialItem_UomId",
                table: "BillOfMaterialItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "UQ_BillOfMaterialItem_BillOfMaterialId_LineNo",
                table: "BillOfMaterialItem",
                columns: new[] { "BillOfMaterialId", "LineNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_BOMDieAssignment_DieId",
                table: "BOMDieAssignment",
                column: "DieId");

            migrationBuilder.CreateIndex(
                name: "UQ_BOMDieAssignment_BOM_Die",
                table: "BOMDieAssignment",
                columns: new[] { "BillOfMaterialId", "DieId" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "UQ_BOMDieAssignment_Default",
                table: "BOMDieAssignment",
                column: "BillOfMaterialId",
                unique: true,
                filter: "[IsDefault] = 1 AND [IsActive] = 1 AND [IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "UQ_Customer_Company_CustomerCode",
                table: "Customer",
                columns: new[] { "CompanyId", "CustomerCode" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerDeliveryAddress_CompanyId",
                table: "CustomerDeliveryAddress",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerDeliveryAddress_StateId",
                table: "CustomerDeliveryAddress",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "UQ_CustomerDeliveryAddress_Default",
                table: "CustomerDeliveryAddress",
                columns: new[] { "CustomerId", "AddressType" },
                unique: true,
                filter: "[IsDefault] = 1 AND [IsActive] = 1 AND [IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrder_CustomerId",
                table: "SalesOrder",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrder_PlantId",
                table: "SalesOrder",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrder_ShipToAddressId",
                table: "SalesOrder",
                column: "ShipToAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrder_StatusId",
                table: "SalesOrder",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "UQ_SalesOrder_Company_OrderNo",
                table: "SalesOrder",
                columns: new[] { "CompanyId", "OrderNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderItem_AlloyId",
                table: "SalesOrderItem",
                column: "AlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderItem_FinishMasterId",
                table: "SalesOrderItem",
                column: "FinishMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderItem_ItemId",
                table: "SalesOrderItem",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderItem_ProfileId",
                table: "SalesOrderItem",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderItem_StatusId",
                table: "SalesOrderItem",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderItem_TemperId",
                table: "SalesOrderItem",
                column: "TemperId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrderItem_UomId",
                table: "SalesOrderItem",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "UQ_SalesOrderItem_SalesOrderId_LineNo",
                table: "SalesOrderItem",
                columns: new[] { "SalesOrderId", "LineNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_PlantId",
                table: "TechnicalFeasibilityReview",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_RequiredAlloyId",
                table: "TechnicalFeasibilityReview",
                column: "RequiredAlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_RequiredBOMId",
                table: "TechnicalFeasibilityReview",
                column: "RequiredBOMId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_RequiredDieId",
                table: "TechnicalFeasibilityReview",
                column: "RequiredDieId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_RequiredFinishMasterId",
                table: "TechnicalFeasibilityReview",
                column: "RequiredFinishMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_RequiredProcessRouteId",
                table: "TechnicalFeasibilityReview",
                column: "RequiredProcessRouteId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_RequiredTemperId",
                table: "TechnicalFeasibilityReview",
                column: "RequiredTemperId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_ReviewedByEmployeeId",
                table: "TechnicalFeasibilityReview",
                column: "ReviewedByEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_SalesOrderItemId",
                table: "TechnicalFeasibilityReview",
                column: "SalesOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_StatusId",
                table: "TechnicalFeasibilityReview",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "UQ_TechnicalFeasibilityReview_Company_ReviewNo",
                table: "TechnicalFeasibilityReview",
                columns: new[] { "CompanyId", "ReviewNo" },
                unique: true,
                filter: "[IsDelete] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BillOfMaterialItem");

            migrationBuilder.DropTable(
                name: "BOMDieAssignment");

            migrationBuilder.DropTable(
                name: "TechnicalFeasibilityReview");

            migrationBuilder.DropTable(
                name: "BillOfMaterial");

            migrationBuilder.DropTable(
                name: "SalesOrderItem");

            migrationBuilder.DropTable(
                name: "SalesOrder");

            migrationBuilder.DropTable(
                name: "CustomerDeliveryAddress");

            migrationBuilder.DropTable(
                name: "Customer");
        }
    }
}
