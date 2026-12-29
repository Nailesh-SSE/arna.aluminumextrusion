using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddModule2ProductTechnicalMasters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alloy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    AlloyCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    AlloyName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StandardName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alloy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Alloy_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    CategoryImage = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    CategoryCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Category_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Category_ParentCategory",
                        column: x => x.ParentId,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FinishMaster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    FinishCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FinishName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FinishCategory = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinishMaster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinishMaster_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishMaster_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackingType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PackingTypeCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PackingTypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackingType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackingType_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Temper",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    TemperCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TemperName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TemperType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Temper", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Temper_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TreatmentMaster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    TreatmentCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TreatmentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TreatmentMaster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TreatmentMaster_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemMaster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    ItemCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    ItemType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsLotTracked = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemMaster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemMaster_Category",
                        column: x => x.CategoryId,
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemMaster_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemMaster_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FinishTreatmentMapping",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FinishMasterId = table.Column<int>(type: "int", nullable: false),
                    SequenceNo = table.Column<int>(type: "int", nullable: false),
                    TreatmentMasterId = table.Column<int>(type: "int", nullable: false),
                    StepDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinishTreatmentMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FinishTreatmentMapping_FinishMaster",
                        column: x => x.FinishMasterId,
                        principalTable: "FinishMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinishTreatmentMapping_TreatmentMaster",
                        column: x => x.TreatmentMasterId,
                        principalTable: "TreatmentMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ItemPlantMapping",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    IsManufactured = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsPurchased = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsStocked = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemPlantMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemPlantMapping_ItemMaster",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemPlantMapping_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackingMaterial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    StandardTareWeight = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    TareWeightUomId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackingMaterial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackingMaterial_ItemMaster",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PackingMaterial_Uom",
                        column: x => x.TareWeightUomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProfileMaster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    ProfileCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProfileName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DrawingNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AlloyId = table.Column<int>(type: "int", nullable: false),
                    TemperId = table.Column<int>(type: "int", nullable: true),
                    NominalWeightPerMeterKg = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    StandardLengthMm = table.Column<decimal>(type: "decimal(18,3)", nullable: true),
                    IsCustomProfile = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileMaster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileMaster_Alloy",
                        column: x => x.AlloyId,
                        principalTable: "Alloy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfileMaster_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfileMaster_ItemMaster",
                        column: x => x.ItemId,
                        principalTable: "ItemMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfileMaster_Temper",
                        column: x => x.TemperId,
                        principalTable: "Temper",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DieMaster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    DieCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DieName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ProfileId = table.Column<int>(type: "int", nullable: false),
                    DieType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CavityCount = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    IsCustomDie = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DieMaster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DieMaster_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieMaster_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieMaster_ProfileMaster",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieMaster_StatusMaster",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieMaster_WarehouseLocation",
                        column: x => x.LocationId,
                        principalTable: "WarehouseLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProfileDimension",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfileId = table.Column<int>(type: "int", nullable: false),
                    DimensionCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DimensionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NominalValue = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    UomId = table.Column<int>(type: "int", nullable: false),
                    InspectionOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    IsCritical = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileDimension", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileDimension_ProfileMaster",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfileDimension_Uom",
                        column: x => x.UomId,
                        principalTable: "Uom",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProfilePlantMapping",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfileId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    DefaultProcessRouteId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfilePlantMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfilePlantMapping_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfilePlantMapping_ProcessRouteMaster",
                        column: x => x.DefaultProcessRouteId,
                        principalTable: "ProcessRouteMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProfilePlantMapping_ProfileMaster",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProfileTolerance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProfileDimensionId = table.Column<int>(type: "int", nullable: false),
                    LowerTolerance = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    UpperTolerance = table.Column<decimal>(type: "decimal(18,6)", nullable: true),
                    ToleranceStandard = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfileTolerance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfileTolerance_ProfileDimension",
                        column: x => x.ProfileDimensionId,
                        principalTable: "ProfileDimension",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alloy_CompanyId_AlloyCode",
                table: "Alloy",
                columns: new[] { "CompanyId", "AlloyCode" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Category_CompanyId_CategoryCode",
                table: "Category",
                columns: new[] { "CompanyId", "CategoryCode" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Category_ParentId",
                table: "Category",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_DieMaster_CompanyId_DieCode",
                table: "DieMaster",
                columns: new[] { "CompanyId", "DieCode" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DieMaster_LocationId",
                table: "DieMaster",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_DieMaster_PlantId",
                table: "DieMaster",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_DieMaster_ProfileId",
                table: "DieMaster",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_DieMaster_StatusId",
                table: "DieMaster",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishMaster_CompanyId_FinishCode",
                table: "FinishMaster",
                columns: new[] { "CompanyId", "FinishCode" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_FinishMaster_PlantId",
                table: "FinishMaster",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishTreatmentMapping_FinishMasterId_SequenceNo",
                table: "FinishTreatmentMapping",
                columns: new[] { "FinishMasterId", "SequenceNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_FinishTreatmentMapping_TreatmentMasterId",
                table: "FinishTreatmentMapping",
                column: "TreatmentMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemMaster_CategoryId",
                table: "ItemMaster",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemMaster_CompanyId_ItemCode",
                table: "ItemMaster",
                columns: new[] { "CompanyId", "ItemCode" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ItemMaster_UomId",
                table: "ItemMaster",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPlantMapping_ItemId_PlantId",
                table: "ItemPlantMapping",
                columns: new[] { "ItemId", "PlantId" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPlantMapping_PlantId",
                table: "ItemPlantMapping",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingMaterial_ItemId",
                table: "PackingMaterial",
                column: "ItemId",
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PackingMaterial_TareWeightUomId",
                table: "PackingMaterial",
                column: "TareWeightUomId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingType_CompanyId_PackingTypeCode",
                table: "PackingType",
                columns: new[] { "CompanyId", "PackingTypeCode" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDimension_ProfileId_DimensionCode",
                table: "ProfileDimension",
                columns: new[] { "ProfileId", "DimensionCode" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileDimension_UomId",
                table: "ProfileDimension",
                column: "UomId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileMaster_AlloyId",
                table: "ProfileMaster",
                column: "AlloyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileMaster_CompanyId_ProfileCode",
                table: "ProfileMaster",
                columns: new[] { "CompanyId", "ProfileCode" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileMaster_ItemId",
                table: "ProfileMaster",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileMaster_TemperId",
                table: "ProfileMaster",
                column: "TemperId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfilePlantMapping_DefaultProcessRouteId",
                table: "ProfilePlantMapping",
                column: "DefaultProcessRouteId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfilePlantMapping_PlantId",
                table: "ProfilePlantMapping",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfilePlantMapping_ProfileId_PlantId",
                table: "ProfilePlantMapping",
                columns: new[] { "ProfileId", "PlantId" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileTolerance_ProfileDimensionId",
                table: "ProfileTolerance",
                column: "ProfileDimensionId",
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_Temper_CompanyId_TemperCode",
                table: "Temper",
                columns: new[] { "CompanyId", "TemperCode" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentMaster_CompanyId_TreatmentCode",
                table: "TreatmentMaster",
                columns: new[] { "CompanyId", "TreatmentCode" },
                unique: true,
                filter: "[IsDelete] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DieMaster");

            migrationBuilder.DropTable(
                name: "FinishTreatmentMapping");

            migrationBuilder.DropTable(
                name: "ItemPlantMapping");

            migrationBuilder.DropTable(
                name: "PackingMaterial");

            migrationBuilder.DropTable(
                name: "PackingType");

            migrationBuilder.DropTable(
                name: "ProfilePlantMapping");

            migrationBuilder.DropTable(
                name: "ProfileTolerance");

            migrationBuilder.DropTable(
                name: "FinishMaster");

            migrationBuilder.DropTable(
                name: "TreatmentMaster");

            migrationBuilder.DropTable(
                name: "ProfileDimension");

            migrationBuilder.DropTable(
                name: "ProfileMaster");

            migrationBuilder.DropTable(
                name: "Alloy");

            migrationBuilder.DropTable(
                name: "ItemMaster");

            migrationBuilder.DropTable(
                name: "Temper");

            migrationBuilder.DropTable(
                name: "Category");
        }
    }
}
