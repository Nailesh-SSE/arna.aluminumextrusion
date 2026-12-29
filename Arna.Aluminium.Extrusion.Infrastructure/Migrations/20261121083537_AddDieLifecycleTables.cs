using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDieLifecycleTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DieBluePrints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DevelopmentNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    DieBluePrintsImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TechnicalFeasibilityReviewId = table.Column<int>(type: "int", nullable: false),
                    ProfileId = table.Column<int>(type: "int", nullable: false),
                    DieId = table.Column<int>(type: "int", nullable: true),
                    DevelopmentType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RequestedByUserId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    RequiredDate = table.Column<DateTime>(type: "date", nullable: true),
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
                    table.PrimaryKey("PK_DieBluePrints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DieBluePrints_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieBluePrints_DieMaster",
                        column: x => x.DieId,
                        principalTable: "DieMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieBluePrints_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieBluePrints_ProfileMaster",
                        column: x => x.ProfileId,
                        principalTable: "ProfileMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieBluePrints_RequestedByUser",
                        column: x => x.RequestedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieBluePrints_StatusMaster",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieBluePrints_TechnicalFeasibilityReview",
                        column: x => x.TechnicalFeasibilityReviewId,
                        principalTable: "TechnicalFeasibilityReview",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DiePreparation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    DieId = table.Column<int>(type: "int", nullable: false),
                    PreparationNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PreparedByUserId = table.Column<int>(type: "int", nullable: false),
                    WorkDescription = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PreparationType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ProofReference = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiePreparation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiePreparation_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiePreparation_DieMaster",
                        column: x => x.DieId,
                        principalTable: "DieMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiePreparation_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiePreparation_PreparedByUser",
                        column: x => x.PreparedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DiePreparation_StatusMaster",
                        column: x => x.StatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DieTrial",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TrialNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    DieId = table.Column<int>(type: "int", nullable: true),
                    DiePreparationId = table.Column<int>(type: "int", nullable: false),
                    TechnicalFeasibilityReviewId = table.Column<int>(type: "int", nullable: false),
                    TrialDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PerformedByUserId = table.Column<int>(type: "int", nullable: false),
                    ResultStatusId = table.Column<int>(type: "int", nullable: false),
                    RetestOfDieTrialId = table.Column<int>(type: "int", nullable: true),
                    CorrectionRequired = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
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
                    table.PrimaryKey("PK_DieTrial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DieTrial_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieTrial_DieMaster",
                        column: x => x.DieId,
                        principalTable: "DieMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieTrial_DiePreparation",
                        column: x => x.DiePreparationId,
                        principalTable: "DiePreparation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieTrial_PerformedByUser",
                        column: x => x.PerformedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieTrial_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieTrial_RetestOfDieTrial",
                        column: x => x.RetestOfDieTrialId,
                        principalTable: "DieTrial",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieTrial_StatusMaster",
                        column: x => x.ResultStatusId,
                        principalTable: "StatusMaster",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DieTrial_TechnicalFeasibilityReview",
                        column: x => x.TechnicalFeasibilityReviewId,
                        principalTable: "TechnicalFeasibilityReview",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DieBluePrints_CompanyId_DevelopmentNo",
                table: "DieBluePrints",
                columns: new[] { "CompanyId", "DevelopmentNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DieBluePrints_DieId",
                table: "DieBluePrints",
                column: "DieId");

            migrationBuilder.CreateIndex(
                name: "IX_DieBluePrints_PlantId",
                table: "DieBluePrints",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_DieBluePrints_ProfileId",
                table: "DieBluePrints",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_DieBluePrints_RequestedByUserId",
                table: "DieBluePrints",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DieBluePrints_StatusId",
                table: "DieBluePrints",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_DieBluePrints_TechnicalFeasibilityReviewId",
                table: "DieBluePrints",
                column: "TechnicalFeasibilityReviewId");

            migrationBuilder.CreateIndex(
                name: "IX_DiePreparation_CompanyId_PreparationNo",
                table: "DiePreparation",
                columns: new[] { "CompanyId", "PreparationNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DiePreparation_DieId",
                table: "DiePreparation",
                column: "DieId");

            migrationBuilder.CreateIndex(
                name: "IX_DiePreparation_PlantId",
                table: "DiePreparation",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_DiePreparation_PreparedByUserId",
                table: "DiePreparation",
                column: "PreparedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DiePreparation_StatusId",
                table: "DiePreparation",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_CompanyId_TrialNo",
                table: "DieTrial",
                columns: new[] { "CompanyId", "TrialNo" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_DieId",
                table: "DieTrial",
                column: "DieId");

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_DiePreparationId",
                table: "DieTrial",
                column: "DiePreparationId");

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_PerformedByUserId",
                table: "DieTrial",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_PlantId",
                table: "DieTrial",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_ResultStatusId",
                table: "DieTrial",
                column: "ResultStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_RetestOfDieTrialId",
                table: "DieTrial",
                column: "RetestOfDieTrialId");

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_TechnicalFeasibilityReviewId",
                table: "DieTrial",
                column: "TechnicalFeasibilityReviewId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DieBluePrints");

            migrationBuilder.DropTable(
                name: "DieTrial");

            migrationBuilder.DropTable(
                name: "DiePreparation");
        }
    }
}
