using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        // 1. Seed Branch (only if not present)
        var defaultBranch = await context.Branch
            .FirstOrDefaultAsync(c => c.Name == "Arna Aluminium Extrusions Pvt Ltd" || c.GSTNo == "24AABCA1234F1Z5");

        if (defaultBranch == null)
        {
            defaultBranch = new Branch
            {
                Name = "Arna Aluminium Extrusions Pvt Ltd",
                Email = "info@arnaextrusion.com",
                PhoneNo = "9904313121",
                Address1 = "Plot No. 12, GIDC Industrial Estate",
                Address2 = "Phase 2",
                StateId = null,
                City = "Ahmedabad",
                Pincode = "382445",
                GSTNo = "24AABCA1234F1Z5",
                Logo = "",
                IsActive = true,
                IsDelete = false,
                CreatedBy = 1,
                CreatedOn = DateTime.Now,
                UpdatedBy = 1,
                UpdatedOn = DateTime.Now
            };
            await context.Branch.AddAsync(defaultBranch);
            await context.SaveChangesAsync();
        }

        // 2. Seed States (only if not present by StateCode)
        var existingStates = await context.State.ToListAsync();
        var defaultStates = new List<State>
        {
            new() { BranchId = defaultBranch.Id, StateCode = "24", StateName = "Gujarat", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StateCode = "27", StateName = "Maharashtra", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StateCode = "07", StateName = "Delhi", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StateCode = "08", StateName = "Rajasthan", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now }
        };

        foreach (var defState in defaultStates)
        {
            var matched = existingStates.FirstOrDefault(s => string.Equals(s.StateCode, defState.StateCode, StringComparison.OrdinalIgnoreCase));
            if (matched == null)
            {
                await context.State.AddAsync(defState);
            }
        }
        await context.SaveChangesAsync();

        var defaultState = await context.State.FirstOrDefaultAsync(s => s.StateCode == "24")
            ?? await context.State.OrderBy(s => s.Id).FirstOrDefaultAsync();

        if (defaultBranch.StateId == null && defaultState != null)
        {
            defaultBranch.StateId = defaultState.Id;
            defaultBranch.UpdatedOn = DateTime.Now;
            context.Branch.Update(defaultBranch);
            await context.SaveChangesAsync();
        }

        // 3. Seed Plants (only if not present by PlantCode)
        var existingPlants = await context.Plant.ToListAsync();
        var defaultPlants = new List<Plant>
        {
            new() { BranchId = defaultBranch.Id, PlantCode = "PLT-01", PlantName = "Ahmedabad Main Works", Address1 = "Plot No. 12, GIDC Industrial Estate, Phase 2", StateId = defaultState?.Id, City = "Ahmedabad", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, PlantCode = "PLT-02", PlantName = "Sanand Extrusion Unit", Address1 = "Sanand GIDC Phase 3", StateId = defaultState?.Id, City = "Sanand", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now }
        };

        foreach (var defPlant in defaultPlants)
        {
            var matched = existingPlants.FirstOrDefault(p => string.Equals(p.PlantCode, defPlant.PlantCode, StringComparison.OrdinalIgnoreCase));
            if (matched == null)
            {
                await context.Plant.AddAsync(defPlant);
            }
        }
        await context.SaveChangesAsync();

        // 4. Seed Roles (only if not present by BranchId + RoleName)
        var existingRoles = await context.Role.ToListAsync();
        var defaultRoles = new List<Role>
        {
            // Global SuperAdmin (BranchId = null)
            new() { BranchId = null, RoleName = "SuperAdmin", RoleLevel = 1, IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = null, RoleName = "Technical Reviewer", RoleLevel = 4, IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Branch-specific Roles
            new() { BranchId = defaultBranch.Id, RoleName = "Branch SuperAdmin", RoleLevel = 2, IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, RoleName = "Admin", RoleLevel = 3, IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, RoleName = "Technical Reviewer", RoleLevel = 4, IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, RoleName = "Quality Inspector", RoleLevel = 4, IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, RoleName = "User", RoleLevel = 4, IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now }
        };

        var activeBranchesForRoles = await context.Branch.AsNoTracking().Where(c => !c.IsDelete).ToListAsync();
        foreach (var comp in activeBranchesForRoles)
        {
            if (comp.Id != defaultBranch.Id)
            {
                defaultRoles.Add(new() { BranchId = comp.Id, RoleName = "Quality Inspector", RoleLevel = 4, IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now });
            }
        }

        foreach (var defRole in defaultRoles)
        {
            var matched = existingRoles.FirstOrDefault(r =>
                r.BranchId == defRole.BranchId &&
                string.Equals(r.RoleName, defRole.RoleName, StringComparison.OrdinalIgnoreCase));

            if (matched == null)
            {
                await context.Role.AddAsync(defRole);
            }
        }
        await context.SaveChangesAsync();

        // 5. Seed Users (only if not present by UserName)
        var existingUsers = await context.Users.ToListAsync();
        var adminUser = existingUsers.FirstOrDefault(u => string.Equals(u.UserName, "admin", StringComparison.OrdinalIgnoreCase));

        if (adminUser == null)
        {
            adminUser = new Users
            {
                FirstName = "System",
                LastName = "Administrator",
                UserName = "admin",
                EmailId = "admin@arnaextrusion.com",
                Password = "admin",
                ContactNo = "9904313121",
                IsLoginAllowed = true,
                UserTypeId = 1,
                UserType = "SuperAdmin",
                IsGlobal = true,
                BranchId = defaultBranch.Id,
                IsActive = true,
                IsDelete = false,
                CreatedBy = 1,
                CreatedOn = DateTime.Now,
                UpdatedBy = 1,
                UpdatedOn = DateTime.Now
            };
            await context.Users.AddAsync(adminUser);
            await context.SaveChangesAsync();
        }

        var superAdminRole = await context.Role.FirstOrDefaultAsync(r => r.RoleName == "SuperAdmin");

        // 6. Seed UsersInRole (only if not present)
        if (superAdminRole != null && adminUser != null)
        {
            var userInRole = await context.UsersInRole.FirstOrDefaultAsync(ur =>
                ur.UserId == adminUser.Id &&
                ur.RoleId == superAdminRole.Id);

            if (userInRole == null)
            {
                userInRole = new UsersInRole
                {
                    UserId = adminUser.Id,
                    RoleId = superAdminRole.Id,
                    BranchId = defaultBranch.Id,
                    AccessScope = Domain.Enums.AccessScope.Branch,
                    PlantIds = null,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.Now
                };
                await context.UsersInRole.AddAsync(userInRole);
                await context.SaveChangesAsync();
            }
        }

        // 7. Purge Obsolete Forms & Seed Required Forms
        var obsoleteCodes = new[] { "SHIFT", "NOTIFICATIONS", "DEPT", "EMP" };
        var obsoleteForms = await context.Forms
            .Where(f => obsoleteCodes.Contains(f.FormCode))
            .ToListAsync();

        if (obsoleteForms.Any())
        {
            var obsoleteIds = obsoleteForms.Select(f => f.Id).ToList();
            var obsoletePerms = await context.FormRulesPermission
                .Where(p => obsoleteIds.Contains(p.FormId))
                .ToListAsync();
            var obsoleteRules = await context.FormBusinessRules
                .Where(r => obsoleteIds.Contains(r.FormId))
                .ToListAsync();

            if (obsoletePerms.Any()) context.FormRulesPermission.RemoveRange(obsoletePerms);
            if (obsoleteRules.Any()) context.FormBusinessRules.RemoveRange(obsoleteRules);
            context.Forms.RemoveRange(obsoleteForms);
            await context.SaveChangesAsync();
        }

        // Clean up any legacy custom rules from SALESORDER (permissions are now standard per-form)
        var salesOrderObsoleteRules = await context.FormBusinessRules
            .Where(r => (r.RulesCode == "TECH_REVIEW" || r.RulesCode == "APPROVE_ORDER") &&
                        context.Forms.Any(f => f.Id == r.FormId && f.FormCode == "SALESORDER"))
            .ToListAsync();
        if (salesOrderObsoleteRules.Any())
        {
            var ruleIds = salesOrderObsoleteRules.Select(r => r.Id).ToList();
            var obsoleteRulePerms = await context.FormRulesPermission
                .Where(p => ruleIds.Contains(p.FormRulesId))
                .ToListAsync();
            if (obsoleteRulePerms.Any()) context.FormRulesPermission.RemoveRange(obsoleteRulePerms);
            context.FormBusinessRules.RemoveRange(salesOrderObsoleteRules);
            await context.SaveChangesAsync();
        }

        var legacyAliases = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["CATALOG_MASTERS"] = "PRODUCT_MASTERS",
            ["SALES_OPS"] = "SALES_COMMERCIAL",
            ["INV"] = "INVENTORY_STORES",
            ["PLANT_MFG"] = "PRODUCTION_PLANNING",
            ["SHOP_FLOOR"] = "MANUFACTURING_OPS",
            ["TOOLING_ENG"] = "QUALITY_CONTROL",
            ["SYS"] = "ADMINISTRATION"
        };

        var parentForms = new List<Forms>
        {
            new() { FormCode = "HEAT_TREATMENT", FormName = "Heat Treatment", FormUrl = "#", MenuIconClass = "bi bi-thermometer-half", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 12, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PACKING", FormName = "Packing", FormUrl = "#", MenuIconClass = "bi bi-box-seam", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 17, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "ORG_FOUNDATION", FormName = "Organization Setup", FormUrl = "#", MenuIconClass = "bi bi-building", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 22, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PRODUCT_MASTERS", FormName = "Product Master Data", FormUrl = "#", MenuIconClass = "bi bi-layers", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 21, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "CUSTOMER_CRM", FormName = "Customer Management", FormUrl = "#", MenuIconClass = "bi bi-people", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "ENGINEERING_REVIEW", FormName = "Engineering", FormUrl = "#", MenuIconClass = "bi bi-rulers", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "SALES_COMMERCIAL", FormName = "Sales", FormUrl = "#", MenuIconClass = "bi bi-cart-check", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "DIE_TOOLING", FormName = "Dies & Tooling", FormUrl = "#", MenuIconClass = "bi bi-disc", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PROCUREMENT", FormName = "Procurement", FormUrl = "#", MenuIconClass = "bi bi-bag-check", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 6, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "INWARD_GRN", FormName = "Goods Receiving", FormUrl = "#", MenuIconClass = "bi bi-box-arrow-in-down", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 7, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "INVENTORY_STORES", FormName = "Inventory & Stores", FormUrl = "#", MenuIconClass = "bi bi-box-seam", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 8, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PRODUCTION_PLANNING", FormName = "Production Planning", FormUrl = "#", MenuIconClass = "bi bi-calendar-check", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 9, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MANUFACTURING_OPS", FormName = "Extrusion Production", FormUrl = "#", MenuIconClass = "bi bi-gear-wide-connected", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 11, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "WIP_TRACEABILITY", FormName = "WIP & Traceability", FormUrl = "#", MenuIconClass = "bi bi-diagram-3", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 16, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "AGEING_HEAT_TREAT", FormName = "Ageing", FormUrl = "#", MenuIconClass = "bi bi-thermometer-high", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 13, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "QUALITY_CONTROL", FormName = "Quality Management", FormUrl = "#", MenuIconClass = "bi bi-shield-check", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 15, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "SURFACE_FINISHING", FormName = "Surface Finishing", FormUrl = "#", MenuIconClass = "bi bi-palette", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 14, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "FINISHED_GOODS", FormName = "Finished Goods", FormUrl = "#", MenuIconClass = "bi bi-boxes", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 18, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MELTING_CASTING", FormName = "Melting & Casting", FormUrl = "#", MenuIconClass = "bi bi-fire", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 10, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "DISPATCH_DELIVERY", FormName = "Dispatch & Delivery", FormUrl = "#", MenuIconClass = "bi bi-truck", ShowInMenu = false, IsAddEdit = false, IsView = true, DisplayIndex = 19, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "REPORTS_ANALYTICS", FormName = "Reports & Analytics", FormUrl = "#", MenuIconClass = "bi bi-bar-chart-line", ShowInMenu = false, IsAddEdit = false, IsView = true, DisplayIndex = 20, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "ADMINISTRATION", FormName = "Administration", FormUrl = "#", MenuIconClass = "bi bi-person-gear", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 23, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true }
        };

        var existingForms = await context.Forms.ToListAsync();
        foreach (var oldForm in existingForms)
        {
            if (legacyAliases.TryGetValue(oldForm.FormCode, out var newCode) &&
                !existingForms.Any(f => string.Equals(f.FormCode, newCode, StringComparison.OrdinalIgnoreCase)))
            {
                oldForm.FormCode = newCode;
            }
        }
        foreach (var parent in parentForms)
        {
            var matched = existingForms.FirstOrDefault(f => string.Equals(f.FormCode, parent.FormCode, StringComparison.OrdinalIgnoreCase));
            if (matched == null)
            {
                await context.Forms.AddAsync(parent);
            }
            else
            {
                matched.FormName = parent.FormName;
                matched.MenuIconClass = parent.MenuIconClass;
                matched.DisplayIndex = parent.DisplayIndex;
                matched.ShowInMenu = parent.ShowInMenu;
            }
        }
        await context.SaveChangesAsync();

        var dbForms = await context.Forms.ToListAsync();
        int? ParentIdOf(string code) => dbForms.FirstOrDefault(f => string.Equals(f.FormCode, code, StringComparison.OrdinalIgnoreCase))?.Id;
        var orgParentId = ParentIdOf("ORG_FOUNDATION");
        var productParentId = ParentIdOf("PRODUCT_MASTERS");
        var crmParentId = ParentIdOf("CUSTOMER_CRM");
        var engParentId = ParentIdOf("ENGINEERING_REVIEW");
        var salesParentId = ParentIdOf("SALES_COMMERCIAL");
        var dieParentId = ParentIdOf("DIE_TOOLING");
        var procParentId = ParentIdOf("PROCUREMENT");
        var inwardParentId = ParentIdOf("INWARD_GRN");
        var invParentId = ParentIdOf("INVENTORY_STORES");
        var planParentId = ParentIdOf("PRODUCTION_PLANNING");
        var mfgParentId = ParentIdOf("MANUFACTURING_OPS");
        var wipParentId = ParentIdOf("WIP_TRACEABILITY");
        var heatParentId = ParentIdOf("HEAT_TREATMENT");
        var ageingParentId = ParentIdOf("AGEING_HEAT_TREAT");
        var qcParentId = ParentIdOf("QUALITY_CONTROL");
        var surfaceParentId = ParentIdOf("SURFACE_FINISHING");
        var packingParentId = ParentIdOf("PACKING");
        var fgParentId = ParentIdOf("FINISHED_GOODS");
        var meltingParentId = ParentIdOf("MELTING_CASTING");
        var adminParentId = ParentIdOf("ADMINISTRATION");

        var defaultForms = new List<Forms>
        {
            // 01. DASHBOARD
            new() { FormCode = "ADMIN", FormName = "Dashboard", FormUrl = "/admin", MenuIconClass = "bi bi-speedometer2", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 02. ORGANIZATION & FOUNDATION
            new() { FormCode = "COMPANY", FormName = "Companies", ParentId = orgParentId, FormUrl = "/company", MenuIconClass = "bi bi-building-gear", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "BRANCH", FormName = "Branches", ParentId = orgParentId, FormUrl = "/branch", MenuIconClass = "bi bi-building", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PLANT", FormName = "Plants", ParentId = orgParentId, FormUrl = "/plant", MenuIconClass = "bi bi-geo-alt", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MACH", FormName = "Machines", ParentId = orgParentId, FormUrl = "/machine", MenuIconClass = "bi bi-tools", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MTYPE", FormName = "Machine Types", ParentId = orgParentId, FormUrl = "/machinetype", MenuIconClass = "bi bi-cpu", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MACHPROC", FormName = "Machine Process Mappings", ParentId = orgParentId, FormUrl = "/machineprocessmapping", MenuIconClass = "bi bi-sliders2", ShowInMenu = false, IsAddEdit = true, IsView = true, DisplayIndex = 6, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "STATUS", FormName = "Workflow Statuses", ParentId = orgParentId, FormUrl = "/statusmaster", MenuIconClass = "bi bi-tag", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 7, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 03. PRODUCT & TECHNICAL MASTERS
            new() { FormCode = "ALLOY", FormName = "Alloys", ParentId = productParentId, FormUrl = "/alloy", MenuIconClass = "bi bi-gem", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PROFILE", FormName = "Profiles", ParentId = productParentId, FormUrl = "/profile", MenuIconClass = "bi bi-grid-3x3", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 6, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "BOM", FormName = "Bills of Materials", ParentId = productParentId, FormUrl = "/bom", MenuIconClass = "bi bi-diagram-3", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 11, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "UOM", FormName = "Units of Measure", ParentId = productParentId, FormUrl = "/uom", MenuIconClass = "bi bi-rulers", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "FINISH", FormName = "Finishes", ParentId = productParentId, FormUrl = "/finish", MenuIconClass = "bi bi-brush", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 7, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "TEMPER", FormName = "Tempers", ParentId = productParentId, FormUrl = "/temper", MenuIconClass = "bi bi-fire", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "TREATMENT", FormName = "Treatments", ParentId = productParentId, FormUrl = "/treatmentmaster", MenuIconClass = "bi bi-droplet-half", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 8, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "ITEM", FormName = "Items", ParentId = productParentId, FormUrl = "/item", MenuIconClass = "bi bi-box-seam", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "CATEGORY", FormName = "Item Categories", ParentId = productParentId, FormUrl = "/category", MenuIconClass = "bi bi-folder2-open", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PACKTYPE", FormName = "Packing Types", ParentId = productParentId, FormUrl = "/packingtype", MenuIconClass = "bi bi-box2", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 12, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PROC", FormName = "Production Processes", ParentId = productParentId, FormUrl = "/processmaster", MenuIconClass = "bi bi-gear", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 9, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "ROUTE", FormName = "Process Routes", ParentId = productParentId, FormUrl = "/processroute", MenuIconClass = "bi bi-signpost-split", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 10, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 04. CUSTOMER & CRM
            new() { FormCode = "CUSTOMER", FormName = "Customers", ParentId = crmParentId, FormUrl = "/customer", MenuIconClass = "bi bi-people", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 05. ENGINEERING
            new() { FormCode = "TECHREVIEW", FormName = "Technical Reviews", ParentId = engParentId, FormUrl = "/technicalreview", MenuIconClass = "bi bi-clipboard-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "DIEBLUEPRINTS", FormName = "Die Blueprints", ParentId = engParentId, FormUrl = "/dieblueprints", MenuIconClass = "bi bi-file-earmark-ruled", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 06. SALES
            new() { FormCode = "SALESORDER", FormName = "Sales Orders", ParentId = salesParentId, FormUrl = "/salesorder", MenuIconClass = "bi bi-cart-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 07. DIE & TOOLING
            new() { FormCode = "DIE", FormName = "Dies", ParentId = dieParentId, FormUrl = "/diemaster", MenuIconClass = "bi bi-disc", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "DIEPREPARATION", FormName = "Die Preparations", ParentId = dieParentId, FormUrl = "/diepreparation", MenuIconClass = "bi bi-tools", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "DIETRIAL", FormName = "Die Trials", ParentId = dieParentId, FormUrl = "/dietrial", MenuIconClass = "bi bi-stopwatch", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 08. PROCUREMENT
            new() { FormCode = "SUPPLIER", FormName = "Suppliers", ParentId = procParentId, FormUrl = "/supplier", MenuIconClass = "bi bi-truck", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 09. INWARD / GRN
            new() { FormCode = "GOODS_RECEIPT", FormName = "Goods Receipts", ParentId = inwardParentId, FormUrl = "/goodsinward", MenuIconClass = "bi bi-box-arrow-in-down", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "INWARD_RETURN", FormName = "Supplier Returns", ParentId = inwardParentId, FormUrl = "/inwardreturn", MenuIconClass = "bi bi-arrow-return-left", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 10. INVENTORY
            new() { FormCode = "STOCK", FormName = "Stock Balances", ParentId = invParentId, FormUrl = "/stock", MenuIconClass = "bi bi-layers", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "LOT_MATERIAL", FormName = "Billet Lots", ParentId = invParentId, FormUrl = "/lotmaterial", MenuIconClass = "bi bi-upc-scan", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MAT_RESERVATION", FormName = "Material Reservations", ParentId = invParentId, FormUrl = "/materialreservation", MenuIconClass = "bi bi-bookmark-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 6, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MAT_REQ", FormName = "Material Requests", ParentId = invParentId, FormUrl = "/materialrequest", MenuIconClass = "bi bi-arrow-left-right", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MAT_ISSUE", FormName = "Material Issues", ParentId = invParentId, FormUrl = "/materialissue", MenuIconClass = "bi bi-box-arrow-up-right", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 7, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "WH", FormName = "Warehouses", ParentId = invParentId, FormUrl = "/warehouse", MenuIconClass = "bi bi-box-seam", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "WHLOC", FormName = "Warehouse Locations", ParentId = invParentId, FormUrl = "/warehouselocation", MenuIconClass = "bi bi-geo", ShowInMenu = false, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 11. PLANNING
            new() { FormCode = "PROD_ORDER", FormName = "Production Orders", ParentId = planParentId, FormUrl = "/productionorder", MenuIconClass = "bi bi-clipboard-data", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 12. PRODUCTION
            new() { FormCode = "PROD_OPERATION", FormName = "Production Operations", ParentId = mfgParentId, FormUrl = "/productionoperation", MenuIconClass = "bi bi-list-task", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "JOB_CARD", FormName = "Job Cards", ParentId = mfgParentId, FormUrl = "/jobcard", MenuIconClass = "bi bi-card-checklist", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "BILLET_HEATING", FormName = "Billet Heating Charges", ParentId = mfgParentId, FormUrl = "/billetheating", MenuIconClass = "bi bi-thermometer-high", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "EXTRUSION_RUN", FormName = "Extrusion Runs", ParentId = mfgParentId, FormUrl = "/extrusionrun", MenuIconClass = "bi bi-speedometer", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "COOLING_LOG", FormName = "Cooling & Quench Logs", ParentId = mfgParentId, FormUrl = "/coolinglog", MenuIconClass = "bi bi-snow", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "STRETCHING_LOG", FormName = "Stretching Logs", ParentId = mfgParentId, FormUrl = "/stretchinglog", MenuIconClass = "bi bi-arrows-expand", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 6, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "CUTTING_LOG", FormName = "Cutting Logs", ParentId = mfgParentId, FormUrl = "/cuttinglog", MenuIconClass = "bi bi-scissors", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 7, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 13. WIP & BATCHES
            new() { FormCode = "PROD_BATCH", FormName = "Production Batches", ParentId = wipParentId, FormUrl = "/productionbatch", MenuIconClass = "bi bi-boxes", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "WIP_TRACE", FormName = "WIP Overview", ParentId = wipParentId, FormUrl = "/wip-traceability", MenuIconClass = "bi bi-diagram-3", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "WIP_TRANSFER", FormName = "WIP Transfers", ParentId = wipParentId, FormUrl = "/wip-transfers", MenuIconClass = "bi bi-arrow-left-right", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "WIP_BATCH", FormName = "WIP Batches", ParentId = wipParentId, FormUrl = "/wip-batch", MenuIconClass = "bi bi-box-seam", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "WIP_TXN", FormName = "WIP Transactions", ParentId = wipParentId, FormUrl = "/wip-transaction", MenuIconClass = "bi bi-journal-check", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 7, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "BATCH_GENEALOGY", FormName = "Batch Genealogy", ParentId = wipParentId, FormUrl = "/batch-genealogy", MenuIconClass = "bi bi-diagram-2", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 8, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "SCRAP_RECOVERY", FormName = "Scrap Recovery", ParentId = wipParentId, FormUrl = "/scrap-recovery", MenuIconClass = "bi bi-recycle", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 9, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PROD_BATCH_RM", FormName = "Batch Raw Materials", ParentId = wipParentId, FormUrl = "/production-batch-raw-material", MenuIconClass = "bi bi-layers", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "WIP_TRANSFER_RECEIPT", FormName = "WIP Transfer Receipts", ParentId = wipParentId, FormUrl = "/wip-transfer-receipt", MenuIconClass = "bi bi-receipt", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 6, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 14. AGEING & HEAT TREATMENT
            new() { FormCode = "HEAT_TREAT", FormName = "Heat Treatment Overview", ParentId = heatParentId, FormUrl = "/heat-treatment", MenuIconClass = "bi bi-thermometer-half", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "AGEING_PLAN", FormName = "Ageing Plans", ParentId = ageingParentId, FormUrl = "/ageing-plan", MenuIconClass = "bi bi-calendar-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "AGEING_BATCH", FormName = "Ageing Batches", ParentId = ageingParentId, FormUrl = "/ageing-batch", MenuIconClass = "bi bi-thermometer-high", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "AGEING_PLAN_ITEM", FormName = "Ageing Plan Items", ParentId = ageingParentId, FormUrl = "/ageing-plan-item", MenuIconClass = "bi bi-list-ul", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "AGEING_BATCH_ITEM", FormName = "Ageing Batch Items", ParentId = ageingParentId, FormUrl = "/ageing-batch-item", MenuIconClass = "bi bi-list-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "AGEING_TEMP_LOG", FormName = "Ageing Temperature Logs", ParentId = ageingParentId, FormUrl = "/ageing-temperature-log", MenuIconClass = "bi bi-activity", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 16. SURFACE FINISHING
            new() { FormCode = "SURFACE_TREAT", FormName = "Surface Treatment Overview", ParentId = surfaceParentId, FormUrl = "/surface-treatment", MenuIconClass = "bi bi-palette", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "SURF_ORDER", FormName = "Surface Treatment Orders", ParentId = surfaceParentId, FormUrl = "/surface-treatment-order", MenuIconClass = "bi bi-card-list", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "SURF_VENDOR", FormName = "Surface Treatment Vendor Movements", ParentId = surfaceParentId, FormUrl = "/surface-vendor-movements", MenuIconClass = "bi bi-truck", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "SURF_ITEM", FormName = "Surface Treatment Items", ParentId = surfaceParentId, FormUrl = "/surface-treatment-item", MenuIconClass = "bi bi-list-ul", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "SURF_PROC_LOG", FormName = "Surface Treatment Process Logs", ParentId = surfaceParentId, FormUrl = "/surface-treatment-process-log", MenuIconClass = "bi bi-journal-text", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 18. MELTING & CASTING
            new() { FormCode = "MELT_CAST", FormName = "Melting & Casting Overview", ParentId = meltingParentId, FormUrl = "/melting-casting", MenuIconClass = "bi bi-fire", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "BILLET_CAST_MASTER", FormName = "Billet Casts", ParentId = meltingParentId, FormUrl = "/billet-cast-master", MenuIconClass = "bi bi-layers-half", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MELT_BATCH", FormName = "Melting Batches", ParentId = meltingParentId, FormUrl = "/melting-batch", MenuIconClass = "bi bi-droplet-fill", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "CAST_BATCH", FormName = "Casting Batches", ParentId = meltingParentId, FormUrl = "/casting-batch", MenuIconClass = "bi bi-layers", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 9, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "HOMOG_BATCH", FormName = "Homogenization Batches", ParentId = meltingParentId, FormUrl = "/homogenization-batch", MenuIconClass = "bi bi-thermometer-sun", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 12, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MELT_RAW_MAT", FormName = "Melting Raw Materials", ParentId = meltingParentId, FormUrl = "/melting-raw-material", MenuIconClass = "bi bi-box-seam", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MELT_CHEM", FormName = "Melting Chemistry", ParentId = meltingParentId, FormUrl = "/melting-chemistry", MenuIconClass = "bi bi-moisture", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MELT_PROC_LOG", FormName = "Melting Process Logs", ParentId = meltingParentId, FormUrl = "/melting-process-log", MenuIconClass = "bi bi-journal-text", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 6, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MELT_OBS", FormName = "Melting Observations", ParentId = meltingParentId, FormUrl = "/melting-observation", MenuIconClass = "bi bi-eye", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 7, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "MELT_OUTPUT", FormName = "Melting Outputs", ParentId = meltingParentId, FormUrl = "/melting-output", MenuIconClass = "bi bi-box-arrow-right", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 8, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "CAST_CHEM", FormName = "Casting Chemistry", ParentId = meltingParentId, FormUrl = "/casting-chemistry", MenuIconClass = "bi bi-moisture", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 10, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "CAST_REJECT", FormName = "Casting Rejections", ParentId = meltingParentId, FormUrl = "/casting-rejection", MenuIconClass = "bi bi-x-octagon", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 11, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "HOMOG_BATCH_ITEM", FormName = "Homogenization Batch Items", ParentId = meltingParentId, FormUrl = "/homogenization-batch-item", MenuIconClass = "bi bi-list-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 13, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "HOMOG_TEMP_LOG", FormName = "Homogenization Temperature Logs", ParentId = meltingParentId, FormUrl = "/homogenization-temp-log", MenuIconClass = "bi bi-activity", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 14, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 15. QUALITY (QA) EXTRA ITEMS
            new() { FormCode = "QA_PLAN", FormName = "Quality Plans", ParentId = qcParentId, FormUrl = "/quality-plan", MenuIconClass = "bi bi-clipboard2-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "QA_RELEASE", FormName = "Quality Releases", ParentId = qcParentId, FormUrl = "/quality-release", MenuIconClass = "bi bi-patch-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 15, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "REWORK_ORDER", FormName = "Rework Orders", ParentId = qcParentId, FormUrl = "/rework-order", MenuIconClass = "bi bi-arrow-repeat", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 13, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "QA_PLAN_CP", FormName = "Quality Plan Checkpoints", ParentId = qcParentId, FormUrl = "/quality-plan-checkpoint", MenuIconClass = "bi bi-check2-square", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "QA_PLAN_CP_PARAM", FormName = "Quality Checkpoint Parameters", ParentId = qcParentId, FormUrl = "/quality-plan-checkpoint-parameter", MenuIconClass = "bi bi-sliders", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 6, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "QA_INSP_SAMPLE", FormName = "Inspection Samples", ParentId = qcParentId, FormUrl = "/quality-inspection-sample", MenuIconClass = "bi bi-eyedropper", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 9, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "QA_INSP_RESULT", FormName = "Inspection Results", ParentId = qcParentId, FormUrl = "/quality-inspection-result", MenuIconClass = "bi bi-clipboard-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 11, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "QA_MEASUREMENT", FormName = "Quality Measurements", ParentId = qcParentId, FormUrl = "/quality-measurement", MenuIconClass = "bi bi-rulers", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 10, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "REWORK_RESULT", FormName = "Rework Results", ParentId = qcParentId, FormUrl = "/rework-result", MenuIconClass = "bi bi-check-circle", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 14, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 17. PACKING & FINISHED GOODS EXTRA ITEMS
            new() { FormCode = "PACKING_ORDER", FormName = "Packing Orders", ParentId = packingParentId, FormUrl = "/packing-order", MenuIconClass = "bi bi-box-seam", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "BUNDLE", FormName = "Bundles", ParentId = packingParentId, FormUrl = "/bundle", MenuIconClass = "bi bi-archive", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 9, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "BARCODE_LABEL", FormName = "Barcode Labels", ParentId = packingParentId, FormUrl = "/barcode-labels", MenuIconClass = "bi bi-upc-scan", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 12, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "FG_RECEIPT", FormName = "Finished Goods Receipts", ParentId = fgParentId, FormUrl = "/finished-goods-receipt", MenuIconClass = "bi bi-box-arrow-in-right", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "FG_TXN", FormName = "Finished Goods Transactions", ParentId = fgParentId, FormUrl = "/finished-goods-transaction", MenuIconClass = "bi bi-journal-arrow-up", ShowInMenu = true, IsAddEdit = false, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PACKING_SPEC_MAT", FormName = "Packing Specification Materials", ParentId = packingParentId, FormUrl = "/packing-spec-material", MenuIconClass = "bi bi-box2", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PACKING_TYPE_MAT", FormName = "Packing Type Materials", ParentId = packingParentId, FormUrl = "/packing-type-material", MenuIconClass = "bi bi-boxes", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PACKING_ORDER_ITEM", FormName = "Packing Order Items", ParentId = packingParentId, FormUrl = "/packing-order-item", MenuIconClass = "bi bi-list-ul", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 6, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PACKING_MAT_USAGE", FormName = "Packing Material Usage", ParentId = packingParentId, FormUrl = "/packing-material-usage", MenuIconClass = "bi bi-bag-dash", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 7, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PACKING_VERIFY", FormName = "Packing Verification", ParentId = packingParentId, FormUrl = "/packing-verification", MenuIconClass = "bi bi-shield-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 8, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "BUNDLE_ITEM", FormName = "Bundle Items", ParentId = packingParentId, FormUrl = "/bundle-item", MenuIconClass = "bi bi-list-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 10, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "BUNDLE_TARE_WT", FormName = "Bundle Tare Weights", ParentId = packingParentId, FormUrl = "/bundle-tare-weight", MenuIconClass = "bi bi-speedometer2", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 11, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "FG_RECEIPT_ITEM", FormName = "Finished Goods Receipt Items", ParentId = fgParentId, FormUrl = "/finished-goods-receipt-item", MenuIconClass = "bi bi-card-checklist", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 14. QUALITY (QA)
            new() { FormCode = "QA_CHECK", FormName = "Incoming Quality Inspections", ParentId = qcParentId, FormUrl = "/qacheck", MenuIconClass = "bi bi-shield-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 7, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PROD_QA_CHECK", FormName = "Production Quality Checks", ParentId = qcParentId, FormUrl = "/finish-quality-check", MenuIconClass = "bi bi-patch-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 8, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "REASON", FormName = "Reason Codes", ParentId = qcParentId, FormUrl = "/reasoncode", MenuIconClass = "bi bi-exclamation-octagon", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "QA_MGMT", FormName = "Quality Overview", ParentId = qcParentId, FormUrl = "/quality-management", MenuIconClass = "bi bi-clipboard2-check", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "QA_PARAM", FormName = "Quality Parameters", ParentId = qcParentId, FormUrl = "/quality-parameters", MenuIconClass = "bi bi-sliders2", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "NCR_MGMT", FormName = "Non-Conformances", ParentId = qcParentId, FormUrl = "/non-conformance", MenuIconClass = "bi bi-exclamation-triangle", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 12, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 15. FINISHED GOODS
            new() { FormCode = "PROD_OUTPUT", FormName = "Production Output & Rejections", ParentId = fgParentId, FormUrl = "/productionoutput", MenuIconClass = "bi bi-box-arrow-in-right", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PROD_REJECTION", FormName = "Production Rejections", ParentId = fgParentId, FormUrl = "/productionrejection", MenuIconClass = "bi bi-x-octagon", ShowInMenu = false, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PACKING_FG", FormName = "Packing Overview", ParentId = packingParentId, FormUrl = "/packing-finished-goods", MenuIconClass = "bi bi-box-seam", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "PACKING_SPEC", FormName = "Packing Specifications", ParentId = packingParentId, FormUrl = "/packing-specifications", MenuIconClass = "bi bi-rulers", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },

            // 18. ADMINISTRATION
            new() { FormCode = "USER", FormName = "Users", ParentId = adminParentId, FormUrl = "/users", MenuIconClass = "bi bi-people", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 1, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "ROLE", FormName = "Roles", ParentId = adminParentId, FormUrl = "/role", MenuIconClass = "bi bi-shield-lock", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 2, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "USERINROLE", FormName = "User Roles", ParentId = adminParentId, FormUrl = "/users-in-role", MenuIconClass = "bi bi-person-badge", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 3, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "FORMPERMISSION", FormName = "Form Permissions", ParentId = adminParentId, FormUrl = "/form-permission", MenuIconClass = "bi bi-key", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 4, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "FORMBUSINESSRULES", FormName = "Form Business Rules", ParentId = adminParentId, FormUrl = "/form-business-rules", MenuIconClass = "bi bi-gear-wide-connected", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 5, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "FORM", FormName = "Forms & Menus", ParentId = adminParentId, FormUrl = "/forms", MenuIconClass = "bi bi-ui-checks-grid", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 6, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "STATE", FormName = "States", ParentId = adminParentId, FormUrl = "/state", MenuIconClass = "bi bi-map", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 7, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "CONFIG", FormName = "System Settings", ParentId = adminParentId, FormUrl = "/configuration", MenuIconClass = "bi bi-sliders", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 8, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true },
            new() { FormCode = "REMARKS", FormName = "Remarks Log", ParentId = adminParentId, FormUrl = "/remarks", MenuIconClass = "bi bi-chat-square-text", ShowInMenu = true, IsAddEdit = true, IsView = true, DisplayIndex = 9, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now, IsActive = true }
        };

        foreach (var defForm in defaultForms)
        {
            var matched = dbForms.FirstOrDefault(f => string.Equals(f.FormCode, defForm.FormCode, StringComparison.OrdinalIgnoreCase));
            if (matched == null)
            {
                await context.Forms.AddAsync(defForm);
            }
            else
            {
                matched.FormName = defForm.FormName;
                matched.ParentId = defForm.ParentId;
                matched.DisplayIndex = defForm.DisplayIndex;
                matched.ShowInMenu = defForm.ShowInMenu;
                matched.MenuIconClass = defForm.MenuIconClass;
            }
        }
        await context.SaveChangesAsync();

        // 8. Seed FormBusinessRules (Standard CRUD + Form-Specific Actions)
        var allForms = await context.Forms.ToListAsync();
        var existingRules = await context.FormBusinessRules.ToListAsync();

        // Clean up unnecessary edit/delete rules on parent category containers
        var parentContainerIds = allForms.Where(f => f.FormUrl == "#").Select(f => f.Id).ToList();
        var invalidParentRules = existingRules
            .Where(r => parentContainerIds.Contains(r.FormId) && (r.RulesCode == "ADD" || r.RulesCode == "EDIT" || r.RulesCode == "DELETE"))
            .ToList();
        if (invalidParentRules.Any())
        {
            var invalidRuleIds = invalidParentRules.Select(r => r.Id).ToList();
            var invalidPerms = await context.FormRulesPermission.Where(p => invalidRuleIds.Contains(p.FormRulesId)).ToListAsync();
            if (invalidPerms.Any()) context.FormRulesPermission.RemoveRange(invalidPerms);
            context.FormBusinessRules.RemoveRange(invalidParentRules);
            await context.SaveChangesAsync();
            existingRules = await context.FormBusinessRules.ToListAsync();
        }

        // Clean up any non-standard custom rules so permissions strictly adhere to standard pillars
        var standardCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) 
        { 
            "VIEW", "ADD", "EDIT", "DELETE", "SHOWINMENU", 
            "APPROVE_REJECT", "RELEASE", "POST" 
        };
        var receiptFormId = allForms.FirstOrDefault(form => form.FormUrl == "/production/registers/8")?.Id;
        var nonStandardRules = existingRules
            .Where(r => !standardCodes.Contains(r.RulesCode) && !(r.FormId == receiptFormId && r.RulesCode == "RECEIVE"))
            .ToList();
        if (nonStandardRules.Any())
        {
            var nonStandardRuleIds = nonStandardRules.Select(r => r.Id).ToList();
            var nonStandardPerms = await context.FormRulesPermission.Where(p => nonStandardRuleIds.Contains(p.FormRulesId)).ToListAsync();
            if (nonStandardPerms.Any()) context.FormRulesPermission.RemoveRange(nonStandardPerms);
            context.FormBusinessRules.RemoveRange(nonStandardRules);
            await context.SaveChangesAsync();
            existingRules = await context.FormBusinessRules.ToListAsync();
        }

        foreach (var form in allForms)
        {
            var rulesToSeed = new List<(string Code, string Name)>
            {
                ("VIEW", $"View {form.FormName}"),
                ("SHOWINMENU", $"Show {form.FormName} in Menu")
            };

            // Only actual functional pages get ADD, EDIT, DELETE
            if (form.FormUrl != "#")
            {
                if (form.IsAddEdit)
                {
                    rulesToSeed.Add(("ADD", $"Add {form.FormName}"));
                    rulesToSeed.Add(("EDIT", $"Edit {form.FormName}"));
                }

                rulesToSeed.Add(("DELETE", $"Delete {form.FormName}"));

                // Unified Approve & Reject permission (Accept and reject in 1 permission)
                if (new[] { "TECHREVIEW", "SALESORDER", "MATREQ", "MAT_REQ", "MATRES", "MAT_RESERVATION", "QA_CHECK", "INWARD_RETURN" }.Contains(form.FormCode, StringComparer.OrdinalIgnoreCase))
                {
                    rulesToSeed.Add(("APPROVE_REJECT", $"Approve / Reject {form.FormName}"));
                }

                // Release & Cancel permission for Production Order and Production Batch
                if (string.Equals(form.FormCode, "PRODORDER", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(form.FormCode, "PROD_ORDER", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(form.FormCode, "PROD_BATCH", StringComparison.OrdinalIgnoreCase))
                {
                    rulesToSeed.Add(("RELEASE", $"Release {form.FormName}"));
                    rulesToSeed.Add(("APPROVE_REJECT", $"Cancel / Hold {form.FormName}"));
                }

                // Post permission for Material Issue, Goods Receipt, Inward Return & Production Output
                if (new[] { "MATISSUE", "MAT_ISSUE", "GOODSRECEIPT", "GOODS_RECEIPT", "INWARD_RETURN", "PROD_OUTPUT" }.Contains(form.FormCode, StringComparer.OrdinalIgnoreCase))
                {
                    rulesToSeed.Add(("POST", $"Post {form.FormName}"));
                }
            }

            foreach (var (ruleCode, ruleName) in rulesToSeed)
            {
                var matched = existingRules.FirstOrDefault(r =>
                    r.FormId == form.Id &&
                    string.Equals(r.RulesCode, ruleCode, StringComparison.OrdinalIgnoreCase));

                if (matched == null)
                {
                    var newRule = new FormBusinessRules
                    {
                        FormId = form.Id,
                        Rules = ruleName,
                        RulesCode = ruleCode,
                        RulesValue = true,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = 1,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = 1,
                        UpdatedOn = DateTime.Now
                    };
                    await context.FormBusinessRules.AddAsync(newRule);
                    existingRules.Add(newRule);
                }
                else
                {
                    matched.Rules = ruleName;
                    matched.IsActive = true;
                    matched.IsDelete = false;
                    matched.UpdatedOn = DateTime.Now;
                }
            }
        }
        await context.SaveChangesAsync();

        // 9. Seed FormRulesPermission (Role-Based Matrix Configuration)
        var allRules = await context.FormBusinessRules.ToListAsync();
        var allRoles = await context.Role.ToListAsync();
        var existingPermissions = await context.FormRulesPermission.ToListAsync();

        var systemAdminFormCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "COMPANY", "BRANCH", "COMP", "PLANT", "STATE", "ROLE", "USER", "USERINROLE", "FORMPERMISSION", "FORMBUSINESSRULES", "FORM", "CONFIG"
        };

        foreach (var role in allRoles)
        {
            bool isSuperAdmin = string.Equals(role.RoleName, "SuperAdmin", StringComparison.OrdinalIgnoreCase);
            bool isBranchSuperAdmin = string.Equals(role.RoleName, "Branch SuperAdmin", StringComparison.OrdinalIgnoreCase);
            bool isAdmin = string.Equals(role.RoleName, "Admin", StringComparison.OrdinalIgnoreCase);
            bool isTechReviewer = string.Equals(role.RoleName, "Technical Reviewer", StringComparison.OrdinalIgnoreCase);
            bool isQualityInspector = string.Equals(role.RoleName, "Quality Inspector", StringComparison.OrdinalIgnoreCase);

            foreach (var rule in allRules)
            {
                var form = allForms.FirstOrDefault(f => f.Id == rule.FormId);
                var formCode = form?.FormCode ?? string.Empty;

                bool isAllowed = false;

                if (isSuperAdmin || isBranchSuperAdmin || isAdmin)
                {
                    // Full access for administrators
                    isAllowed = true;
                }
                else if (isQualityInspector)
                {
                    if (new[] { "ADMIN", "INV", "QA_CHECK", "INWARD_RETURN" }.Contains(formCode, StringComparer.OrdinalIgnoreCase))
                    {
                        isAllowed = true;
                    }
                    else if (new[] { "GOODS_RECEIPT", "LOT_MATERIAL", "STOCK", "DIETRIAL", "DIEPREPARATION", "DIE", "REASON" }.Contains(formCode, StringComparer.OrdinalIgnoreCase)
                             && new[] { "VIEW", "SHOWINMENU", "EDIT" }.Contains(rule.RulesCode, StringComparer.OrdinalIgnoreCase))
                    {
                        isAllowed = true;
                    }
                }
                else if (isTechReviewer)
                {
                    // Technical Reviewer permissions
                    if (string.Equals(formCode, "TECHREVIEW", StringComparison.OrdinalIgnoreCase))
                    {
                        isAllowed = true;
                    }
                    else if (new[] { "PROFILE", "DIE", "BOM", "ROUTE", "DIEBLUEPRINTS", "DIEPREPARATION", "DIETRIAL", "QA_CHECK" }.Contains(formCode, StringComparer.OrdinalIgnoreCase)
                             && new[] { "VIEW", "SHOWINMENU" }.Contains(rule.RulesCode, StringComparer.OrdinalIgnoreCase))
                    {
                        isAllowed = true;
                    }
                }
                else
                {
                    // Standard User / Operator permissions across operational forms (backend guards protect linked/confirmed records)
                    isAllowed = !systemAdminFormCodes.Contains(formCode);
                }

                var matched = existingPermissions.FirstOrDefault(p =>
                    p.RoleId == role.Id &&
                    p.FormRulesId == rule.Id);

                if (matched == null)
                {
                    await context.FormRulesPermission.AddAsync(new FormRulesPermission
                    {
                        RoleId = role.Id,
                        FormId = rule.FormId,
                        FormRulesId = rule.Id,
                        IsAllowRules = isAllowed,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = 1,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = 1,
                        UpdatedOn = DateTime.Now
                    });
                }
                else
                {
                    // Preserve administrator-configured permission toggles on existing rows while ensuring active status
                    matched.IsActive = true;
                    matched.IsDelete = false;
                }
            }
        }
        await context.SaveChangesAsync();

        // 10. Seed Default Configurations (per active branch so multi-branch flags work cleanly)
        var existingConfigs = await context.Configuration.ToListAsync();
        var activeBranchesForCfg = await context.Branch.AsNoTracking().Where(c => !c.IsDelete).ToListAsync();
        var defaultConfigTemplates = new List<(string Key, string Name, string Value, string Description)>
        {
            ("APP_NAME", "Application Name", "Arna Aluminium Extrusion ERP", "System branding name"),
            ("PAGE_SIZE", "Default Page Size", "10", "Grid pagination limit"),
            ("SESSION_TIMEOUT", "Session Timeout (Minutes)", "60", "Idle session expiration in minutes"),
            ("ENABLE_INWARD_QA_GATE", "Enable Inward Material QA Gate", "true", "Requires incoming Goods Receipts to pass Quality Check before entering active stock"),
            ("ENABLE_PRE_TRIAL_DIE_QA", "Enable Pre-Trial Toolroom Die QA Gate", "false", "Optional: requires a Stage-1 Hardness/CMM Quality Check before Die Preparation reaches Trial Ready"),
            ("AUTO_CREATE_RETURN_ON_QA_REJECT", "Auto-Create Inward Return on QA Reject", "true", "Automatically drafts an Inward Return note when any inward lot or vendor die fails QA")
        };

        foreach (var comp in activeBranchesForCfg)
        {
            foreach (var cfg in defaultConfigTemplates)
            {
                var matched = existingConfigs.FirstOrDefault(c =>
                    c.BranchId == comp.Id &&
                    string.Equals(c.Configkey, cfg.Key, StringComparison.OrdinalIgnoreCase));

                if (matched == null)
                {
                    await context.Configuration.AddAsync(new Configuration
                    {
                        Configkey = cfg.Key,
                        ConfigName = cfg.Name,
                        ConfigValue = cfg.Value,
                        Description = cfg.Description,
                        BranchId = comp.Id,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = 1,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = 1,
                        UpdatedOn = DateTime.Now
                    });
                }
            }
        }
        await context.SaveChangesAsync();

        // 11. Seed Default StatusMaster records (only if not present)
        var existingStatuses = await context.StatusMaster.ToListAsync();
        var defaultStatuses = new List<StatusMaster>
        {
            // Machine Statuses
            new() { BranchId = defaultBranch.Id, StatusGroup = "MACHINE", StatusCode = "ACTIVE", StatusName = "Active / Running", Description = "Machine is operational and available for production", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MACHINE", StatusCode = "IDLE", StatusName = "Idle / Standby", Description = "Machine is operational but not running an active job", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MACHINE", StatusCode = "MAINTENANCE", StatusName = "Under Maintenance", Description = "Machine undergoing scheduled preventive maintenance", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MACHINE", StatusCode = "BREAKDOWN", StatusName = "Breakdown / Repair", Description = "Machine stopped due to breakdown", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Route Statuses
            new() { BranchId = defaultBranch.Id, StatusGroup = "ROUTE", StatusCode = "ACTIVE", StatusName = "Active / Approved", Description = "Production route is approved for production orders", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "ROUTE", StatusCode = "DRAFT", StatusName = "Draft / In Design", Description = "Production route is being configured", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "ROUTE", StatusCode = "OBSOLETE", StatusName = "Obsolete / Deprecated", Description = "Production route no longer used", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Die Statuses (DIE group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE", StatusCode = "ACTIVE", StatusName = "Active / In Production", Description = "Die is operational and approved for extrusion production", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE", StatusCode = "CORRECTION", StatusName = "Under Correction", Description = "Die is undergoing nitriding, polishing, or dimensional correction", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE", StatusCode = "TRIAL", StatusName = "Trial / Testing", Description = "New tooling undergoing first-off trial runs", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE", StatusCode = "WASHING", StatusName = "Under Washing / Cleaning", Description = "Die is undergoing caustic washing and cleaning", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE", StatusCode = "BROKEN", StatusName = "Broken / Damaged", Description = "Die damaged or broken during washing, handling, or trial", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE", StatusCode = "REPAIRING", StatusName = "Under Toolroom Repair", Description = "Die undergoing toolroom repair, welding, or insert re-machining", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE", StatusCode = "RETIRED", StatusName = "Retired / Decommissioned", Description = "Die reached end of life and is decommissioned", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Die Development Statuses (DIE_DEVELOPMENT group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_DEVELOPMENT", StatusCode = "PENDING", StatusName = "Pending", Description = "Die blueprint queued for design", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_DEVELOPMENT", StatusCode = "DRAFT", StatusName = "Draft", Description = "Die blueprint request initiated", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_DEVELOPMENT", StatusCode = "IN_DESIGN", StatusName = "In Design", Description = "CAD blueprint in progress", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_DEVELOPMENT", StatusCode = "CORRECTION", StatusName = "Under Correction", Description = "Blueprint returned from trial for design correction", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_DEVELOPMENT", StatusCode = "APPROVED", StatusName = "Approved", Description = "Blueprint approved for toolroom manufacturing", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_DEVELOPMENT", StatusCode = "COMPLETED", StatusName = "Completed", Description = "Die manufactured and registered", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_DEVELOPMENT", StatusCode = "REJECTED", StatusName = "Rejected", Description = "Development request rejected", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_DEVELOPMENT", StatusCode = "ON_HOLD", StatusName = "On Hold", Description = "Development case on hold for design modifications", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_DEVELOPMENT", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Development case cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Die Preparation Statuses (DIE_PREPARATION group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_PREPARATION", StatusCode = "PENDING", StatusName = "Pending", Description = "Toolroom preparation queued", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_PREPARATION", StatusCode = "IN_PROGRESS", StatusName = "In Progress", Description = "Machining, wire cutting or polishing in progress", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_PREPARATION", StatusCode = "CORRECTION", StatusName = "Under Correction", Description = "Toolroom correction in progress", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_PREPARATION", StatusCode = "WASHING", StatusName = "Under Washing", Description = "Die undergoing caustic washing/cleaning", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_PREPARATION", StatusCode = "TRIAL_READY", StatusName = "Trial Ready", Description = "Die preparation complete and transferred to press for trial", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_PREPARATION", StatusCode = "ON_HOLD", StatusName = "On Hold", Description = "Toolroom preparation on hold", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_PREPARATION", StatusCode = "COMPLETED", StatusName = "Completed", Description = "Toolroom preparation complete and ready for trial", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_PREPARATION", StatusCode = "APPROVED", StatusName = "Approved", Description = "Die preparation approved after trial pass", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_PREPARATION", StatusCode = "BROKEN", StatusName = "Die Broken / Scrapped", Description = "Die broken during preparation, washing or handling", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_PREPARATION", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Preparation cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Die Trial Statuses (DIE_TRIAL group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_TRIAL", StatusCode = "PENDING", StatusName = "Pending", Description = "Die trial queued", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_TRIAL", StatusCode = "PASS", StatusName = "Passed", Description = "Trial passed - qualified for extrusion production", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_TRIAL", StatusCode = "APPROVED", StatusName = "Approved", Description = "Trial approved - die qualified for production", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_TRIAL", StatusCode = "CORRECTION", StatusName = "Correction Needed", Description = "Trial requires die correction", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_TRIAL", StatusCode = "BROKEN", StatusName = "Die Broken", Description = "Die broken during trial", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_TRIAL", StatusCode = "RETRIAL", StatusName = "Retrial", Description = "Die re-prepared and queued for retrial", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_TRIAL", StatusCode = "CONDITIONAL", StatusName = "Conditional Pass", Description = "Conditional pass - minor die polishing/correction required", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_TRIAL", StatusCode = "FAIL", StatusName = "Failed", Description = "Trial failed - profile defect or dimensional error", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "DIE_TRIAL", StatusCode = "RETEST_REQUIRED", StatusName = "Retest Required", Description = "Retest required after toolroom corrections", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Sales Order Statuses (SALES_ORDER group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "SALES_ORDER", StatusCode = "DRAFT", StatusName = "Draft", Description = "Sales order is in draft state", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "SALES_ORDER", StatusCode = "CONFIRMED", StatusName = "Confirmed", Description = "Sales order is confirmed and locked", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "SALES_ORDER", StatusCode = "IN_PRODUCTION", StatusName = "In Production", Description = "Order is released and in active production", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "SALES_ORDER", StatusCode = "COMPLETED", StatusName = "Completed", Description = "Sales order has been fulfilled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "SALES_ORDER", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Sales order has been cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Order Item Statuses (ORDER_ITEM group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "ORDER_ITEM", StatusCode = "PENDING_REVIEW", StatusName = "Pending Technical Review", Description = "Order line requires engineering review", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "ORDER_ITEM", StatusCode = "FEASIBILITY_APPROVED", StatusName = "Technical Feasibility Passed", Description = "Order line has passed technical feasibility", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "ORDER_ITEM", StatusCode = "IN_PRODUCTION", StatusName = "In Production", Description = "Order line is being extruded and processed", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "ORDER_ITEM", StatusCode = "COMPLETED", StatusName = "Completed", Description = "Order line is complete", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "ORDER_ITEM", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Order line has been cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Technical Feasibility Review Statuses (TECHNICAL_REVIEW group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "TECHNICAL_REVIEW", StatusCode = "PENDING", StatusName = "Pending Evaluation", Description = "Awaiting metallurgist / engineering review", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "TECHNICAL_REVIEW", StatusCode = "MANUFACTURE", StatusName = "Under Tooling Manufacture", Description = "Tooling / die manufacturing and press trial in progress", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "TECHNICAL_REVIEW", StatusCode = "PASS", StatusName = "Feasible (Passed)", Description = "Tooling, alloy, and BOM approved for production", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "TECHNICAL_REVIEW", StatusCode = "CONDITIONAL", StatusName = "Conditionally Approved", Description = "Approved with documented deviations or agreement", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "TECHNICAL_REVIEW", StatusCode = "FAIL", StatusName = "Infeasible (Failed)", Description = "Technically rejected; cannot manufacture as requested", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // BOM Statuses (BOM_STATUS group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "BOM_STATUS", StatusCode = "DRAFT", StatusName = "Draft", Description = "BOM revision in design / draft", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "BOM_STATUS", StatusCode = "APPROVED", StatusName = "Approved", Description = "BOM revision approved for production scheduling", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "BOM_STATUS", StatusCode = "OBSOLETE", StatusName = "Obsolete", Description = "BOM revision deprecated and superseded", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Production Order Statuses (PRODUCTION_ORDER group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_ORDER", StatusCode = "PENDING", StatusName = "Pending", Description = "Production order queued for planning review", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_ORDER", StatusCode = "DRAFT", StatusName = "Draft", Description = "Production order planned and draft", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_ORDER", StatusCode = "RELEASED", StatusName = "Released", Description = "Released to extrusion shop floor", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_ORDER", StatusCode = "IN_PROGRESS", StatusName = "In Progress", Description = "Actively extruding on press", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_ORDER", StatusCode = "COMPLETED", StatusName = "Completed", Description = "Manufacturing order completed", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_ORDER", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Production order cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Goods Receipt Statuses (GOODS_RECEIPT group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "GOODS_RECEIPT", StatusCode = "DRAFT", StatusName = "Draft", Description = "Inward delivery slip drafted", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "GOODS_RECEIPT", StatusCode = "RECEIVED", StatusName = "Received", Description = "Material verified and received", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "GOODS_RECEIPT", StatusCode = "PENDING_QA", StatusName = "Pending Quality Check", Description = "Awaiting incoming quality inspection before stock release", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "GOODS_RECEIPT", StatusCode = "PARTIAL_POSTED", StatusName = "Partially Accepted & Returned", Description = "Accepted quality released to stock; rejected qty routed to vendor return", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "GOODS_RECEIPT", StatusCode = "POSTED", StatusName = "Posted to Stock", Description = "Lots created and stock balances updated", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "GOODS_RECEIPT", StatusCode = "QA_REJECTED", StatusName = "Rejected by QA", Description = "Rejected during incoming QA; routed to supplier return", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "GOODS_RECEIPT", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Goods receipt cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Material Request Statuses (MATERIAL_REQUEST group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_REQUEST", StatusCode = "PENDING", StatusName = "Pending", Description = "Material request pending reservation", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_REQUEST", StatusCode = "DRAFT", StatusName = "Draft", Description = "Material request drafted", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_REQUEST", StatusCode = "SUBMITTED", StatusName = "Submitted", Description = "Submitted for review and approval", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_REQUEST", StatusCode = "APPROVED", StatusName = "Approved", Description = "Material request approved for store fulfillment", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_REQUEST", StatusCode = "PARTIALLY_ISSUED", StatusName = "Partially Issued", Description = "Partial quantity issued; balance pending", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_REQUEST", StatusCode = "COMPLETED", StatusName = "Completed", Description = "Material request fulfilled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_REQUEST", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Material request cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Material Issue Statuses (MATERIAL_ISSUE group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_ISSUE", StatusCode = "PENDING", StatusName = "Pending", Description = "Material issue queued", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_ISSUE", StatusCode = "DRAFT", StatusName = "Draft", Description = "Issue memo drafted", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_ISSUE", StatusCode = "ISSUED", StatusName = "Issued", Description = "Material issued and stock deducted", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_ISSUE", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Material issue cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Material Reservation Statuses (MATERIAL_RESERVATION group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_RESERVATION", StatusCode = "PENDING", StatusName = "Pending", Description = "Pending stock reservation", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_RESERVATION", StatusCode = "RESERVED", StatusName = "Reserved", Description = "Material reserved for production order", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_RESERVATION", StatusCode = "FULFILLED", StatusName = "Fulfilled", Description = "Reservation fulfilled upon material issue", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "MATERIAL_RESERVATION", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Reservation cancelled or released", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Lot Statuses (LOT_STATUS group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "LOT_STATUS", StatusCode = "ACTIVE", StatusName = "Active / Available", Description = "Lot is ready for issue and consumption", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "LOT_STATUS", StatusCode = "CONSUMED", StatusName = "Fully Consumed", Description = "Lot pieces have been fully consumed", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "LOT_STATUS", StatusCode = "HOLD", StatusName = "On Quality Hold", Description = "Lot held for metallurgy evaluation", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "LOT_STATUS", StatusCode = "RETURNED", StatusName = "Returned to Supplier", Description = "Lot returned to vendor due to non-conformance", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "LOT_STATUS", StatusCode = "SCRAPPED", StatusName = "Scrapped / Condemned", Description = "Lot scrapped due to quality failure", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Quality Check Statuses (QUALITY group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "QUALITY", StatusCode = "PENDING", StatusName = "Pending Inspection", Description = "Queued for incoming or die quality inspection", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "QUALITY", StatusCode = "IN_PROGRESS", StatusName = "Inspection In Progress", Description = "Testing / lab evaluation or staggered release in progress", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "QUALITY", StatusCode = "PASSED", StatusName = "Passed / Approved", Description = "100% quality approved and released", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "QUALITY", StatusCode = "PARTIAL_PASS", StatusName = "Partially Approved (With Return)", Description = "Accepted portion released; rejected portion returned to supplier", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "QUALITY", StatusCode = "CONDITIONAL", StatusName = "Conditionally Approved", Description = "Approved under documented engineering/management deviation", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "QUALITY", StatusCode = "REJECTED", StatusName = "Rejected / Non-Conformance", Description = "Quality rejected; routed to supplier return or die rework", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Inward Return Statuses (INWARD_RETURN group)
            new() { BranchId = defaultBranch.Id, StatusGroup = "INWARD_RETURN", StatusCode = "DRAFT", StatusName = "Return Draft", Description = "Return / debit advice created from QA rejection", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "INWARD_RETURN", StatusCode = "APPROVED", StatusName = "Approved for Dispatch", Description = "Supplier return authorized for gate-out", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "INWARD_RETURN", StatusCode = "DISPATCHED", StatusName = "Dispatched to Supplier", Description = "Rejected material handed over to outbound transport", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "INWARD_RETURN", StatusCode = "REPLACED", StatusName = "Replaced / Settled", Description = "Supplier replacement received or credit note settled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "INWARD_RETURN", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Return note cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Module 07: Production Operation Statuses
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_OPERATION", StatusCode = "NOT_STARTED", StatusName = "Not Started", Description = "Operation queued and awaiting start", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_OPERATION", StatusCode = "IN_PROGRESS", StatusName = "In Progress", Description = "Operation currently running on shop floor", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_OPERATION", StatusCode = "PARTIALLY_COMPLETED", StatusName = "Partially Completed", Description = "Partial batch/material completed; downstream can proceed", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_OPERATION", StatusCode = "HOLD", StatusName = "On Hold", Description = "Operation paused or on quality/tooling hold", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_OPERATION", StatusCode = "COMPLETED", StatusName = "Completed", Description = "Operation finished", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_OPERATION", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Operation cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Module 07: Job Card Statuses
            new() { BranchId = defaultBranch.Id, StatusGroup = "JOB_CARD", StatusCode = "DRAFT", StatusName = "Draft", Description = "Job card drafted", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "JOB_CARD", StatusCode = "ASSIGNED", StatusName = "Assigned", Description = "Job card assigned to operator", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "JOB_CARD", StatusCode = "IN_PROGRESS", StatusName = "In Progress", Description = "Job card execution in progress", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "JOB_CARD", StatusCode = "PARTIALLY_COMPLETED", StatusName = "Partially Completed", Description = "Partial operation execution completed", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "JOB_CARD", StatusCode = "COMPLETED", StatusName = "Completed", Description = "Job card completed", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "JOB_CARD", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Job card cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Module 07: Billet Heating Charge Statuses
            new() { BranchId = defaultBranch.Id, StatusGroup = "BILLET_HEATING", StatusCode = "DRAFT", StatusName = "Draft", Description = "Heating charge planned", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "BILLET_HEATING", StatusCode = "HEATING", StatusName = "Heating", Description = "Billets heating in furnace", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "BILLET_HEATING", StatusCode = "SOAKED", StatusName = "Soaked / Ready", Description = "Target temperature & soak time achieved", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "BILLET_HEATING", StatusCode = "COMPLETED", StatusName = "Completed", Description = "Billet charge consumed in extrusion", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "BILLET_HEATING", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Heating charge cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Module 07: Extrusion Run Statuses
            new() { BranchId = defaultBranch.Id, StatusGroup = "EXTRUSION_RUN", StatusCode = "DRAFT", StatusName = "Draft", Description = "Extrusion run scheduled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "EXTRUSION_RUN", StatusCode = "RUNNING", StatusName = "Running", Description = "Press extrusion run in progress", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "EXTRUSION_RUN", StatusCode = "HOLD", StatusName = "On Hold", Description = "Extrusion run paused", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "EXTRUSION_RUN", StatusCode = "COMPLETED", StatusName = "Completed", Description = "Extrusion run completed", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "EXTRUSION_RUN", StatusCode = "CANCELLED", StatusName = "Cancelled", Description = "Extrusion run cancelled", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Module 07: Production Batch Statuses
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_BATCH", StatusCode = "WIP", StatusName = "Work In Progress", Description = "Batch currently in WIP processing", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_BATCH", StatusCode = "QUALITY_HOLD", StatusName = "Quality Hold", Description = "Batch held for QA inspection", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_BATCH", StatusCode = "RELEASED", StatusName = "Released", Description = "Batch cleared and released", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_BATCH", StatusCode = "COMPLETED", StatusName = "Completed", Description = "Batch finished", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_BATCH", StatusCode = "SCRAPPED", StatusName = "Scrapped", Description = "Batch scrapped", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },

            // Module 07: Production Output Statuses
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_OUTPUT", StatusCode = "PENDING", StatusName = "Pending", Description = "Pending output/inspection from cutting", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_OUTPUT", StatusCode = "STAGED", StatusName = "Staged", Description = "Output staged at machine/bay", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_OUTPUT", StatusCode = "POSTED", StatusName = "Posted", Description = "Output posted to batch/inventory", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, StatusGroup = "PRODUCTION_OUTPUT", StatusCode = "HOLD", StatusName = "On Hold", Description = "Output on quality hold", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now }
        };

        var allActiveBranches = await context.Branch.Where(c => !c.IsDelete).ToListAsync();
        foreach (var comp in allActiveBranches)
        {
            foreach (var defStatus in defaultStatuses)
            {
                var matched = existingStatuses.FirstOrDefault(s =>
                    s.BranchId == comp.Id &&
                    string.Equals(s.StatusGroup, defStatus.StatusGroup, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(s.StatusCode, defStatus.StatusCode, StringComparison.OrdinalIgnoreCase));

                if (matched == null)
                {
                    await context.StatusMaster.AddAsync(new StatusMaster
                    {
                        BranchId = comp.Id,
                        StatusGroup = defStatus.StatusGroup,
                        StatusCode = defStatus.StatusCode,
                        StatusName = defStatus.StatusName,
                        Description = defStatus.Description,
                        IsActive = defStatus.IsActive,
                        IsDelete = defStatus.IsDelete,
                        CreatedBy = 1,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = 1,
                        UpdatedOn = DateTime.Now
                    });
                }
            }
        }
        await context.SaveChangesAsync();

        // 12. Seed Units of Measure (for all active branches)
        foreach (var comp in allActiveBranches)
        {
            await SeedStandardUomsForBranchAsync(context, comp.Id);
        }

        // 13. Seed Machine Types (only if not present)
        var existingMachineTypes = await context.MachineType.ToListAsync();
        var defaultMachineTypes = new List<MachineType>
        {
            new() { BranchId = defaultBranch.Id, MachineTypeCode = "EXTRUSION", MachineTypeName = "Extrusion Press", Description = "Hydraulic aluminium extrusion press line", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, MachineTypeCode = "AGING", MachineTypeName = "Aging Oven", Description = "Artificial thermal aging furnace for aluminium profiles", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, MachineTypeCode = "ANODIZING", MachineTypeName = "Anodizing Plant Line", Description = "Surface treatment anodizing dip line", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new() { BranchId = defaultBranch.Id, MachineTypeCode = "POWDER", MachineTypeName = "Powder Coating Plant", Description = "Electrostatic powder coating and curing conveyor", IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now }
        };

        foreach (var defMt in defaultMachineTypes)
        {
            var matched = existingMachineTypes.FirstOrDefault(mt => string.Equals(mt.MachineTypeCode, defMt.MachineTypeCode, StringComparison.OrdinalIgnoreCase));
            if (matched == null)
            {
                await context.MachineType.AddAsync(defMt);
            }
        }
        await context.SaveChangesAsync();

        // 14. Seed Default Quality Defect Reason Codes (per active branch, branch-wide PlantId = null)
        var existingReasons = await context.ReasonCode.ToListAsync();
        var reasonTemplates = new List<(string Type, string Code, string Name, string Desc)>
        {
            ("INWARD_QA", "ALLOY_MISMATCH", "Chemical / Alloy Out of Spec", "Spectrometer or MTC alloy composition out of AA tolerance"),
            ("INWARD_QA", "DIM_VARIATION", "Diameter / Length Out of Spec", "Billet diameter or cut length outside press container tolerance"),
            ("INWARD_QA", "CRACK_POROSITY", "Cracks / Internal Porosity (UT Fail)", "Ultrasonic test failure, surface cracks, or piping defect"),
            ("INWARD_QA", "SURFACE_DEFECT", "Heavy Oxide / Oil / Moisture", "Contaminated billet surface unsafe for preheating"),
            ("INWARD_QA", "NO_MTC", "Missing / Invalid Test Certificate", "Mill Test Certificate missing or mismatched with heat number"),
            ("INWARD_QA", "PKG_DAMAGED", "Damaged / Defective Packaging", "Damaged, wet, or wrong specification packing material"),
            ("DIE_QA", "HARDNESS_OOS", "Die Hardness (HRC) Out of Spec", "H13 heat treatment hardness outside 46-50 HRC specification"),
            ("DIE_QA", "CMM_CAVITY_ERR", "CMM Aperture / Cavity Deviation", "Aperture dimensions exceed profile drawing tolerances"),
            ("DIE_QA", "BEARING_RELIEF_ERR", "Bearing Land / Relief Error", "Bearing length, choke, or relief angle out of blueprint spec"),
            ("DIE_QA", "UT_CRACK_DIE", "Steel Block Subsurface Crack", "Ultrasonic flaw or EDM stress crack detected on die block"),
            ("DIE_QA", "NITRIDING_DEFECT", "Nitriding Case Depth Defective", "Insufficient or peeling nitrided layer"),
            ("DIE_QA", "WALL_THICKNESS_ERR", "Trial Profile Wall / Surface Defect", "First-off trial sample failed wall thickness or surface die lines")
        };

        foreach (var comp in allActiveBranches)
        {
            foreach (var r in reasonTemplates)
            {
                var matched = existingReasons.FirstOrDefault(x =>
                    x.BranchId == comp.Id &&
                    string.Equals(x.Code, r.Code, StringComparison.OrdinalIgnoreCase));

                if (matched == null)
                {
                    await context.ReasonCode.AddAsync(new ReasonCode
                    {
                        BranchId = comp.Id,
                        PlantId = null,
                        ReasonType = r.Type,
                        Code = r.Code,
                        ReasonName = r.Name,
                        Description = r.Desc,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = 1,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = 1,
                        UpdatedOn = DateTime.Now
                    });
                }
            }
        }
        await context.SaveChangesAsync();
        await EnsureProductionFormsAsync(context);
    }

    private static async Task EnsureProductionFormsAsync(ApplicationDbContext context)
    {
        (string Name, string Icon)[] registerDefs =
        [
            ("Work in progress", "bi bi-diagram-3"),
            ("Ageing", "bi bi-thermometer-high"),
            ("Quality", "bi bi-shield-check"),
            ("Finishing", "bi bi-palette"),
            ("Packing", "bi bi-box-seam"),
            ("Foundry", "bi bi-fire")
        ];
        for (int index = 0; index < registerDefs.Length; index++)
        {
            int module = 8 + index;
            var url = $"/production/registers/{module}";
            var form = await context.Forms.SingleOrDefaultAsync(item => item.FormUrl == url);
            if (form == null)
            {
                // Keep register permission stubs hidden from the sidebar (dedicated module menus already exist).
                form = new Forms
                {
                    FormCode = $"PRODUCTION_M{module:00}",
                    FormName = registerDefs[index].Name,
                    FormUrl = url,
                    MenuIconClass = registerDefs[index].Icon,
                    IsView = true,
                    ShowInMenu = false,
                    DisplayIndex = 100 + module
                };
                context.Forms.Add(form);
                await context.SaveChangesAsync();
            }
            else
            {
                form.ShowInMenu = false;
                if (string.IsNullOrWhiteSpace(form.MenuIconClass))
                    form.MenuIconClass = registerDefs[index].Icon;
            }
            var rules = module == 8 ? new[] { "VIEW", "RECEIVE" } : new[] { "VIEW" };
            foreach (var code in rules)
            {
                if (await context.FormBusinessRules.AsNoTracking().AnyAsync(rule => rule.FormId == form.Id && rule.RulesCode == code))
                    continue;
                context.FormBusinessRules.Add(new FormBusinessRules { FormId = form.Id, Rules = code, RulesCode = code });
            }
        }
        await context.SaveChangesAsync();
    }
    public static async Task SeedStandardUomsForBranchAsync(ApplicationDbContext context, int branchId)
    {
        if (branchId <= 0) return;

        var existingUoms = await context.Uom
            .Where(u => u.BranchId == branchId && !u.IsDelete)
            .ToListAsync();

        var standardCatalog = new List<(string Code, string Name, string Category, bool IsBase, decimal Factor)>
        {
            // WEIGHT
            ("KG", "Kilogram", "WEIGHT", true, 1.0m),
            ("MT", "Metric Ton", "WEIGHT", false, 1000.0m),
            ("QTL", "Quintal", "WEIGHT", false, 100.0m),
            ("G", "Gram", "WEIGHT", false, 0.001m),
            ("LBS", "Pound", "WEIGHT", false, 0.453592m),

            // LENGTH
            ("MTR", "Meter", "LENGTH", true, 1.0m),
            ("MM", "Millimeter", "LENGTH", false, 0.001m),
            ("CM", "Centimeter", "LENGTH", false, 0.01m),
            ("FT", "Feet", "LENGTH", false, 0.3048m),
            ("INCH", "Inch", "LENGTH", false, 0.0254m),

            // QUANTITY
            ("PCS", "Pieces", "QUANTITY", true, 1.0m),
            ("NOS", "Numbers", "QUANTITY", false, 1.0m),
            ("DOZ", "Dozen", "QUANTITY", false, 12.0m),
            ("BDL", "Bundle", "QUANTITY", false, 10.0m),
            ("BOX", "Box", "QUANTITY", false, 100.0m),

            // AREA
            ("SQM", "Square Meter", "AREA", true, 1.0m),
            ("SQFT", "Square Feet", "AREA", false, 0.092903m),

            // VOLUME
            ("LTR", "Liter", "VOLUME", true, 1.0m),
            ("ML", "Milliliter", "VOLUME", false, 0.001m),

            // TIME
            ("HR", "Hour", "TIME", true, 1.0m),
            ("MIN", "Minute", "TIME", false, 0.016667m)
        };

        bool hasChanges = false;
        foreach (var item in standardCatalog)
        {
            var matched = existingUoms.FirstOrDefault(u => string.Equals(u.UomCode, item.Code, StringComparison.OrdinalIgnoreCase));
            if (matched == null)
            {
                await context.Uom.AddAsync(new Uom
                {
                    BranchId = branchId,
                    UomCode = item.Code,
                    UomName = item.Name,
                    UomCategory = item.Category,
                    IsBaseUnit = item.IsBase,
                    ConversionFactorToBase = item.Factor,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = 1,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.Now
                });
                hasChanges = true;
            }
        }

        if (hasChanges)
        {
            await context.SaveChangesAsync();
        }
    }
}
