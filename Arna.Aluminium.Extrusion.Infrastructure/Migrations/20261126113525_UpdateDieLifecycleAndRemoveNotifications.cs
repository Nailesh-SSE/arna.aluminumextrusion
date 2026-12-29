using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDieLifecycleAndRemoveNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppNotification");

            migrationBuilder.AddColumn<bool>(
                name: "DirectPreparationRequired",
                table: "DieTrial",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RemakeRequired",
                table: "DieTrial",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "BreakdownReason",
                table: "DiePreparation",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BreakdownReason",
                table: "DieMaster",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DirectPreparationRequired",
                table: "DieTrial");

            migrationBuilder.DropColumn(
                name: "RemakeRequired",
                table: "DieTrial");

            migrationBuilder.DropColumn(
                name: "BreakdownReason",
                table: "DiePreparation");

            migrationBuilder.DropColumn(
                name: "BreakdownReason",
                table: "DieMaster");

            migrationBuilder.CreateTable(
                name: "AppNotification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActionUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    NotificationType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: true),
                    ReadOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RecipientUserId = table.Column<int>(type: "int", nullable: true),
                    ReferenceEntity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ReferenceId = table.Column<int>(type: "int", nullable: true),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "INFO"),
                    TargetRoleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TriggeredByUserId = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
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
        }
    }
}
