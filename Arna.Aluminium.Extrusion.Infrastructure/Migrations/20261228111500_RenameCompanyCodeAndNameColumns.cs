using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameCompanyCodeAndNameColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Rename leftover HeadOfficeCode / HeadOfficeName columns on dbo.Company
            migrationBuilder.Sql("IF COL_LENGTH('dbo.Company', 'HeadOfficeCode') IS NOT NULL EXEC sp_rename N'[dbo].[Company].[HeadOfficeCode]', N'CompanyCode', N'COLUMN';");
            migrationBuilder.Sql("IF COL_LENGTH('dbo.Company', 'HeadOfficeName') IS NOT NULL EXEC sp_rename N'[dbo].[Company].[HeadOfficeName]', N'CompanyName', N'COLUMN';");

            // 2. Rename live dbo.Forms menu rows in collision-free order (COMP -> BRANCH first, then HEADOFFICE -> COMPANY)
            migrationBuilder.Sql("UPDATE dbo.Forms SET FormCode = 'BRANCH', FormName = 'Branches', FormUrl = '/branch' WHERE FormCode = 'COMP' AND FormUrl = '/company';");
            migrationBuilder.Sql("UPDATE dbo.Forms SET FormCode = 'COMPANY', FormName = 'Companies', FormUrl = '/company' WHERE FormCode = 'HEADOFFICE' AND FormUrl = '/headoffice';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE dbo.Forms SET FormCode = 'HEADOFFICE', FormName = 'Head Offices', FormUrl = '/headoffice' WHERE FormCode = 'COMPANY' AND FormUrl = '/company';");
            migrationBuilder.Sql("UPDATE dbo.Forms SET FormCode = 'COMP', FormName = 'Companies', FormUrl = '/company' WHERE FormCode = 'BRANCH' AND FormUrl = '/branch';");

            migrationBuilder.Sql("IF COL_LENGTH('dbo.Company', 'CompanyCode') IS NOT NULL EXEC sp_rename N'[dbo].[Company].[CompanyCode]', N'HeadOfficeCode', N'COLUMN';");
            migrationBuilder.Sql("IF COL_LENGTH('dbo.Company', 'CompanyName') IS NOT NULL EXEC sp_rename N'[dbo].[Company].[CompanyName]', N'HeadOfficeName', N'COLUMN';");
        }
    }
}
