using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefineMaterialFlowPerOpWorkersAndComputedDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UQ_JobCardWorker_JobCard_User",
                table: "JobCardWorker");

            migrationBuilder.DropColumn(
                name: "ActualFinishDateTime",
                table: "ProductionOrder");

            migrationBuilder.DropColumn(
                name: "ActualStartDateTime",
                table: "ProductionOrder");

            migrationBuilder.DropColumn(
                name: "ScheduleStatus",
                table: "ProductionOrder");

            migrationBuilder.DropColumn(
                name: "ActualEnd",
                table: "JobCard");

            migrationBuilder.DropColumn(
                name: "ActualStart",
                table: "JobCard");

            migrationBuilder.DropColumn(
                name: "PlannedEnd",
                table: "JobCard");

            migrationBuilder.DropColumn(
                name: "PlannedStart",
                table: "JobCard");

            migrationBuilder.AddColumn<string>(
                name: "DispositionType",
                table: "ProductionRejection",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "SCRAP");

            migrationBuilder.AddColumn<int>(
                name: "ProductionOperationId",
                table: "JobCardWorker",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExtrusionRunItemId",
                table: "CoolingLog",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_JobCardWorker_ProductionOperationId",
                table: "JobCardWorker",
                column: "ProductionOperationId");

            migrationBuilder.CreateIndex(
                name: "UQ_JobCardWorker_JobCard_User_Op",
                table: "JobCardWorker",
                columns: new[] { "JobCardId", "UserId", "ProductionOperationId" },
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_ExtrusionRunItemId",
                table: "CoolingLog",
                column: "ExtrusionRunItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_CoolingLog_ExtrusionRunItem",
                table: "CoolingLog",
                column: "ExtrusionRunItemId",
                principalTable: "ExtrusionRunItem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobCardWorker_ProductionOperation",
                table: "JobCardWorker",
                column: "ProductionOperationId",
                principalTable: "ProductionOperation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CoolingLog_ExtrusionRunItem",
                table: "CoolingLog");

            migrationBuilder.DropForeignKey(
                name: "FK_JobCardWorker_ProductionOperation",
                table: "JobCardWorker");

            migrationBuilder.DropIndex(
                name: "IX_JobCardWorker_ProductionOperationId",
                table: "JobCardWorker");

            migrationBuilder.DropIndex(
                name: "UQ_JobCardWorker_JobCard_User_Op",
                table: "JobCardWorker");

            migrationBuilder.DropIndex(
                name: "IX_CoolingLog_ExtrusionRunItemId",
                table: "CoolingLog");

            migrationBuilder.DropColumn(
                name: "DispositionType",
                table: "ProductionRejection");

            migrationBuilder.DropColumn(
                name: "ProductionOperationId",
                table: "JobCardWorker");

            migrationBuilder.DropColumn(
                name: "ExtrusionRunItemId",
                table: "CoolingLog");

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualFinishDateTime",
                table: "ProductionOrder",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualStartDateTime",
                table: "ProductionOrder",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScheduleStatus",
                table: "ProductionOrder",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualEnd",
                table: "JobCard",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualStart",
                table: "JobCard",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedEnd",
                table: "JobCard",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedStart",
                table: "JobCard",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "UQ_JobCardWorker_JobCard_User",
                table: "JobCardWorker",
                columns: new[] { "JobCardId", "UserId" },
                unique: true,
                filter: "[IsDelete] = 0");
        }
    }
}
