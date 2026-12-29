using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Test.Common;

public static class TestDbContextFactory
{
    public static async Task<ApplicationDbContext> CreateAsync(string dbName = "")
    {
        if (string.IsNullOrEmpty(dbName))
            dbName = Guid.NewGuid().ToString();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        var context = new ApplicationDbContext(options);

        // 1. Branch
        var branch = new Branch
        {
            Id = 1,
            Name = "Arna Aluminium Extrusions Pvt Ltd",
            GSTNo = "24AABCA1234F1Z5",
            City = "Ahmedabad",
            StateId = 1,
            Pincode = "382445",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Branch.Add(branch);

        // 2. State
        var state = new State
        {
            Id = 1,
            BranchId = 1,
            StateCode = "24",
            StateName = "Gujarat",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.State.Add(state);

        // 3. Plant
        var plant1 = new Plant
        {
            Id = 1,
            BranchId = 1,
            PlantCode = "PLT-01",
            PlantName = "Ahmedabad Main Works",
            Address1 = "Plot 101, GIDC Vatva",
            City = "Ahmedabad",
            StateId = 1,
            Pincode = "382445",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        var plant2 = new Plant
        {
            Id = 2,
            BranchId = 1,
            PlantCode = "PLT-02",
            PlantName = "Sanand Unit",
            Address1 = "Plot 45, GIDC Sanand",
            City = "Sanand",
            StateId = 1,
            Pincode = "382445",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Plant.AddRange(plant1, plant2);

        // 4. Role
        var roleSuperAdmin = new Role
        {
            Id = 1,
            BranchId = null,
            RoleName = "SuperAdmin",
            RoleLevel = 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        var roleAdmin = new Role
        {
            Id = 2,
            BranchId = 1,
            RoleName = "Admin",
            RoleLevel = 3,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Role.AddRange(roleSuperAdmin, roleAdmin);

        // 5. Users
        var userAdmin = new Users
        {
            Id = 1,
            BranchId = 1,
            UserName = "admin",
            FirstName = "System",
            LastName = "Admin",
            EmailId = "admin@arnaextrusion.com",
            Password = "admin",
            UserTypeId = 1,
            UserType = "SuperAdmin",
            IsGlobal = true,
            IsLoginAllowed = true,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Users.Add(userAdmin);

        // 6. UsersInRole
        var userInRole = new UsersInRole
        {
            Id = 1,
            UserId = 1,
            RoleId = 1,
            BranchId = 1,
            AccessScope = Domain.Enums.AccessScope.Branch,
            PlantIds = null,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.UsersInRole.Add(userInRole);

        // 7. Forms
        var formRoute = new Forms
        {
            Id = 1,
            FormCode = "ROUTE",
            FormName = "Process Route Builder",
            FormUrl = "/processroute",
            ShowInMenu = true,
            IsAddEdit = true,
            IsView = true,
            DisplayIndex = 1,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Forms.Add(formRoute);

        // 8. FormBusinessRules
        var ruleView = new FormBusinessRules
        {
            Id = 1,
            FormId = 1,
            Rules = "VIEW Process Route",
            RulesCode = "VIEW",
            RulesValue = true,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        var ruleAdd = new FormBusinessRules
        {
            Id = 2,
            FormId = 1,
            Rules = "ADD Process Route",
            RulesCode = "ADD",
            RulesValue = true,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.FormBusinessRules.AddRange(ruleView, ruleAdd);

        // 9. FormRulesPermission
        var permView = new FormRulesPermission
        {
            Id = 1,
            RoleId = 1,
            FormId = 1,
            FormRulesId = 1,
            IsAllowRules = true,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.FormRulesPermission.Add(permView);

        // 10. Configuration
        var config = new Configuration
        {
            Id = 1,
            BranchId = 1,
            Configkey = "PAGE_SIZE",
            ConfigName = "Default Grid Page Size",
            ConfigValue = "10",
            Description = "Default rows per page in grids",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Configuration.Add(config);

        // 14. Uom
        var uomKg = new Uom
        {
            Id = 1,
            BranchId = 1,
            UomCode = "KG",
            UomName = "Kilogram",
            UomCategory = "WEIGHT",
            IsBaseUnit = true,
            ConversionFactorToBase = 1.0m,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Uom.Add(uomKg);

        // 15. StatusMaster
        var statusActive = new StatusMaster
        {
            Id = 5,
            BranchId = 1,
            StatusGroup = "ROUTE",
            StatusCode = "ACTIVE",
            StatusName = "Active / Approved",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        var statusDraft = new StatusMaster
        {
            Id = 6,
            BranchId = 1,
            StatusGroup = "ROUTE",
            StatusCode = "DRAFT",
            StatusName = "Draft / In Design",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        var statusObsolete = new StatusMaster
        {
            Id = 7,
            BranchId = 1,
            StatusGroup = "ROUTE",
            StatusCode = "OBSOLETE",
            StatusName = "Obsolete / Deprecated",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.StatusMaster.AddRange(statusActive, statusDraft, statusObsolete);

        // 16. ReasonCode
        var reason = new ReasonCode
        {
            Id = 1,
            BranchId = 1,
            PlantId = 1,
            ReasonType = "SCRAP",
            Code = "DIE_LINES",
            ReasonName = "Surface friction defect from die wear",
            Description = "Die bearing scratch",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.ReasonCode.Add(reason);

        // 17. ProcessMaster
        var procBilletHeat = new ProcessMaster
        {
            Id = 1,
            BranchId = 1,
            ProcessCode = "PROC-BLT-HEAT",
            ProcessName = "Billet Pre-Heating",
            ProcessCategory = "Extrusion",
            IsQualityRelevant = false,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        var procExtrusion = new ProcessMaster
        {
            Id = 2,
            BranchId = 1,
            ProcessCode = "PROC-EXTR-PRESS",
            ProcessName = "Extrusion Pressing",
            ProcessCategory = "Extrusion",
            IsQualityRelevant = true,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.ProcessMaster.AddRange(procBilletHeat, procExtrusion);

        // 18. MachineType
        var machineType = new MachineType
        {
            Id = 1,
            BranchId = 1,
            MachineTypeCode = "MTYPE-EXTR-PRESS",
            MachineTypeName = "Extrusion Press",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.MachineType.Add(machineType);

        // 19. Machine
        var machine = new Machine
        {
            Id = 1,
            BranchId = 1,
            PlantId = 1,
            MachineCode = "EXTR-PRS-1800T",
            MachineName = "1800-Ton Direct Extrusion Press",
            MachineTypeId = 1,
            StatusId = 5,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Machine.Add(machine);

        // 20. MachineProcessMapping
        var mapping = new MachineProcessMapping
        {
            Id = 1,
            BranchId = 1,
            MachineId = 1,
            ProcessId = 2,
            IsDefaultProcess = true,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.MachineProcessMapping.Add(mapping);

        // 23. Warehouse
        var warehouse = new Warehouse
        {
            Id = 1,
            BranchId = 1,
            PlantId = 1,
            WarehouseCode = "WH-BILLET-01",
            WarehouseName = "Raw Billet Log Yard",
            WarehouseType = "Raw Materials",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Warehouse.Add(warehouse);

        // 24. WarehouseLocation
        var location = new WarehouseLocation
        {
            Id = 1,
            WarehouseId = 1,
            LocationCode = "BAY-A1",
            LocationName = "Billet Staging Bay A1",
            LocationType = "Bay",
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.WarehouseLocation.Add(location);

        await context.SaveChangesAsync();
        return context;
    }
}
