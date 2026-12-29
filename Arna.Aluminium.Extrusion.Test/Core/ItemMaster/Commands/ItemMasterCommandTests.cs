using Arna.Aluminium.Extrusion.Application.Core.ItemMaster.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.ItemMaster.Commands;

public class ItemMasterCommandTests
{
    [Theory]
    [InlineData("RAW_MATERIAL")]
    [InlineData("PROFILE")]
    [InlineData("PACKING")]
    [InlineData("CONSUMABLE")]
    [InlineData("SCRAP")]
    [InlineData("OTHER")]
    public async Task CreateItem_WithValidItemType_ShouldPersistSuccessfully(string itemType)
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateItemMasterCommandHandler(context);

        var dto = new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = $"ITEM-{itemType}",
            ItemName = $"Test Item for {itemType}",
            UomId = 1,
            ItemType = itemType,
            IsActive = true
        };

        var result = await handler.Handle(new CreateItemMasterCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.ItemMaster.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(itemType, saved.ItemType);
    }

    [Fact]
    public async Task CreateItem_WithInvalidItemType_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateItemMasterCommandHandler(context);

        var dto = new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "ITEM-INVALID",
            ItemName = "Invalid Item Type",
            UomId = 1,
            ItemType = "UNKNOWN_TYPE"
        };

        var result = await handler.Handle(new CreateItemMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Invalid Item Type", result.Message);
    }

    [Fact]
    public async Task CreateItem_WithPlantAvailabilityAndPackingMaterial_ShouldPersistAtomically()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateItemMasterCommandHandler(context);

        var dto = new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "PKG-BOX-50",
            ItemName = "Cardboard Shipping Box 50kg",
            UomId = 1,
            ItemType = "PACKING",
            IsActive = true,
            PlantMappings = new List<CreateItemPlantMappingDto>
            {
                new() { PlantId = 1, IsPurchased = true, IsStocked = true, IsActive = true },
                new() { PlantId = 2, IsPurchased = false, IsStocked = true, IsActive = true }
            },
            PackingDetails = new CreatePackingMaterialDto
            {
                StandardTareWeight = 1.25m,
                TareWeightUomId = 1,
                IsActive = true
            }
        };

        var result = await handler.Handle(new CreateItemMasterCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var item = await context.ItemMaster.FindAsync(result.Data);
        var mappings = await context.ItemPlantMapping.Where(pm => pm.ItemId == result.Data).ToListAsync();
        var packing = await context.PackingMaterial.FirstOrDefaultAsync(pm => pm.ItemId == result.Data);

        Assert.NotNull(item);
        Assert.Equal(2, mappings.Count);
        Assert.NotNull(packing);
        Assert.Equal(1.25m, packing.StandardTareWeight);
    }

    [Fact]
    public async Task CreateItem_WithNonExistentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateItemMasterCommandHandler(context);

        var dto = new CreateItemMasterDto
        {
            BranchId = 9999,
            ItemCode = "ITEM-NO-COMP",
            ItemName = "Item No Comp",
            UomId = 1,
            ItemType = "RAW_MATERIAL"
        };

        var result = await handler.Handle(new CreateItemMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Selected branch does not exist", result.Message);
    }

    [Fact]
    public async Task CreateItem_WithDuplicateCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateItemMasterCommandHandler(context);

        await handler.Handle(new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "ITEM-DUP",
            ItemName = "Item 1",
            UomId = 1,
            ItemType = "RAW_MATERIAL"
        }), CancellationToken.None);

        var result = await handler.Handle(new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "ITEM-DUP",
            ItemName = "Duplicate Item",
            UomId = 1,
            ItemType = "RAW_MATERIAL"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task CreateItem_NonPackingItemWithPackingDetails_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateItemMasterCommandHandler(context);

        var dto = new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "RM-BILLET-01",
            ItemName = "Raw Billet",
            UomId = 1,
            ItemType = "RAW_MATERIAL",
            PackingDetails = new CreatePackingMaterialDto
            {
                StandardTareWeight = 5.0m,
                TareWeightUomId = 1
            }
        };

        var result = await handler.Handle(new CreateItemMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("PACKING item type", result.Message);
    }

    [Fact]
    public async Task CreateItem_PackingWithTareWeightWithoutUom_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateItemMasterCommandHandler(context);

        var dto = new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "PKG-STRAP",
            ItemName = "Steel Strap",
            UomId = 1,
            ItemType = "PACKING",
            PackingDetails = new CreatePackingMaterialDto
            {
                StandardTareWeight = 0.50m,
                TareWeightUomId = null
            }
        };

        var result = await handler.Handle(new CreateItemMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Tare Weight UOM", result.Message);
    }

    [Fact]
    public async Task UpdateItem_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateItemMasterCommandHandler(context);

        var createRes = await createHandler.Handle(new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "RM-LOG",
            ItemName = "Raw Aluminium Log",
            UomId = 1,
            ItemType = "RAW_MATERIAL"
        }), CancellationToken.None);

        var updateHandler = new UpdateItemMasterCommandHandler(context);
        var updateDto = new UpdateItemMasterDto
        {
            Id = createRes.Data,
            BranchId = 1,
            ItemCode = "RM-LOG",
            ItemName = "Raw Aluminium Log 8 Inch",
            UomId = 1,
            ItemType = "RAW_MATERIAL",
            IsActive = true,
            UpdatedBy = 1,
            PlantMappings = new List<UpdateItemPlantMappingDto>
            {
                new() { PlantId = 1, IsPurchased = true, IsStocked = true, IsActive = true }
            }
        };

        var updateRes = await updateHandler.Handle(new UpdateItemMasterCommand(updateDto), CancellationToken.None);

        Assert.True(updateRes.IsSuccess);
        var updated = await context.ItemMaster.FindAsync(createRes.Data);
        Assert.NotNull(updated);
        Assert.Equal("Raw Aluminium Log 8 Inch", updated.ItemName);
    }

    [Fact]
    public async Task UpdateItem_WhenProfileItemLinkedToActiveProfile_TypeChangeShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateItemMasterCommandHandler(context);

        var createRes = await createHandler.Handle(new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "PR-LINKED-ITEM",
            ItemName = "Profile Item",
            UomId = 1,
            ItemType = "PROFILE"
        }), CancellationToken.None);

        context.ProfileMaster.Add(new ProfileMasterEntity
        {
            BranchId = 1,
            ItemId = createRes.Data,
            ProfileCode = "SEC-LINKED",
            ProfileName = "Linked Section",
            AlloyId = 1,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var updateHandler = new UpdateItemMasterCommandHandler(context);
        var updateDto = new UpdateItemMasterDto
        {
            Id = createRes.Data,
            BranchId = 1,
            ItemCode = "PR-LINKED-ITEM",
            ItemName = "Profile Item",
            UomId = 1,
            ItemType = "RAW_MATERIAL" // Changing away from PROFILE!
        };

        var result = await updateHandler.Handle(new UpdateItemMasterCommand(updateDto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Cannot change Item Type from PROFILE", result.Message);
    }

    [Fact]
    public async Task DeleteItem_ReferencedByActiveProfile_ShouldBePrevented()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateItemMasterCommandHandler(context);

        var createRes = await createHandler.Handle(new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "PR-DEL-BLOCK",
            ItemName = "Profile to block",
            UomId = 1,
            ItemType = "PROFILE"
        }), CancellationToken.None);

        context.ProfileMaster.Add(new ProfileMasterEntity
        {
            BranchId = 1,
            ItemId = createRes.Data,
            ProfileCode = "SEC-BLOCK-DEL",
            ProfileName = "Blocking Profile",
            AlloyId = 1,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var deleteHandler = new DeleteItemMasterCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteItemMasterCommand(createRes.Data), CancellationToken.None);

        Assert.False(deleteRes.IsSuccess);
        Assert.Contains("active Profiles are referencing it", deleteRes.Message);
    }

    [Fact]
    public async Task DeleteItem_ShouldCascadeSoftDeletePlantMappingsAndPackingMaterial()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateItemMasterCommandHandler(context);

        var createRes = await createHandler.Handle(new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "PKG-DEL-CASC",
            ItemName = "Packing to cascade delete",
            UomId = 1,
            ItemType = "PACKING",
            PlantMappings = new List<CreateItemPlantMappingDto>
            {
                new() { PlantId = 1, IsPurchased = true, IsActive = true }
            },
            PackingDetails = new CreatePackingMaterialDto
            {
                StandardTareWeight = 0.85m,
                TareWeightUomId = 1
            }
        }), CancellationToken.None);

        var deleteHandler = new DeleteItemMasterCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteItemMasterCommand(createRes.Data), CancellationToken.None);

        Assert.True(deleteRes.IsSuccess);

        var item = await context.ItemMaster.FindAsync(createRes.Data);
        var plantMappings = await context.ItemPlantMapping.Where(pm => pm.ItemId == createRes.Data).ToListAsync();
        var packing = await context.PackingMaterial.FirstOrDefaultAsync(pm => pm.ItemId == createRes.Data);

        Assert.True(item!.IsDelete);
        Assert.All(plantMappings, pm => Assert.True(pm.IsDelete));
        Assert.NotNull(packing);
        Assert.True(packing.IsDelete);
    }

    [Fact]
    public async Task CreateItem_WithDuplicatePlantMappings_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateItemMasterCommandHandler(context);

        var dto = new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "ITEM-DUP-PLT",
            ItemName = "Duplicate Plant Item",
            UomId = 1,
            ItemType = "RAW_MATERIAL",
            PlantMappings = new List<CreateItemPlantMappingDto>
            {
                new() { PlantId = 1, IsPurchased = true },
                new() { PlantId = 1, IsPurchased = false } // Duplicate plant 1!
            }
        };

        var result = await handler.Handle(new CreateItemMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Duplicate plant mappings", result.Message);
    }

    [Fact]
    public async Task UpdateItem_WhenChangingAwayFromPackingWithActivePackingMaterials_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateItemMasterCommandHandler(context);

        var createRes = await createHandler.Handle(new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "PKG-WOOD-CRATE",
            ItemName = "Wooden Crate",
            UomId = 1,
            ItemType = "PACKING",
            PackingDetails = new CreatePackingMaterialDto
            {
                StandardTareWeight = 15.0m,
                TareWeightUomId = 1
            }
        }), CancellationToken.None);

        var updateHandler = new UpdateItemMasterCommandHandler(context);
        var updateDto = new UpdateItemMasterDto
        {
            Id = createRes.Data,
            BranchId = 1,
            ItemCode = "PKG-WOOD-CRATE",
            ItemName = "Wooden Crate",
            UomId = 1,
            ItemType = "CONSUMABLE" // Attempting to change away from PACKING while packing material exists!
        };

        var result = await updateHandler.Handle(new UpdateItemMasterCommand(updateDto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Cannot change item type away from PACKING", result.Message);
    }

    [Fact]
    public async Task UpdateItem_WithDuplicateCodeOfAnotherItem_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateItemMasterCommandHandler(context);

        var res1 = await createHandler.Handle(new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "ITEM-A",
            ItemName = "Item Alpha",
            UomId = 1,
            ItemType = "RAW_MATERIAL"
        }), CancellationToken.None);

        var res2 = await createHandler.Handle(new CreateItemMasterCommand(new CreateItemMasterDto
        {
            BranchId = 1,
            ItemCode = "ITEM-B",
            ItemName = "Item Beta",
            UomId = 1,
            ItemType = "RAW_MATERIAL"
        }), CancellationToken.None);

        var updateHandler = new UpdateItemMasterCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateItemMasterCommand(new UpdateItemMasterDto
        {
            Id = res2.Data,
            BranchId = 1,
            ItemCode = "ITEM-A", // Duplicate!
            ItemName = "Item Beta Renamed",
            UomId = 1,
            ItemType = "RAW_MATERIAL"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }
}
