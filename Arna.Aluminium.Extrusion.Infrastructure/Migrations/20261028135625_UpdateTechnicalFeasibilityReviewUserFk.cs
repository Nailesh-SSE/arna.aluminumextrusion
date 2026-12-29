using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTechnicalFeasibilityReviewUserFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_TechnicalFeasibilityReview_Employee')
                BEGIN
                    ALTER TABLE TechnicalFeasibilityReview DROP CONSTRAINT FK_TechnicalFeasibilityReview_Employee;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_TechnicalFeasibilityReview_Users')
                BEGIN
                    ALTER TABLE TechnicalFeasibilityReview ADD CONSTRAINT FK_TechnicalFeasibilityReview_Users 
                        FOREIGN KEY (ReviewedByEmployeeId) REFERENCES Users (Id);
                END
                DELETE FROM FormRulesPermission WHERE FormId IN (SELECT Id FROM Forms WHERE FormCode = 'SHIFT');
                DELETE FROM FormBusinessRules WHERE FormId IN (SELECT Id FROM Forms WHERE FormCode = 'SHIFT');
                DELETE FROM Forms WHERE FormCode = 'SHIFT';

                -- Ensure TECHREVIEW form exists under TOOLING_ENG
                DECLARE @ToolingParentId INT = (SELECT TOP 1 Id FROM Forms WHERE FormCode = 'TOOLING_ENG');
                IF @ToolingParentId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Forms WHERE FormCode = 'TECHREVIEW')
                BEGIN
                    INSERT INTO Forms (FormCode, FormName, ParentId, FormUrl, MenuIconClass, ShowInMenu, IsAddEdit, IsView, DisplayIndex, CreatedBy, CreatedOn, UpdatedBy, UpdatedOn, IsActive, IsDelete)
                    VALUES ('TECHREVIEW', 'Technical Feasibility Review', @ToolingParentId, '/technicalreview', 'bi bi-clipboard-check', 1, 1, 1, 5, 1, GETDATE(), 1, GETDATE(), 1, 0);
                END

                DECLARE @TechReviewFormId INT = (SELECT TOP 1 Id FROM Forms WHERE FormCode = 'TECHREVIEW');
                IF @TechReviewFormId IS NOT NULL
                BEGIN
                    INSERT INTO FormBusinessRules (FormId, Rules, RulesCode, RulesValue, IsActive, CreatedBy, CreatedOn, UpdatedBy, UpdatedOn)
                    SELECT @TechReviewFormId, r.Name, r.Code, 1, 1, 1, GETDATE(), 1, GETDATE()
                    FROM (VALUES 
                        ('VIEW', 'VIEW Technical Feasibility Review'),
                        ('ADD', 'ADD Technical Feasibility Review'),
                        ('EDIT', 'EDIT Technical Feasibility Review'),
                        ('DELETE', 'DELETE Technical Feasibility Review'),
                        ('SHOWINMENU', 'SHOWINMENU Technical Feasibility Review')
                    ) AS r(Code, Name)
                    WHERE NOT EXISTS (
                        SELECT 1 FROM FormBusinessRules br WHERE br.FormId = @TechReviewFormId AND br.RulesCode = r.Code
                    );

                    INSERT INTO FormRulesPermission (RoleId, FormId, FormRulesId, IsAllowRules, IsActive, IsDelete, CreatedBy, CreatedOn, UpdatedBy, UpdatedOn)
                    SELECT r.Id, @TechReviewFormId, br.Id,
                           CASE WHEN r.RoleName IN ('SuperAdmin', 'Company SuperAdmin', 'Admin', 'Technical Reviewer') THEN 1 ELSE 0 END,
                           1, 0, 1, GETDATE(), 1, GETDATE()
                    FROM Role r
                    CROSS JOIN FormBusinessRules br
                    WHERE br.FormId = @TechReviewFormId
                      AND NOT EXISTS (
                          SELECT 1 FROM FormRulesPermission fp WHERE fp.RoleId = r.Id AND fp.FormRulesId = br.Id
                      );
                END

                -- Remove any legacy custom rules from SALESORDER (permissions are standard per-form)
                DELETE FROM FormRulesPermission 
                WHERE FormRulesId IN (
                    SELECT br.Id FROM FormBusinessRules br
                    JOIN Forms f ON br.FormId = f.Id
                    WHERE f.FormCode = 'SALESORDER' AND br.RulesCode IN ('TECH_REVIEW', 'APPROVE_ORDER')
                );
                DELETE FROM FormBusinessRules 
                WHERE FormId IN (SELECT Id FROM Forms WHERE FormCode = 'SALESORDER')
                  AND RulesCode IN ('TECH_REVIEW', 'APPROVE_ORDER');

                -- Simplify form names for shop-floor and plant management readability
                UPDATE Forms SET FormName = 'Sales' WHERE FormCode = 'SALES_OPS';
                UPDATE Forms SET FormName = 'Engineering' WHERE FormCode = 'TOOLING_ENG';
                UPDATE Forms SET FormName = 'Production' WHERE FormCode = 'PLANT_MFG';
                UPDATE Forms SET FormName = 'Warehouse' WHERE FormCode = 'INV';
                UPDATE Forms SET FormName = 'Masters' WHERE FormCode = 'CATALOG_MASTERS';
                UPDATE Forms SET FormName = 'Settings' WHERE FormCode = 'SYS';

                UPDATE Forms SET FormName = 'Dashboard' WHERE FormCode = 'ADMIN';
                UPDATE Forms SET FormName = 'Customers' WHERE FormCode = 'CUSTOMER';
                UPDATE Forms SET FormName = 'Orders' WHERE FormCode = 'SALESORDER';

                UPDATE Forms SET FormName = 'Profiles' WHERE FormCode = 'PROFILE';
                UPDATE Forms SET FormName = 'Dies' WHERE FormCode = 'DIE';
                UPDATE Forms SET FormName = 'BOM' WHERE FormCode = 'BOM';
                UPDATE Forms SET FormName = 'Process Routes' WHERE FormCode = 'ROUTE';
                UPDATE Forms SET FormName = 'Technical Review' WHERE FormCode = 'TECHREVIEW';

                UPDATE Forms SET FormName = 'Machines' WHERE FormCode = 'MACH';
                UPDATE Forms SET FormName = 'Processes' WHERE FormCode = 'PROC';
                UPDATE Forms SET FormName = 'Machine Types' WHERE FormCode = 'MTYPE';
                UPDATE Forms SET FormName = 'Machine Processes', ShowInMenu = 0 WHERE FormCode = 'MACHPROC';

                UPDATE Forms SET FormName = 'Warehouses' WHERE FormCode = 'WH';
                UPDATE Forms SET FormName = 'Locations', ShowInMenu = 0 WHERE FormCode = 'WHLOC';

                UPDATE Forms SET FormName = 'Alloys' WHERE FormCode = 'ALLOY';
                UPDATE Forms SET FormName = 'Temper' WHERE FormCode = 'TEMPER';
                UPDATE Forms SET FormName = 'Finishes' WHERE FormCode = 'FINISH';
                UPDATE Forms SET FormName = 'Treatments' WHERE FormCode = 'TREATMENT';
                UPDATE Forms SET FormName = 'Items' WHERE FormCode = 'ITEM';
                UPDATE Forms SET FormName = 'Categories' WHERE FormCode = 'CATEGORY';
                UPDATE Forms SET FormName = 'Packaging' WHERE FormCode = 'PACKTYPE';
                UPDATE Forms SET FormName = 'Units (UOM)' WHERE FormCode = 'UOM';
                UPDATE Forms SET FormName = 'Statuses' WHERE FormCode = 'STATUS';
                UPDATE Forms SET FormName = 'Reason Codes' WHERE FormCode = 'REASON';
                UPDATE Forms SET FormName = 'Departments', ShowInMenu = 0 WHERE FormCode = 'DEPT';
                UPDATE Forms SET FormName = 'Employees', ShowInMenu = 0 WHERE FormCode = 'EMP';

                UPDATE Forms SET FormName = 'Users' WHERE FormCode = 'USER';
                UPDATE Forms SET FormName = 'Roles' WHERE FormCode = 'ROLE';
                UPDATE Forms SET FormName = 'User Roles' WHERE FormCode = 'USERINROLE';
                UPDATE Forms SET FormName = 'Companies' WHERE FormCode = 'COMP';
                UPDATE Forms SET FormName = 'Plants' WHERE FormCode = 'PLANT';
                UPDATE Forms SET FormName = 'States' WHERE FormCode = 'STATE';
                UPDATE Forms SET FormName = 'Permissions' WHERE FormCode = 'FORMPERMISSION';
                UPDATE Forms SET FormName = 'Rules' WHERE FormCode = 'FORMBUSINESSRULES';
                UPDATE Forms SET FormName = 'Pages & Forms' WHERE FormCode = 'FORM';
                UPDATE Forms SET FormName = 'Settings' WHERE FormCode = 'CONFIG';
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_TechnicalFeasibilityReview_Users')
                BEGIN
                    ALTER TABLE TechnicalFeasibilityReview DROP CONSTRAINT FK_TechnicalFeasibilityReview_Users;
                END
                IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_TechnicalFeasibilityReview_Employee')
                BEGIN
                    ALTER TABLE TechnicalFeasibilityReview ADD CONSTRAINT FK_TechnicalFeasibilityReview_Employee 
                        FOREIGN KEY (ReviewedByEmployeeId) REFERENCES Employee (Id);
                END
            ");
        }
    }
}
