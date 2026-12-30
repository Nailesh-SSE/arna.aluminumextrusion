using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Queries;
using Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Enums;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Test.Common;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.AccessControl;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using BranchEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using SalesOrderEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.SalesOrder;

namespace Arna.Aluminium.Extrusion.Test.AccessControl;

public class OrgScopeAllOptionsTests
{
    private static HttpRequest BuildRequest(Dictionary<string, string> headers, IServiceProvider? services = null)
    {
        var context = new DefaultHttpContext();
        if (services != null) context.RequestServices = services;
        foreach (var kv in headers)
            context.Request.Headers[kv.Key] = kv.Value;
        return context.Request;
    }

    [Fact]
    public async Task GetBranchIdsByCompanyQuery_ReturnsOnlyMatchingNonDeletedBranches()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        db.Company.AddRange(
            new Company { Id = 10, CompanyCode = "C1", CompanyName = "Company 1", IsActive = true, IsDelete = false },
            new Company { Id = 20, CompanyCode = "C2", CompanyName = "Company 2", IsActive = true, IsDelete = false });
        db.Branch.AddRange(
            new BranchEntity { Id = 101, Name = "B1", CompanyId = 10, IsActive = true, IsDelete = false },
            new BranchEntity { Id = 102, Name = "B2", CompanyId = 10, IsActive = true, IsDelete = false },
            new BranchEntity { Id = 103, Name = "B3-Del", CompanyId = 10, IsActive = true, IsDelete = true },
            new BranchEntity { Id = 201, Name = "B4", CompanyId = 20, IsActive = true, IsDelete = false });
        await db.SaveChangesAsync();

        var handler = new GetBranchIdsByCompanyQueryHandler(db);
        var c1 = await handler.Handle(new GetBranchIdsByCompanyQuery(10), CancellationToken.None);
        var cUnknown = await handler.Handle(new GetBranchIdsByCompanyQuery(99), CancellationToken.None);
        var cZero = await handler.Handle(new GetBranchIdsByCompanyQuery(0), CancellationToken.None);

        Assert.Equal(new[] { 101, 102 }, c1.OrderBy(x => x).ToArray());
        Assert.Empty(cUnknown);
        Assert.Empty(cZero);
    }

    [Fact]
    public void ResolveScope_AllowsAllOptions_AndEnforcesTenantBoundaries()
    {
        // Global user: All Companies / All Branches / All Plants
        var globalAll = BuildRequest(new() { ["X-Is-Global"] = "true", ["X-Branch-Id"] = "0", ["X-Plant-Id"] = "0" });
        Assert.Equal((0, 0), globalAll.ResolveScope());

        // Global user: Company 1, Branch 2, All Plants
        var globalBranchAllPlants = BuildRequest(new() { ["X-Is-Global"] = "true", ["X-Company-Id"] = "1", ["X-Branch-Id"] = "2" });
        Assert.Equal((2, 0), globalBranchAllPlants.ResolveScope());

        // Company-scoped user: All Branches / All Plants must NOT collapse to First()
        var compHeaders = new Dictionary<string, string>
        {
            ["X-Is-Global"] = "false",
            ["X-Access-Scope"] = "3",
            ["X-Company-Id"] = "1",
            ["X-Branch-Id"] = "0",
            ["X-Allowed-Branch-Ids"] = "2,3",
            ["X-Allowed-Plant-Ids"] = "3,4,5"
        };
        var compAll = BuildRequest(compHeaders);
        Assert.Equal((0, 0), compAll.ResolveScope());

        // Company-scoped user spoofing Company 2 branch (4) & plant (6) must be blocked to 0 (then company-filtered)
        Assert.Equal((0, 0), compAll.ResolveScope(4, 6));

        // Company-scoped user picking authorized branch (2) + All Plants (0)
        Assert.Equal((2, 0), compAll.ResolveScope(2, 0));

        // Multi-plant user picking All Plants (0) must NOT collapse to First()
        var multiPlant = BuildRequest(new()
        {
            ["X-Is-Global"] = "false",
            ["X-Access-Scope"] = "2",
            ["X-Branch-Id"] = "2",
            ["X-Plant-Id"] = "0",
            ["X-Allowed-Plant-Ids"] = "3,4"
        });
        Assert.Equal((2, 0), multiPlant.ResolveScope());
        Assert.Equal((2, 0), multiPlant.ResolveScope(99, 5)); // spoofed branch & unauthorized plant ignored

        // Single-plant user stays pinned to their sole plant
        var singlePlant = BuildRequest(new()
        {
            ["X-Is-Global"] = "false",
            ["X-Access-Scope"] = "2",
            ["X-Branch-Id"] = "2",
            ["X-Plant-Id"] = "0",
            ["X-Allowed-Plant-Ids"] = "3"
        });
        Assert.Equal((2, 3), singlePlant.ResolveScope());
    }

    [Fact]
    public async Task ResolveCompanyBranchIdsAsync_HandlesAllCompaniesAndSpecificCompanyAndFailClosed()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        db.Company.Add(new Company { Id = 10, CompanyCode = "C1", CompanyName = "Company 1", IsActive = true });
        db.Branch.AddRange(
            new BranchEntity { Id = 101, Name = "B1", CompanyId = 10, IsActive = true },
            new BranchEntity { Id = 102, Name = "B2", CompanyId = 10, IsActive = true });
        await db.SaveChangesAsync();

        var services = new ServiceCollection()
            .AddSingleton<Arna.Aluminium.Extrusion.Application.Common.Interfaces.IApplicationDbContext>(db)
            .BuildServiceProvider();

        // Global + All Companies => null (no branch restriction)
        var globalAll = BuildRequest(new() { ["X-Is-Global"] = "true", ["X-Branch-Id"] = "0" }, services);
        Assert.Null(await globalAll.ResolveCompanyBranchIdsAsync(0));

        // Global + Company 10 + All Branches => [101, 102]
        var globalCo = BuildRequest(new() { ["X-Is-Global"] = "true", ["X-Company-Id"] = "10", ["X-Branch-Id"] = "0" }, services);
        var resolved = await globalCo.ResolveCompanyBranchIdsAsync(0);
        Assert.NotNull(resolved);
        Assert.Equal(new[] { 101, 102 }, resolved!.OrderBy(x => x).ToArray());

        // Global + Company 99 (no branches) => empty list (NOT null)
        var globalEmptyCo = BuildRequest(new() { ["X-Is-Global"] = "true", ["X-Company-Id"] = "99", ["X-Branch-Id"] = "0" }, services);
        var emptyResolved = await globalEmptyCo.ResolveCompanyBranchIdsAsync(0);
        Assert.NotNull(emptyResolved);
        Assert.Empty(emptyResolved!);

        // Company-scoped with missing CompanyId & missing AllowedBranchIds => empty list (fail closed)
        var compBad = BuildRequest(new() { ["X-Is-Global"] = "false", ["X-Access-Scope"] = "3", ["X-Company-Id"] = "1", ["X-Branch-Id"] = "0" }, services);
        var badResolved = await compBad.ResolveCompanyBranchIdsAsync(0);
        Assert.NotNull(badResolved);
        Assert.Empty(badResolved!);
    }

    [Fact]
    public async Task GetAllSalesOrdersQuery_FiltersByAllowedBranchIds()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        db.SalesOrder.AddRange(
            new SalesOrderEntity { Id = 1, BranchId = 10, PlantId = 1, OrderNo = "SO-10", StatusId = 1, IsActive = true, IsDelete = false },
            new SalesOrderEntity { Id = 2, BranchId = 20, PlantId = 2, OrderNo = "SO-20", StatusId = 1, IsActive = true, IsDelete = false },
            new SalesOrderEntity { Id = 3, BranchId = 30, PlantId = 3, OrderNo = "SO-30", StatusId = 1, IsActive = true, IsDelete = false });
        await db.SaveChangesAsync();

        var handler = new GetAllSalesOrdersQueryHandler(db);

        var all = await handler.Handle(new GetAllSalesOrdersQuery(BranchId: 0, AllowedBranchIds: null), CancellationToken.None);
        Assert.Equal(3, all.Count);

        var companyOnly = await handler.Handle(new GetAllSalesOrdersQuery(BranchId: 0, AllowedBranchIds: new[] { 10, 20 }), CancellationToken.None);
        Assert.Equal(new[] { 1, 2 }, companyOnly.Select(x => x.Id).OrderBy(x => x).ToArray());

        var emptyCompany = await handler.Handle(new GetAllSalesOrdersQuery(BranchId: 0, AllowedBranchIds: Array.Empty<int>()), CancellationToken.None);
        Assert.Empty(emptyCompany);
    }

    [Fact]
    public async Task UserSessionState_ChangePlantAndScope_SupportsAllOptions()
    {
        var session = new UserSessionStateService();
        session.InitializeSession(new LoginResponseDto
        {
            UserId = 1,
            UserName = "admin",
            RoleId = 1,
            RoleName = "SuperAdmin",
            IsGlobal = true,
            CompanyId = 1,
            CompanyName = "Company 1",
            BranchId = 2,
            BranchName = "Branch 2",
            PlantId = 3,
            PlantName = "Plant 3",
            AllowedBranchIds = new() { 2, 3 },
            AllowedPlantIds = new() { 3, 4 },
            UserPlants = new()
            {
                new PlantDto { Id = 3, BranchId = 2, PlantName = "Plant 3" },
                new PlantDto { Id = 4, BranchId = 2, PlantName = "Plant 4" }
            }
        }, new(), new());

        var persistence = new SessionPersistenceService((ProtectedSessionStorage)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(ProtectedSessionStorage)));

        // Global selects All Companies / All Branches / All Plants
        await session.ChangeScopeAsync(null, null, 0, 0, new StubPlantService(), new StubFormService(), new StubPermissionService(), persistence, Array.Empty<int>());
        Assert.Null(session.CompanyId);
        Assert.Equal(0, session.BranchId);
        Assert.Equal("All Branches", session.BranchName);
        Assert.Null(session.PlantId);
        Assert.Equal("All Plants", session.PlantNamesDisplay);
        Assert.Empty(session.AllowedBranchIds);
        Assert.Empty(session.AllowedPlantIds);

        // Global selects Company 1 / All Branches / All Plants
        await session.ChangeScopeAsync(1, "Company 1", 0, 0, new StubPlantService(), new StubFormService(), new StubPermissionService(), persistence, new[] { 2, 3 });
        Assert.Equal(1, session.CompanyId);
        Assert.Equal(0, session.BranchId);
        Assert.Equal(new[] { 2, 3 }, session.AllowedBranchIds);
        Assert.Null(session.PlantId);

        // Multi-plant non-global user selects All Plants (0)
        var multi = new UserSessionStateService();
        multi.InitializeSession(new LoginResponseDto
        {
            UserId = 2,
            UserName = "multi",
            RoleId = 3,
            RoleName = "Admin",
            IsGlobal = false,
            AccessScope = AccessScope.Plant,
            BranchId = 2,
            PlantId = 3,
            PlantName = "Plant 3",
            AllowedPlantIds = new() { 3, 4 },
            UserPlants = new()
            {
                new PlantDto { Id = 3, BranchId = 2, PlantName = "Plant 3" },
                new PlantDto { Id = 4, BranchId = 2, PlantName = "Plant 4" }
            }
        }, new(), new());
        await multi.ChangePlantAsync(0, persistence);
        Assert.Null(multi.PlantId);
        Assert.Equal("All Plants", multi.PlantNamesDisplay);

        // Single-plant user cannot switch to All Plants (0)
        var single = new UserSessionStateService();
        single.InitializeSession(new LoginResponseDto
        {
            UserId = 3,
            UserName = "single",
            RoleId = 4,
            RoleName = "Operator",
            IsGlobal = false,
            AccessScope = AccessScope.Plant,
            BranchId = 2,
            PlantId = 3,
            PlantName = "Plant 3",
            AllowedPlantIds = new() { 3 },
            UserPlants = new() { new PlantDto { Id = 3, BranchId = 2, PlantName = "Plant 3" } }
        }, new(), new());
        await single.ChangePlantAsync(0, persistence);
        Assert.Equal(3, single.PlantId);
    }

    private sealed class StubPlantService : IPlantService
    {
        public Task<List<PlantDto>> GetAllPlantsAsync(int branchId = 0) => Task.FromResult(new List<PlantDto>());
        public Task<List<PlantDto>> GetPlantsByBranchAsync(int branchId) => Task.FromResult(new List<PlantDto>());
        public Task<PlantDto?> GetPlantByIdAsync(int id) => Task.FromResult<PlantDto?>(null);
        public Task<int> CreateAsync(CreatePlantDto model) => Task.FromResult(0);
        public Task<bool> UpdateAsync(UpdatePlantDto model) => Task.FromResult(true);
        public Task<bool> DeleteAsync(int id) => Task.FromResult(true);
    }

    private sealed class StubFormService : IFormService
    {
        public Task<List<FormDto>> GetFormsAsync() => Task.FromResult(new List<FormDto>());
        public Task<List<FormDto>> GetMenuFormsByRoleAsync(int roleId, int branchId = 0) => Task.FromResult(new List<FormDto>());
        public Task<FormDto?> GetFormByIdAsync(int id) => Task.FromResult<FormDto?>(null);
        public Task<List<FormDto>> GetByParentIdAsync(int parentId) => Task.FromResult(new List<FormDto>());
        public Task<FormDto?> CheckFormCodeAsync(string formCode) => Task.FromResult<FormDto?>(null);
        public Task<int> CreateAsync(CreateFormsDto model) => Task.FromResult(0);
        public Task<bool> UpdateAsync(UpdateFormsDto model) => Task.FromResult(true);
        public Task<bool> DeleteAsync(int id) => Task.FromResult(true);
    }

    private sealed class StubPermissionService : IPermissionService
    {
        public Task<List<FormRulesPermissionDto>> GetRolePermissionsAsync(int roleId) => Task.FromResult(new List<FormRulesPermissionDto>());
        public Task<Dictionary<string, List<string>>> GetGroupedRolePermissionsAsync(int roleId) => Task.FromResult(new Dictionary<string, List<string>>());
        public Task<bool> SavePermissionsAsync(SaveFormPermissionDto dto) => Task.FromResult(true);
        public Task<RoleRightsResponseDto?> CheckRoleRightsAsync(string formName, int roleId) => Task.FromResult<RoleRightsResponseDto?>(null);
    }
}
