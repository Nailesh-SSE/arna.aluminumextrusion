using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixStretchingLogOperatorUserFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StretchingLog_OperatorEmployee",
                table: "StretchingLog");

            migrationBuilder.AddForeignKey(
                name: "FK_StretchingLog_OperatorUser",
                table: "StretchingLog",
                column: "OperatorUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StretchingLog_OperatorUser",
                table: "StretchingLog");

            migrationBuilder.AddForeignKey(
                name: "FK_StretchingLog_OperatorEmployee",
                table: "StretchingLog",
                column: "OperatorUserId",
                principalTable: "Employee",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
