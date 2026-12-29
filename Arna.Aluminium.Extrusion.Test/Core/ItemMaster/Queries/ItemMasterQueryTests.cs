using Arna.Aluminium.Extrusion.Application.Core.ItemMaster.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ItemMaster.Queries;

public class ItemMasterQueryTests
{
    [Fact]
    public async Task GetAllItemsQuery_ShouldReturnItemsWithChildDetails()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var item = new Domain.Entities.Core.ItemMaster
        {
            BranchId = 1,
            ItemCode = "PKG-BOX-Q",
            ItemName = "Shipping Box Q",
            UomId = 1,
            ItemType = "PACKING",
            IsActive = true,
            IsDelete = false
        };
        context.ItemMaster.Add(item);
        await context.SaveChangesAsync();

        context.ItemPlantMapping.Add(new ItemPlantMapping
        {
            ItemId = item.Id,
            PlantId = 1,
            IsPurchased = true,
            IsStocked = true,
            IsActive = true,
            IsDelete = false
        });

        context.PackingMaterial.Add(new PackingMaterial
        {
            ItemId = item.Id,
            StandardTareWeight = 2.5m,
            TareWeightUomId = 1,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var handler = new GetAllItemsQueryHandler(context);
        var result = await handler.Handle(new GetAllItemsQuery(1, "PACKING"), CancellationToken.None);

        Assert.NotNull(result);
        var dto = result.Find(i => i.ItemCode == "PKG-BOX-Q");
        Assert.NotNull(dto);
        Assert.Single(dto.PlantMappings);
        Assert.NotNull(dto.PackingDetails);
        Assert.Equal(2.5m, dto.PackingDetails.StandardTareWeight);
    }

    [Fact]
    public async Task GetAllItemsQuery_ShouldExcludeSoftDeleted()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.ItemMaster.AddRange(
            new Domain.Entities.Core.ItemMaster { BranchId = 1, ItemCode = "ACT-ITEM", ItemName = "Active", UomId = 1, ItemType = "RAW_MATERIAL", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.ItemMaster { BranchId = 1, ItemCode = "DEL-ITEM", ItemName = "Deleted", UomId = 1, ItemType = "RAW_MATERIAL", IsActive = true, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllItemsQueryHandler(context);
        var result = await handler.Handle(new GetAllItemsQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Contains(result, i => i.ItemCode == "ACT-ITEM");
        Assert.DoesNotContain(result, i => i.ItemCode == "DEL-ITEM");
    }

    [Fact]
    public async Task GetItemByIdQuery_WhenFound_ShouldReturnItemDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var item = new Domain.Entities.Core.ItemMaster
        {
            BranchId = 1,
            ItemCode = "ITEM-ID-QUERY",
            ItemName = "Item for ID Query",
            UomId = 1,
            ItemType = "RAW_MATERIAL",
            IsActive = true,
            IsDelete = false
        };
        context.ItemMaster.Add(item);
        await context.SaveChangesAsync();

        var handler = new GetItemByIdQueryHandler(context);
        var result = await handler.Handle(new GetItemByIdQuery(item.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(item.Id, result.Id);
        Assert.Equal("ITEM-ID-QUERY", result.ItemCode);
        Assert.Equal("Kilogram", result.UomName);
    }

    [Fact]
    public async Task GetItemByIdQuery_WhenNotFoundOrDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var deletedItem = new Domain.Entities.Core.ItemMaster
        {
            BranchId = 1,
            ItemCode = "DEL-ITEM-Q",
            ItemName = "Deleted",
            UomId = 1,
            ItemType = "OTHER",
            IsActive = true,
            IsDelete = true
        };
        context.ItemMaster.Add(deletedItem);
        await context.SaveChangesAsync();

        var handler = new GetItemByIdQueryHandler(context);
        var resNotFound = await handler.Handle(new GetItemByIdQuery(9999), CancellationToken.None);
        var resDeleted = await handler.Handle(new GetItemByIdQuery(deletedItem.Id), CancellationToken.None);

        Assert.Null(resNotFound);
        Assert.Null(resDeleted);
    }

    [Fact]
    public async Task GetItemByIdQuery_WhenBranchIdMismatched_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var item = new Domain.Entities.Core.ItemMaster
        {
            BranchId = 1,
            ItemCode = "ITEM-COMP1",
            ItemName = "Branch 1 Item",
            UomId = 1,
            ItemType = "RAW_MATERIAL",
            IsActive = true,
            IsDelete = false
        };
        context.ItemMaster.Add(item);
        await context.SaveChangesAsync();

        var handler = new GetItemByIdQueryHandler(context);
        var resMatch = await handler.Handle(new GetItemByIdQuery(item.Id, 1), CancellationToken.None);
        var resMismatch = await handler.Handle(new GetItemByIdQuery(item.Id, 2), CancellationToken.None);

        Assert.NotNull(resMatch);
        Assert.Null(resMismatch);
    }
}
