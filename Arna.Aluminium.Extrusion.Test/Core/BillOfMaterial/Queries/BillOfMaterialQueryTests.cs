using Arna.Aluminium.Extrusion.Application.Core.BillOfMaterial.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ItemMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ItemMaster;
using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;
using ProcessRouteMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProcessRouteMaster;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;
using DieMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.BillOfMaterial.Queries;

public class BillOfMaterialQueryTests
{
    private async Task<int> SeedCompleteBOMGraphAsync(
        Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context,
        int branchId = 1,
        int plantId = 1)
    {
        var parentItem = new ItemMasterEntity
        {
            BranchId = branchId,
            ItemCode = "ITM-PARENT-BOM",
            ItemName = "Finished Architectural Profile",
            CreatedBy = 1
        };
        var compItem = new ItemMasterEntity
        {
            BranchId = branchId,
            ItemCode = "ITM-BILLET-6063",
            ItemName = "Aluminium Billet 6063-T6",
            CreatedBy = 1
        };
        context.ItemMaster.AddRange(parentItem, compItem);
        await context.SaveChangesAsync();

        var profile = new ProfileMasterEntity
        {
            BranchId = branchId,
            ItemId = parentItem.Id,
            ProfileCode = "PRF-BOM-01",
            ProfileName = "Window Mullion 6M",
            CreatedBy = 1
        };
        context.ProfileMaster.Add(profile);

        var route = new ProcessRouteMasterEntity
        {
            BranchId = branchId,
            PlantId = plantId,
            RouteCode = "RT-EXT-STD",
            RouteName = "Standard Press Line 1",
            CreatedBy = 1
        };
        context.ProcessRouteMaster.Add(route);

        var die = new DieMasterEntity
        {
            BranchId = branchId,
            PlantId = plantId,
            DieCode = "DIE-QUAL-01",
            DieName = "Mullion Die",
            ProfileId = profile.Id,
            StatusId = 1,
            CreatedBy = 1
        };
        context.DieMaster.Add(die);

        var status = new StatusMasterEntity
        {
            BranchId = branchId,
            StatusCode = "BOM_APPROVED",
            StatusName = "Production Approved",
            StatusGroup = "BOM_STATUS",
            CreatedBy = 1
        };
        context.StatusMaster.Add(status);
        await context.SaveChangesAsync();

        var bom = new Domain.Entities.Core.BillOfMaterial
        {
            BranchId = branchId,
            PlantId = plantId,
            BOMCode = "BOM-MULLION-01",
            BOMName = "Mullion Standard Recipe",
            ParentItemId = parentItem.Id,
            ProfileId = profile.Id,
            VersionNo = 1,
            BaseQuantity = 1000m,
            BaseUomId = 1,
            ProcessRouteId = route.Id,
            EffectiveFrom = DateTime.Today,
            StatusId = status.Id,
            IsDefault = true,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1
        };
        context.BillOfMaterial.Add(bom);
        await context.SaveChangesAsync();

        var bomItem = new BillOfMaterialItem
        {
            BillOfMaterialId = bom.Id,
            LineNo = 1,
            ComponentItemId = compItem.Id,
            QuantityPerBase = 1030m,
            UomId = 1,
            ScrapPercent = 3.0m,
            IsRequired = true,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1
        };
        context.BillOfMaterialItem.Add(bomItem);

        var dieAssignment = new BOMDieAssignment
        {
            BillOfMaterialId = bom.Id,
            DieId = die.Id,
            PriorityNo = 1,
            EffectiveFrom = DateTime.Today,
            IsDefault = true,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1
        };
        context.BOMDieAssignment.Add(dieAssignment);
        await context.SaveChangesAsync();

        return bom.Id;
    }

    [Fact]
    public async Task GetAllBOMsQuery_ShouldReturnBOMsWithParentItemAndRoute()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var bomId = await SeedCompleteBOMGraphAsync(context);

        var handler = new GetAllBOMsQueryHandler(context);
        var result = await handler.Handle(new GetAllBOMsQuery(1, 1), CancellationToken.None);

        Assert.NotNull(result);
        var dto = result.Find(b => b.Id == bomId);
        Assert.NotNull(dto);
        Assert.Equal("BOM-MULLION-01", dto.BOMCode);
        Assert.Equal("Finished Architectural Profile", dto.ParentItemName);
        Assert.Equal("PRF-BOM-01", dto.ProfileCode);
        Assert.Equal("Standard Press Line 1", dto.ProcessRouteName);
        Assert.True(dto.IsDefault);
    }

    [Fact]
    public async Task GetAllBOMsQuery_ShouldExcludeSoftDeleted()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var bomId = await SeedCompleteBOMGraphAsync(context);

        var bom = await context.BillOfMaterial.FindAsync(bomId);
        if (bom != null)
        {
            bom.IsDelete = true;
            await context.SaveChangesAsync();
        }

        var handler = new GetAllBOMsQueryHandler(context);
        var result = await handler.Handle(new GetAllBOMsQuery(1, 1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.DoesNotContain(result, b => b.Id == bomId);
    }

    [Fact]
    public async Task GetBOMByIdQuery_WhenExists_ShouldReturnHeaderWithComponentsAndDieAssignments()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var bomId = await SeedCompleteBOMGraphAsync(context);

        var handler = new GetBOMByIdQueryHandler(context);
        var result = await handler.Handle(new GetBOMByIdQuery(bomId), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("BOM-MULLION-01", result.BOMCode);
        Assert.Equal(1, result.VersionNo);
        Assert.Single(result.Items);
        Assert.Equal("Aluminium Billet 6063-T6", result.Items[0].ComponentItemName);
        Assert.Equal(1030m, result.Items[0].QuantityPerBase);
        Assert.Equal(3.0m, result.Items[0].ScrapPercent);

        Assert.Single(result.DieAssignments);
        Assert.Equal("DIE-QUAL-01", result.DieAssignments[0].DieCode);
        Assert.True(result.DieAssignments[0].IsDefault);
    }

    [Fact]
    public async Task GetBOMByIdQuery_WhenDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var bomId = await SeedCompleteBOMGraphAsync(context);

        var bom = await context.BillOfMaterial.FindAsync(bomId);
        if (bom != null)
        {
            bom.IsDelete = true;
            await context.SaveChangesAsync();
        }

        var handler = new GetBOMByIdQueryHandler(context);
        var result = await handler.Handle(new GetBOMByIdQuery(bomId), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetBOMByIdQuery_WhenBranchIdMismatched_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        int bomId = await SeedCompleteBOMGraphAsync(context, 1);

        var handler = new GetBOMByIdQueryHandler(context);
        var resMatch = await handler.Handle(new GetBOMByIdQuery(bomId, 1), CancellationToken.None);
        var resMismatch = await handler.Handle(new GetBOMByIdQuery(bomId, 2), CancellationToken.None);

        Assert.NotNull(resMatch);
        Assert.Null(resMismatch);
    }
    [Fact]
    public async Task InactiveBom_CanBeOpenedForReactivationWithoutLosingComponents()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var id = await SeedCompleteBOMGraphAsync(context);
        var bom = await context.BillOfMaterial.FindAsync(id);
        bom!.IsActive = false;
        await context.SaveChangesAsync();
        var result = await new GetBOMByIdQueryHandler(context).Handle(new GetBOMByIdQuery(id), default);
        Assert.NotNull(result);
        Assert.False(result.IsActive);
        Assert.Single(result.Items);
        Assert.Single(result.DieAssignments);
    }}
