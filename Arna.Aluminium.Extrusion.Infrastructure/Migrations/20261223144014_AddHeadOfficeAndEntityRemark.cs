using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddHeadOfficeAndEntityRemark : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HeadOfficeId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HeadOfficeId",
                table: "Company",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HeadOffice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HeadOfficeCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    HeadOfficeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    PhoneNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Address1 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Address2 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Pincode = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    GSTNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeadOffice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HeadOffice_State",
                        column: x => x.StateId,
                        principalTable: "State",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EntityRemark",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RemarkText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    HeadOfficeId = table.Column<int>(type: "int", nullable: true),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    PlantId = table.Column<int>(type: "int", nullable: true),
                    ModuleName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    EntityName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    RemarkType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false, defaultValue: "GENERAL"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityRemark", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntityRemark_Company",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EntityRemark_HeadOffice",
                        column: x => x.HeadOfficeId,
                        principalTable: "HeadOffice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EntityRemark_Plant",
                        column: x => x.PlantId,
                        principalTable: "Plant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EntityRemark_Users",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_HeadOfficeId",
                table: "Users",
                column: "HeadOfficeId");

            migrationBuilder.CreateIndex(
                name: "IX_Company_HeadOfficeId_IsDelete_IsActive",
                table: "Company",
                columns: new[] { "HeadOfficeId", "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityRemark_CompanyId",
                table: "EntityRemark",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityRemark_HeadOfficeId_CompanyId_PlantId_IsDelete_CreatedOn",
                table: "EntityRemark",
                columns: new[] { "HeadOfficeId", "CompanyId", "PlantId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityRemark_ModuleName_EntityId_IsDelete_CreatedOn",
                table: "EntityRemark",
                columns: new[] { "ModuleName", "EntityId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_EntityRemark_PlantId",
                table: "EntityRemark",
                column: "PlantId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityRemark_UserId_IsDelete_CreatedOn",
                table: "EntityRemark",
                columns: new[] { "UserId", "IsDelete", "CreatedOn" });

            migrationBuilder.CreateIndex(
                name: "IX_HeadOffice_HeadOfficeCode",
                table: "HeadOffice",
                column: "HeadOfficeCode",
                unique: true,
                filter: "[IsDelete] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_HeadOffice_IsDelete_IsActive",
                table: "HeadOffice",
                columns: new[] { "IsDelete", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_HeadOffice_StateId",
                table: "HeadOffice",
                column: "StateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Company_HeadOffice",
                table: "Company",
                column: "HeadOfficeId",
                principalTable: "HeadOffice",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_HeadOffice",
                table: "Users",
                column: "HeadOfficeId",
                principalTable: "HeadOffice",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Company_HeadOffice",
                table: "Company");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_HeadOffice",
                table: "Users");

            migrationBuilder.DropTable(
                name: "EntityRemark");

            migrationBuilder.DropTable(
                name: "HeadOffice");

            migrationBuilder.DropIndex(
                name: "IX_Users_HeadOfficeId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Company_HeadOfficeId_IsDelete_IsActive",
                table: "Company");

            migrationBuilder.DropColumn(
                name: "HeadOfficeId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "HeadOfficeId",
                table: "Company");
        }
    }
}
