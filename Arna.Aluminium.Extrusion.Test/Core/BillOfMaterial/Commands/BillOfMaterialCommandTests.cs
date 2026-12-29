using Arna.Aluminium.Extrusion.Application.Core.BillOfMaterial.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ItemMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ItemMaster;
using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;
using ProcessRouteMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProcessRouteMaster;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.BillOfMaterial.Commands;

public class BillOfMaterialCommandTests
{
    private async Task<(int ParentItemId, int ComponentItemId, int ProfileId, int RouteId, int StatusId)> SeedPrerequisitesAsync(
        Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context,
        int branchId = 1)
    {
        var parentItem = new ItemMasterEntity
        {
            BranchId = branchId,
            ItemCode = $"PRNT-{Guid.NewGuid():N}".Substring(0, 15),
            ItemName = "Parent Extrusion Profile",
            IsActive = true,
            CreatedBy = 1
        };
        var compItem = new ItemMasterEntity
        {
            BranchId = branchId,
            ItemCode = $"COMP-{Guid.NewGuid():N}".Substring(0, 15),
            ItemName = "Aluminium Billet 6063",
            IsActive = true,
            CreatedBy = 1
        };
        context.ItemMaster.AddRange(parentItem, compItem);
        await context.SaveChangesAsync();

        var profile = new ProfileMasterEntity
        {
            BranchId = branchId,
            ItemId = parentItem.Id,
            ProfileCode = $"PRF-{Guid.NewGuid():N}".Substring(0, 15),
            ProfileName = "BOM Test Profile",
            IsActive = true,
            CreatedBy = 1
        };
        context.ProfileMaster.Add(profile);

        var route = new ProcessRouteMasterEntity
        {
            BranchId = branchId,
            PlantId = 1,
            RouteCode = $"RT-{Guid.NewGuid():N}".Substring(0, 15),
            RouteName = "Extrusion Standard Route",
            IsActive = true,
            CreatedBy = 1
        };
        context.ProcessRouteMaster.Add(route);

        var status = new StatusMasterEntity
        {
            BranchId = branchId,
            StatusCode = "BOM_APPROVED",
            StatusName = "Approved",
            StatusGroup = "BOM_STATUS",
            IsActive = true,
            CreatedBy = 1
        };
        context.StatusMaster.Add(status);
        await context.SaveChangesAsync();

        return (parentItem.Id, compItem.Id, profile.Id, route.Id, status.Id);
    }

    [Fact]
    public async Task CreateBOM_WithValidData_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (parentItemId, compItemId, profId, routeId, statusId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateBillOfMaterialCommandHandler(context);
        var dto = new CreateBillOfMaterialDto
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-6063-T6",
            BOMName = "Standard 6063 Architectural BOM",
            ParentItemId = parentItemId,
            ProfileId = profId,
            VersionNo = 1,
            BaseQuantity = 1000m,
            BaseUomId = 1,
            ProcessRouteId = routeId,
            EffectiveFrom = DateTime.Today,
            StatusId = statusId,
            IsDefault = true,
            IsActive = true,
            CreatedBy = 1,
            Items = new List<CreateBillOfMaterialItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ComponentItemId = compItemId,
                    QuantityPerBase = 1025m,
                    UomId = 1,
                    ScrapPercent = 2.5m,
                    IsRequired = true
                }
            }
        };

        var result = await handler.Handle(new CreateBillOfMaterialCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.BillOfMaterial.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("BOM-6063-T6", saved.BOMCode);
        Assert.Equal(1, saved.VersionNo);

        var items = await context.BillOfMaterialItem.Where(i => i.BillOfMaterialId == result.Data).ToListAsync();
        Assert.Single(items);
        Assert.Equal(1025m, items.First().QuantityPerBase);
    }

    [Fact]
    public async Task CreateBOM_AllowsMultipleVersionsUnderSameBOMCode()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (parentItemId, compItemId, profId, routeId, statusId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateBillOfMaterialCommandHandler(context);

        // Version 1
        var dtoV1 = new CreateBillOfMaterialDto
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-MULTI-VER",
            BOMName = "Multi Version BOM",
            ParentItemId = parentItemId,
            ProfileId = profId,
            VersionNo = 1,
            BaseQuantity = 1000m,
            BaseUomId = 1,
            ProcessRouteId = routeId,
            EffectiveFrom = DateTime.Today.AddDays(-30),
            StatusId = statusId,
            CreatedBy = 1
        };
        var resV1 = await handler.Handle(new CreateBillOfMaterialCommand(dtoV1), CancellationToken.None);
        Assert.True(resV1.IsSuccess);

        // Version 2 (Same BOMCode, different VersionNo)
        var dtoV2 = new CreateBillOfMaterialDto
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-MULTI-VER",
            BOMName = "Multi Version BOM Revision 2",
            ParentItemId = parentItemId,
            ProfileId = profId,
            VersionNo = 2,
            BaseQuantity = 1000m,
            BaseUomId = 1,
            ProcessRouteId = routeId,
            EffectiveFrom = DateTime.Today,
            StatusId = statusId,
            CreatedBy = 1
        };
        var resV2 = await handler.Handle(new CreateBillOfMaterialCommand(dtoV2), CancellationToken.None);
        Assert.True(resV2.IsSuccess);
        Assert.NotEqual(resV1.Data, resV2.Data);
    }

    [Fact]
    public async Task CreateBOM_WithDuplicateVersionWithinSameBranchAndCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (parentItemId, compItemId, profId, routeId, statusId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateBillOfMaterialCommandHandler(context);

        var dtoV1 = new CreateBillOfMaterialDto
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-DUP-VER",
            BOMName = "BOM Test",
            ParentItemId = parentItemId,
            ProfileId = profId,
            VersionNo = 1,
            BaseQuantity = 1000m,
            BaseUomId = 1,
            ProcessRouteId = routeId,
            EffectiveFrom = DateTime.Today,
            StatusId = statusId,
            CreatedBy = 1
        };
        await handler.Handle(new CreateBillOfMaterialCommand(dtoV1), CancellationToken.None);

        // Duplicate Version 1 under same BOMCode
        var dtoV1Dup = new CreateBillOfMaterialDto
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-DUP-VER",
            BOMName = "BOM Test Duplicate",
            ParentItemId = parentItemId,
            ProfileId = profId,
            VersionNo = 1, // Duplicate!
            BaseQuantity = 1000m,
            BaseUomId = 1,
            ProcessRouteId = routeId,
            EffectiveFrom = DateTime.Today,
            StatusId = statusId,
            CreatedBy = 1
        };
        var resDup = await handler.Handle(new CreateBillOfMaterialCommand(dtoV1Dup), CancellationToken.None);

        Assert.False(resDup.IsSuccess);
        Assert.Contains("already exists", resDup.Message);
    }

    [Fact]
    public async Task CreateBOM_WithDuplicateComponentLineNumbers_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (parentItemId, compItemId, profId, routeId, statusId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateBillOfMaterialCommandHandler(context);
        var dto = new CreateBillOfMaterialDto
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-DUP-LINES",
            BOMName = "Duplicate Line Numbers",
            ParentItemId = parentItemId,
            VersionNo = 1,
            BaseQuantity = 1000m,
            BaseUomId = 1,
            StatusId = statusId,
            EffectiveFrom = DateTime.Today,
            Items = new List<CreateBillOfMaterialItemDto>
            {
                new() { LineNo = 1, ComponentItemId = compItemId, QuantityPerBase = 100m, UomId = 1 },
                new() { LineNo = 1, ComponentItemId = compItemId, QuantityPerBase = 200m, UomId = 1 } // Duplicate LineNo 1
            }
        };

        var result = await handler.Handle(new CreateBillOfMaterialCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Duplicate line number", result.Message);
    }

    [Fact]
    public async Task DeleteBOM_ShouldSoftDelete()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (parentItemId, compItemId, profId, routeId, statusId) = await SeedPrerequisitesAsync(context);

        var createHandler = new CreateBillOfMaterialCommandHandler(context);
        var deleteHandler = new DeleteBillOfMaterialCommandHandler(context);

        var createRes = await createHandler.Handle(new CreateBillOfMaterialCommand(new CreateBillOfMaterialDto
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-TO-DELETE",
            BOMName = "To Delete",
            ParentItemId = parentItemId,
            VersionNo = 1,
            BaseQuantity = 500m,
            BaseUomId = 1,
            StatusId = statusId,
            EffectiveFrom = DateTime.Today
        }), CancellationToken.None);

        var delRes = await deleteHandler.Handle(new DeleteBillOfMaterialCommand(createRes.Data), CancellationToken.None);

        Assert.True(delRes.IsSuccess);
        var bom = await context.BillOfMaterial.FindAsync(createRes.Data);
        Assert.NotNull(bom);
        Assert.True(bom.IsDelete);
    }
}
