using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MakeBranchIdNullableForGlobalSeedEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop dependent indexes on BranchId (handles both renamed and legacy CompanyId index names on existing DBs)
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UsersInRole_BranchId' AND object_id = OBJECT_ID('dbo.UsersInRole'))
    DROP INDEX [IX_UsersInRole_BranchId] ON [dbo].[UsersInRole];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UsersInRole_UserId_BranchId' AND object_id = OBJECT_ID('dbo.UsersInRole'))
    DROP INDEX [IX_UsersInRole_UserId_BranchId] ON [dbo].[UsersInRole];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UsersInRole_UserId_CompanyId' AND object_id = OBJECT_ID('dbo.UsersInRole'))
    DROP INDEX [IX_UsersInRole_UserId_CompanyId] ON [dbo].[UsersInRole];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_StatusMaster_BranchId_StatusGroup_StatusCode' AND object_id = OBJECT_ID('dbo.StatusMaster'))
    DROP INDEX [IX_StatusMaster_BranchId_StatusGroup_StatusCode] ON [dbo].[StatusMaster];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_StatusMaster_CompanyId_StatusGroup_StatusCode' AND object_id = OBJECT_ID('dbo.StatusMaster'))
    DROP INDEX [IX_StatusMaster_CompanyId_StatusGroup_StatusCode] ON [dbo].[StatusMaster];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_State_BranchId_StateCode' AND object_id = OBJECT_ID('dbo.State'))
    DROP INDEX [IX_State_BranchId_StateCode] ON [dbo].[State];
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_State_CompanyId_StateCode' AND object_id = OBJECT_ID('dbo.State'))
    DROP INDEX [IX_State_CompanyId_StateCode] ON [dbo].[State];
");

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "UsersInRole",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "StatusMaster",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "State",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UsersInRole_BranchId' AND object_id = OBJECT_ID('dbo.UsersInRole'))
    CREATE INDEX [IX_UsersInRole_BranchId] ON [dbo].[UsersInRole] ([BranchId]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UsersInRole_UserId_BranchId' AND object_id = OBJECT_ID('dbo.UsersInRole'))
    CREATE UNIQUE INDEX [IX_UsersInRole_UserId_BranchId] ON [dbo].[UsersInRole] ([UserId], [BranchId]) WHERE [IsDelete] = 0;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_StatusMaster_BranchId_StatusGroup_StatusCode' AND object_id = OBJECT_ID('dbo.StatusMaster'))
    CREATE UNIQUE INDEX [IX_StatusMaster_BranchId_StatusGroup_StatusCode] ON [dbo].[StatusMaster] ([BranchId], [StatusGroup], [StatusCode]) WHERE [IsDelete] = 0;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_State_BranchId_StateCode' AND object_id = OBJECT_ID('dbo.State'))
    CREATE UNIQUE INDEX [IX_State_BranchId_StateCode] ON [dbo].[State] ([BranchId], [StateCode]) WHERE [IsDelete] = 0;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "UsersInRole",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "StatusMaster",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BranchId",
                table: "State",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
