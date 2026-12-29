using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddActualDatesAndScheduleVariance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                table: "ProductionOperation",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ActualStart",
                table: "ProductionOperation",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScheduleStatus",
                table: "ProductionOperation",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VarianceMinutes",
                table: "ProductionOperation",
                type: "int",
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

            migrationBuilder.AddColumn<int>(
                name: "ProductionOperationId",
                table: "BilletHeatingCharge",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_ProductionOperationId",
                table: "BilletHeatingCharge",
                column: "ProductionOperationId");

            migrationBuilder.AddForeignKey(
                name: "FK_BilletHeatingCharge_ProductionOperation",
                table: "BilletHeatingCharge",
                column: "ProductionOperationId",
                principalTable: "ProductionOperation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BilletHeatingCharge_ProductionOperation",
                table: "BilletHeatingCharge");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingCharge_ProductionOperationId",
                table: "BilletHeatingCharge");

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
                table: "ProductionOperation");

            migrationBuilder.DropColumn(
                name: "ActualStart",
                table: "ProductionOperation");

            migrationBuilder.DropColumn(
                name: "ScheduleStatus",
                table: "ProductionOperation");

            migrationBuilder.DropColumn(
                name: "VarianceMinutes",
                table: "ProductionOperation");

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

            migrationBuilder.DropColumn(
                name: "ProductionOperationId",
                table: "BilletHeatingCharge");
        }
    }
}
