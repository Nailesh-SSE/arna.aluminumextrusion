using Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Queries;
using Arna.Aluminium.Extrusion.Application.AccessControl.Users.Queries;
using Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Commands;
using Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;
using BranchEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;
using RoleEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Role;
using UsersEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Users;
using UsersInRoleEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.UsersInRole;

namespace Arna.Aluminium.Extrusion.Test.AccessControl;

public class CompanyAndRemarkTests
{
    [Fact]
    public async Task Company_Crud_ShouldEnforceUniqueCodeAndDeleteProtection()
    {
        using var db = await TestDbContextFactory.CreateAsync();

        // Create
        var createRes = await new CreateCompanyCommandHandler(db).Handle(new CreateCompanyCommand(new CreateCompanyDto
        {
            CompanyCode = "HO-WEST",
            CompanyName = "West Region HO",
            Description = "Western regional central office",
            Address1 = "SG Highway",
            City = "Ahmedabad",
            StateId = 1,
            Country = "India",
            Pincode = "380015",
            ContactPerson = "Rajesh Mehta",
            PhoneNo = "9876543210",
            Email = "west.ho@arna.com",
            IsActive = true,
            CreatedBy = 1
        }), CancellationToken.None);
        Assert.True(createRes.IsSuccess, createRes.Message);

        // Missing required fields rejected
        var missingRes = await new CreateCompanyCommandHandler(db).Handle(new CreateCompanyCommand(new CreateCompanyDto
        {
            CompanyCode = "HO-EMPTY",
            CompanyName = "Incomplete HO",
            CreatedBy = 1
        }), CancellationToken.None);
        Assert.False(missingRes.IsSuccess);

        // Duplicate code rejected
        var dupRes = await new CreateCompanyCommandHandler(db).Handle(new CreateCompanyCommand(new CreateCompanyDto
        {
            CompanyCode = "ho-west",
            CompanyName = "Duplicate HO",
            Description = "Dup",
            City = "Ahmedabad",
            Country = "India",
            Pincode = "380015",
            ContactPerson = "Test",
            PhoneNo = "9876543210",
            Email = "dup@arna.com",
            CreatedBy = 1
        }), CancellationToken.None);
        Assert.False(dupRes.IsSuccess);

        // Update
        var updRes = await new UpdateCompanyCommandHandler(db).Handle(new UpdateCompanyCommand(new UpdateCompanyDto
        {
            Id = createRes.Data,
            CompanyCode = "HO-WEST",
            CompanyName = "Western Region Company",
            Description = "Updated regional central office",
            Address1 = "Ring Road",
            City = "Surat",
            StateId = 1,
            Country = "India",
            Pincode = "395002",
            ContactPerson = "Rajesh Mehta",
            PhoneNo = "9876543211",
            Email = "west.ho@arna.com",
            IsActive = true,
            UpdatedBy = 1
        }), CancellationToken.None);
        Assert.True(updRes.IsSuccess);

        // Link branch -> delete must be blocked
        var comp = await db.Branch.FirstAsync();
        comp.CompanyId = createRes.Data;
        await db.SaveChangesAsync();

        var blockedDel = await new DeleteCompanyCommandHandler(db).Handle(new DeleteCompanyCommand(createRes.Data, 1), CancellationToken.None);
        Assert.False(blockedDel.IsSuccess);

        // Unlink branch -> delete succeeds
        comp.CompanyId = null;
        await db.SaveChangesAsync();

        var okDel = await new DeleteCompanyCommandHandler(db).Handle(new DeleteCompanyCommand(createRes.Data, 1), CancellationToken.None);
        Assert.True(okDel.IsSuccess);
    }

    [Fact]
    public async Task Login_CompanyUser_ShouldSeeOnlyBranchesInAssignedCompany()
    {
        using var db = await TestDbContextFactory.CreateAsync();

        var ho1 = new Company { CompanyCode = "HO-1", CompanyName = "North HO", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        var ho2 = new Company { CompanyCode = "HO-2", CompanyName = "South HO", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.Company.AddRange(ho1, ho2);
        await db.SaveChangesAsync();

        var compA = await db.Branch.FirstAsync(); // Id = 1
        compA.CompanyId = ho1.Id;
        var compB = new BranchEntity { Name = "Branch B", CompanyId = ho1.Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        var compC = new BranchEntity { Name = "Branch C", CompanyId = ho2.Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.Branch.AddRange(compB, compC);
        await db.SaveChangesAsync();

        var roleHo = new RoleEntity { RoleName = "CompanyManager", RoleLevel = 2, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.Role.Add(roleHo);
        await db.SaveChangesAsync();

        var hoUser = new UsersEntity
        {
            UserName = "ho1_user",
            Password = "pw",
            FirstName = "HO",
            LastName = "Manager",
            EmailId = "ho1@arna.com",
            IsGlobal = false,
            CompanyId = ho1.Id,
            BranchId = compA.Id,
            UserTypeId = roleHo.Id,
            IsLoginAllowed = true,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        db.Users.Add(hoUser);
        await db.SaveChangesAsync();

        db.UsersInRole.Add(new UsersInRoleEntity
        {
            UserId = hoUser.Id,
            RoleId = roleHo.Id,
            CompanyId = ho1.Id,
            BranchId = compA.Id,
            AccessScope = Domain.Enums.AccessScope.Company,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        });
        await db.SaveChangesAsync();

        var login = await new CheckLoginUserQueryHandler(db).Handle(new CheckLoginUserQuery("ho1_user", "pw"), CancellationToken.None);
        Assert.NotNull(login);
        Assert.False(login!.IsGlobal);
        Assert.Equal(Share.Enums.AccessScope.Company, login.AccessScope);
        Assert.Equal(ho1.Id, login.CompanyId);
        Assert.Contains(compA.Id, login.AllowedBranchIds);
        Assert.Contains(compB.Id, login.AllowedBranchIds);
        Assert.DoesNotContain(compC.Id, login.AllowedBranchIds);
        Assert.Equal(2, login.AvailableBranches.Count);

        // Global admin still sees all 3 branches
        var globalLogin = await new CheckLoginUserQueryHandler(db).Handle(new CheckLoginUserQuery("admin", "admin"), CancellationToken.None);
        Assert.NotNull(globalLogin);
        Assert.True(globalLogin!.IsGlobal);
        Assert.True(globalLogin.AvailableBranches.Count >= 3);
    }

    [Fact]
    public async Task EntityRemarks_ShouldEnforceScopeIsolationAndPreserveHistory()
    {
        using var db = await TestDbContextFactory.CreateAsync();

        var ho1 = new Company { CompanyCode = "HO-R1", CompanyName = "HO One", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        var ho2 = new Company { CompanyCode = "HO-R2", CompanyName = "HO Two", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.Company.AddRange(ho1, ho2);
        await db.SaveChangesAsync();

        var compA = await db.Branch.FirstAsync(); // Id = 1
        compA.CompanyId = ho1.Id;
        var compB = new BranchEntity { Name = "Other HO Branch", CompanyId = ho2.Id, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.Branch.Add(compB);
        await db.SaveChangesAsync();

        var plantB1 = new PlantEntity { BranchId = compB.Id, PlantCode = "PB1", PlantName = "Plant B1", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.Plant.Add(plantB1);
        await db.SaveChangesAsync();

        var ho1User = new UsersEntity { UserName = "ho1_rem", Password = "pw", FirstName = "H1", LastName = "U", EmailId = "h1@x.com", CompanyId = ho1.Id, BranchId = null, UserTypeId = 2, IsGlobal = false, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        var plantA1User = new UsersEntity { UserName = "pa1_rem", Password = "pw", FirstName = "P1", LastName = "U", EmailId = "p1@x.com", BranchId = compA.Id, PlantId = 1, UserTypeId = 2, IsGlobal = false, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.Users.AddRange(ho1User, plantA1User);
        await db.SaveChangesAsync();

        var custA = new Arna.Aluminium.Extrusion.Domain.Entities.Core.Customer { BranchId = compA.Id, CustomerCode = "C-REM-A", BusinessName = "Rem Cust A", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.Customer.Add(custA);
        await db.SaveChangesAsync();
        var addrA = new Arna.Aluminium.Extrusion.Domain.Entities.Core.CustomerDeliveryAddress { BranchId = compA.Id, CustomerId = custA.Id, Address = "Addr", City = "Ahmedabad", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.CustomerDeliveryAddress.Add(addrA);
        await db.SaveChangesAsync();
        var so100 = new Arna.Aluminium.Extrusion.Domain.Entities.Core.SalesOrder { BranchId = compA.Id, PlantId = 1, OrderNo = "SO-REM-100", CustomerId = custA.Id, ShipToAddressId = addrA.Id, OrderDate = DateTime.UtcNow, StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        db.SalesOrder.Add(so100);
        await db.SaveChangesAsync();

        // Append two remarks on SalesOrder in Branch A / Plant 1
        var r1 = await new CreateEntityRemarkCommandHandler(db).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            RemarkText = "First remark from Plant 1",
            UserId = plantA1User.Id,
            BranchId = compA.Id,
            PlantId = 1,
            ModuleName = "SalesOrder",
            EntityName = "SalesOrder",
            EntityId = so100.Id,
            RemarkType = "GENERAL"
        }), CancellationToken.None);
        var r2 = await new CreateEntityRemarkCommandHandler(db).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            RemarkText = "Approval remark from HO1",
            UserId = ho1User.Id,
            BranchId = compA.Id,
            PlantId = 1,
            ModuleName = "SalesOrder",
            EntityName = "SalesOrder",
            EntityId = so100.Id,
            RemarkType = "APPROVAL"
        }), CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        // HO1 user cannot log remark in HO2 branch
        var crossHoCreate = await new CreateEntityRemarkCommandHandler(db).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            RemarkText = "Unauthorized remark",
            UserId = ho1User.Id,
            BranchId = compB.Id,
            PlantId = plantB1.Id,
            ModuleName = "SalesOrder",
            EntityName = "SalesOrder",
            EntityId = so100.Id
        }), CancellationToken.None);
        Assert.False(crossHoCreate.IsSuccess);

        // Plant A1 user cannot log remark in Plant 2
        var crossPlantCreate = await new CreateEntityRemarkCommandHandler(db).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            RemarkText = "Unauthorized plant remark",
            UserId = plantA1User.Id,
            BranchId = compA.Id,
            PlantId = 2,
            ModuleName = "SalesOrder",
            EntityName = "SalesOrder",
            EntityId = so100.Id
        }), CancellationToken.None);
        Assert.False(crossPlantCreate.IsSuccess);

        // Reassign compA to ho2 — historical remarks must STILL keep snapshot ho1.Id!
        compA.CompanyId = ho2.Id;
        await db.SaveChangesAsync();

        var ho1Remarks = await new GetEntityRemarksQueryHandler(db).Handle(new GetEntityRemarksQuery(
            "SalesOrder", so100.Id, ScopeCompanyId: ho1.Id, IsCompanyScoped: true, AllowedBranchIds: new List<int> { compA.Id }, EntityName: "SalesOrder"), CancellationToken.None);
        Assert.Equal(2, ho1Remarks.Count);
        Assert.All(ho1Remarks, x => Assert.Equal(ho1.Id, x.CompanyId));

        // HO2 cannot read HO1-snapshotted remarks
        var ho2Remarks = await new GetEntityRemarksQueryHandler(db).Handle(new GetEntityRemarksQuery(
            "SalesOrder", so100.Id, ScopeCompanyId: ho2.Id, IsCompanyScoped: true, EntityName: "SalesOrder"), CancellationToken.None);
        Assert.Empty(ho2Remarks);

        // Global sees all remarks via paged query
        var globalPaged = await new GetPagedEntityRemarksQueryHandler(db).Handle(new GetPagedEntityRemarksQuery(
            new PagedQueryRequest(1, 25), IsGlobal: true), CancellationToken.None);
        Assert.Equal(2, globalPaged.TotalCount);

        // Verify metadata (UserName, CompanyName, BranchName, PlantName) and newest-first ordering for textarea display
        var latest = ho1Remarks.First();
        Assert.Equal("Approval remark from HO1", latest.RemarkText);
        Assert.Equal("APPROVAL", latest.RemarkType);
        Assert.Equal("HO One", latest.CompanyName);
        Assert.Equal(compA.Name, latest.BranchName);
        Assert.Equal("Ahmedabad Main Works", latest.PlantName);
        Assert.Equal("H1 U", latest.UserName);
    }
}
