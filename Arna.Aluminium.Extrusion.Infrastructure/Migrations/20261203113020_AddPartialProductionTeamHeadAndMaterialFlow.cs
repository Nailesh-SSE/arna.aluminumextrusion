using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPartialProductionTeamHeadAndMaterialFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsFinalConfirmation",
                table: "StretchingLog",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "FinishScheduleStatus",
                table: "ProductionOperation",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FinishVarianceMinutes",
                table: "ProductionOperation",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StartScheduleStatus",
                table: "ProductionOperation",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StartVarianceMinutes",
                table: "ProductionOperation",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RunTimeMinutes",
                table: "ProcessRouteStep",
                type: "decimal(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SetupTimeMinutes",
                table: "ProcessRouteStep",
                type: "decimal(10,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupervisorUserId",
                table: "JobCard",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TeamHeadUserId",
                table: "JobCard",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFinalConfirmation",
                table: "ExtrusionRun",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFinalConfirmation",
                table: "CuttingLog",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "CooledWeight",
                table: "CoolingLog",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFinalConfirmation",
                table: "CoolingLog",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFinalConfirmation",
                table: "BilletHeatingCharge",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "JobCardWorker",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    JobCardId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "WORKER"),
                    AssignedByUserId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobCardWorker", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobCardWorker_AssignedByUser",
                        column: x => x.AssignedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobCardWorker_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobCardWorker_JobCard",
                        column: x => x.JobCardId,
                        principalTable: "JobCard",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobCardWorker_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JobCardWorker_User",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobCard_SupervisorUserId",
                table: "JobCard",
                column: "SupervisorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCard_TeamHeadUserId",
                table: "JobCard",
                column: "TeamHeadUserId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCardWorker_AssignedByUserId",
                table: "JobCardWorker",
                column: "AssignedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCardWorker_CompanyId",
                table: "JobCardWorker",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCardWorker_PlantId",
                table: "JobCardWorker",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCardWorker_UserId",
                table: "JobCardWorker",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UQ_JobCardWorker_JobCard_User",
                table: "JobCardWorker",
                columns: new[] { "JobCardId", "UserId" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.AddForeignKey(
                name: "FK_JobCard_SupervisorUser",
                table: "JobCard",
                column: "SupervisorUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobCard_TeamHeadUser",
                table: "JobCard",
                column: "TeamHeadUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobCard_SupervisorUser",
                table: "JobCard");

            migrationBuilder.DropForeignKey(
                name: "FK_JobCard_TeamHeadUser",
                table: "JobCard");

            migrationBuilder.DropTable(
                name: "JobCardWorker");

            migrationBuilder.DropIndex(
                name: "IX_JobCard_SupervisorUserId",
                table: "JobCard");

            migrationBuilder.DropIndex(
                name: "IX_JobCard_TeamHeadUserId",
                table: "JobCard");

            migrationBuilder.DropColumn(
                name: "IsFinalConfirmation",
                table: "StretchingLog");

            migrationBuilder.DropColumn(
                name: "FinishScheduleStatus",
                table: "ProductionOperation");

            migrationBuilder.DropColumn(
                name: "FinishVarianceMinutes",
                table: "ProductionOperation");

            migrationBuilder.DropColumn(
                name: "StartScheduleStatus",
                table: "ProductionOperation");

            migrationBuilder.DropColumn(
                name: "StartVarianceMinutes",
                table: "ProductionOperation");

            migrationBuilder.DropColumn(
                name: "RunTimeMinutes",
                table: "ProcessRouteStep");

            migrationBuilder.DropColumn(
                name: "SetupTimeMinutes",
                table: "ProcessRouteStep");

            migrationBuilder.DropColumn(
                name: "SupervisorUserId",
                table: "JobCard");

            migrationBuilder.DropColumn(
                name: "TeamHeadUserId",
                table: "JobCard");

            migrationBuilder.DropColumn(
                name: "IsFinalConfirmation",
                table: "ExtrusionRun");

            migrationBuilder.DropColumn(
                name: "IsFinalConfirmation",
                table: "CuttingLog");

            migrationBuilder.DropColumn(
                name: "CooledWeight",
                table: "CoolingLog");

            migrationBuilder.DropColumn(
                name: "IsFinalConfirmation",
                table: "CoolingLog");

            migrationBuilder.DropColumn(
                name: "IsFinalConfirmation",
                table: "BilletHeatingCharge");
        }
    }
}
