using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveMachineDeptAndSoDiscountRenameAddressCountry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Machine_Department' AND parent_object_id = OBJECT_ID(N'dbo.Machine'))
    ALTER TABLE dbo.Machine DROP CONSTRAINT FK_Machine_Department;

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Machine_DepartmentId' AND object_id = OBJECT_ID(N'dbo.Machine'))
    DROP INDEX IX_Machine_DepartmentId ON dbo.Machine;

IF COL_LENGTH('dbo.Machine', 'DepartmentId') IS NOT NULL
BEGIN
    DECLARE @deptDc SYSNAME;
    SELECT @deptDc = dc.name
    FROM sys.default_constraints dc
    INNER JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    WHERE c.object_id = OBJECT_ID(N'dbo.Machine') AND c.name = N'DepartmentId';
    IF @deptDc IS NOT NULL
        EXEC(N'ALTER TABLE dbo.Machine DROP CONSTRAINT [' + @deptDc + N']');
    ALTER TABLE dbo.Machine DROP COLUMN DepartmentId;
END

IF COL_LENGTH('dbo.SalesOrderItem', 'DiscountPercent') IS NOT NULL
BEGIN
    DECLARE @discDc SYSNAME;
    SELECT @discDc = dc.name
    FROM sys.default_constraints dc
    INNER JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    WHERE c.object_id = OBJECT_ID(N'dbo.SalesOrderItem') AND c.name = N'DiscountPercent';
    IF @discDc IS NOT NULL
        EXEC(N'ALTER TABLE dbo.SalesOrderItem DROP CONSTRAINT [' + @discDc + N']');
    ALTER TABLE dbo.SalesOrderItem DROP COLUMN DiscountPercent;
END

IF COL_LENGTH('dbo.CustomerDeliveryAddress', 'Country') IS NULL
    ALTER TABLE dbo.CustomerDeliveryAddress ADD Country nvarchar(100) NOT NULL CONSTRAINT DF_CustomerDeliveryAddress_Country DEFAULT N'India';

IF COL_LENGTH('dbo.CustomerDeliveryAddress', 'CountryCode') IS NOT NULL
BEGIN
    EXEC(N'
        UPDATE dbo.CustomerDeliveryAddress
        SET Country = CASE
            WHEN CountryCode IS NULL OR LTRIM(RTRIM(CountryCode)) = N'''' OR UPPER(LTRIM(RTRIM(CountryCode))) = N''IN'' THEN N''India''
            ELSE LTRIM(RTRIM(CountryCode))
        END;
    ');

    DECLARE @ccDc SYSNAME;
    SELECT @ccDc = dc.name
    FROM sys.default_constraints dc
    INNER JOIN sys.columns c ON dc.parent_object_id = c.object_id AND dc.parent_column_id = c.column_id
    WHERE c.object_id = OBJECT_ID(N'dbo.CustomerDeliveryAddress') AND c.name = N'CountryCode';
    IF @ccDc IS NOT NULL
        EXEC(N'ALTER TABLE dbo.CustomerDeliveryAddress DROP CONSTRAINT [' + @ccDc + N']');
    ALTER TABLE dbo.CustomerDeliveryAddress DROP COLUMN CountryCode;
END

IF COL_LENGTH('dbo.SalesOrderItem', 'LineTotal') IS NULL
    ALTER TABLE dbo.SalesOrderItem ADD LineTotal decimal(18,2) NOT NULL CONSTRAINT DF_SalesOrderItem_LineTotal DEFAULT 0;
IF COL_LENGTH('dbo.SalesOrderItem', 'PieceCount') IS NULL
    ALTER TABLE dbo.SalesOrderItem ADD PieceCount int NULL;
IF COL_LENGTH('dbo.SalesOrderItem', 'TaxAmount') IS NULL
    ALTER TABLE dbo.SalesOrderItem ADD TaxAmount decimal(18,2) NOT NULL CONSTRAINT DF_SalesOrderItem_TaxAmount DEFAULT 0;
IF COL_LENGTH('dbo.SalesOrderItem', 'TaxPercent') IS NULL
    ALTER TABLE dbo.SalesOrderItem ADD TaxPercent decimal(5,2) NOT NULL CONSTRAINT DF_SalesOrderItem_TaxPercent DEFAULT 0;
IF COL_LENGTH('dbo.SalesOrderItem', 'TheoreticalWeightPerPieceKg') IS NULL
    ALTER TABLE dbo.SalesOrderItem ADD TheoreticalWeightPerPieceKg decimal(18,3) NULL;
IF COL_LENGTH('dbo.SalesOrderItem', 'TotalWeightKg') IS NULL
    ALTER TABLE dbo.SalesOrderItem ADD TotalWeightKg decimal(18,3) NULL;
IF COL_LENGTH('dbo.SalesOrderItem', 'UnitPrice') IS NULL
    ALTER TABLE dbo.SalesOrderItem ADD UnitPrice decimal(18,2) NOT NULL CONSTRAINT DF_SalesOrderItem_UnitPrice DEFAULT 0;

IF COL_LENGTH('dbo.SalesOrder', 'CustomerPODate') IS NULL
    ALTER TABLE dbo.SalesOrder ADD CustomerPODate datetime2 NULL;
IF COL_LENGTH('dbo.SalesOrder', 'DeliveryTerms') IS NULL
    ALTER TABLE dbo.SalesOrder ADD DeliveryTerms nvarchar(100) NULL;
IF COL_LENGTH('dbo.SalesOrder', 'GrandTotal') IS NULL
    ALTER TABLE dbo.SalesOrder ADD GrandTotal decimal(18,2) NOT NULL CONSTRAINT DF_SalesOrder_GrandTotal DEFAULT 0;
IF COL_LENGTH('dbo.SalesOrder', 'PaymentTerms') IS NULL
    ALTER TABLE dbo.SalesOrder ADD PaymentTerms nvarchar(100) NULL;
IF COL_LENGTH('dbo.SalesOrder', 'SubTotal') IS NULL
    ALTER TABLE dbo.SalesOrder ADD SubTotal decimal(18,2) NOT NULL CONSTRAINT DF_SalesOrder_SubTotal DEFAULT 0;
IF COL_LENGTH('dbo.SalesOrder', 'TaxAmount') IS NULL
    ALTER TABLE dbo.SalesOrder ADD TaxAmount decimal(18,2) NOT NULL CONSTRAINT DF_SalesOrder_TaxAmount DEFAULT 0;
IF COL_LENGTH('dbo.SalesOrder', 'TolerancePercent') IS NULL
    ALTER TABLE dbo.SalesOrder ADD TolerancePercent decimal(5,2) NULL;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LineTotal",
                table: "SalesOrderItem");

            migrationBuilder.DropColumn(
                name: "PieceCount",
                table: "SalesOrderItem");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "SalesOrderItem");

            migrationBuilder.DropColumn(
                name: "TaxPercent",
                table: "SalesOrderItem");

            migrationBuilder.DropColumn(
                name: "TheoreticalWeightPerPieceKg",
                table: "SalesOrderItem");

            migrationBuilder.DropColumn(
                name: "TotalWeightKg",
                table: "SalesOrderItem");

            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "SalesOrderItem");

            migrationBuilder.DropColumn(
                name: "CustomerPODate",
                table: "SalesOrder");

            migrationBuilder.DropColumn(
                name: "DeliveryTerms",
                table: "SalesOrder");

            migrationBuilder.DropColumn(
                name: "GrandTotal",
                table: "SalesOrder");

            migrationBuilder.DropColumn(
                name: "PaymentTerms",
                table: "SalesOrder");

            migrationBuilder.DropColumn(
                name: "SubTotal",
                table: "SalesOrder");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "SalesOrder");

            migrationBuilder.DropColumn(
                name: "TolerancePercent",
                table: "SalesOrder");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "CustomerDeliveryAddress");

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Machine",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CountryCode",
                table: "CustomerDeliveryAddress",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                defaultValue: "IN");

            migrationBuilder.CreateIndex(
                name: "IX_Machine_DepartmentId",
                table: "Machine",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Machine_Department",
                table: "Machine",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
