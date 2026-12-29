using Arna.Aluminium.Extrusion.Application.Core.DieMaster.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;
using WarehouseEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Warehouse;
using WarehouseLocationEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.WarehouseLocation;

namespace Arna.Aluminium.Extrusion.Test.Core.DieMaster.Commands;

public class DieMasterCommandTests
{
    private async Task SeedProfileAsync(Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context, int profileId = 10, int branchId = 1)
    {
        var profile = new ProfileMasterEntity
        {
            Id = profileId,
            BranchId = branchId,
            ItemId = 1,
            ProfileCode = $"SEC-{profileId}",
            ProfileName = "Window Section",
            AlloyId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.ProfileMaster.Add(profile);
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task CreateDieMaster_WithValidData_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedProfileAsync(context, 10, 1);

        var handler = new CreateDieMasterCommandHandler(context);
        var dto = new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-6063-01",
            DieName = "2-Cavity Window Section Die",
            ProfileId = 10,
            DieType = "Solid",
            CavityCount = 2,
            IsCustomDie = false,
            StatusId = 5,
            LocationId = 1,
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateDieMasterCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.DieMaster.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("DIE-6063-01", saved.DieCode);
        Assert.Equal(2, saved.CavityCount);
        Assert.Equal(10, saved.ProfileId);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateDieMaster_WithInvalidCavityCount_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedProfileAsync(context, 11, 1);

        var handler = new CreateDieMasterCommandHandler(context);
        var dto = new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-INV-CAV",
            DieName = "Zero Cavity Die",
            ProfileId = 11,
            StatusId = 5,
            CavityCount = 0 // Invalid!
        };

        var result = await handler.Handle(new CreateDieMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("greater than zero", result.Message);
    }

    [Fact]
    public async Task CreateDieMaster_WithPlantBelongingToDifferentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedProfileAsync(context, 12, 1);

        // Plant belonging to Branch 2
        var plantComp2 = new PlantEntity
        {
            Id = 99,
            BranchId = 2,
            PlantCode = "PLT-C2",
            PlantName = "Other Branch Plant",
            IsActive = true,
            IsDelete = false
        };
        context.Plant.Add(plantComp2);
        await context.SaveChangesAsync();

        var handler = new CreateDieMasterCommandHandler(context);
        var dto = new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 99, // Mismatched branch!
            DieCode = "DIE-MISMATCH-PLT",
            DieName = "Mismatched Plant Die",
            ProfileId = 12,
            CavityCount = 1,
            StatusId = 5
        };

        var result = await handler.Handle(new CreateDieMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("does not belong to the selected branch", result.Message);
    }

    [Fact]
    public async Task CreateDieMaster_WithProfileBelongingToDifferentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedProfileAsync(context, 90, 2); // Profile in Branch 2

        var handler = new CreateDieMasterCommandHandler(context);
        var dto = new CreateDieMasterDto
        {
            BranchId = 1, // Branch 1
            PlantId = 1,
            DieCode = "DIE-MISMATCH-PROF",
            DieName = "Mismatched Profile Die",
            ProfileId = 90, // Branch 2 profile
            CavityCount = 1,
            StatusId = 5
        };

        var result = await handler.Handle(new CreateDieMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Selected profile does not belong to the selected branch", result.Message);
    }

    [Fact]
    public async Task CreateDieMaster_WithLocationBelongingToDifferentPlant_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedProfileAsync(context, 13, 1);

        // Warehouse in Plant 2
        var wh2 = new WarehouseEntity
        {
            Id = 50,
            BranchId = 1,
            PlantId = 2,
            WarehouseCode = "WH-PLT2",
            WarehouseName = "Plant 2 Warehouse",
            IsActive = true,
            IsDelete = false
        };
        var locInPlant2 = new WarehouseLocationEntity
        {
            Id = 60,
            WarehouseId = 50,
            LocationCode = "LOC-PLT2",
            LocationName = "Location in Plant 2",
            IsActive = true,
            IsDelete = false
        };
        context.Warehouse.Add(wh2);
        context.WarehouseLocation.Add(locInPlant2);
        await context.SaveChangesAsync();

        var handler = new CreateDieMasterCommandHandler(context);
        var dto = new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1, // Plant 1
            DieCode = "DIE-MISMATCH-LOC",
            DieName = "Mismatched Location Die",
            ProfileId = 13,
            CavityCount = 1,
            StatusId = 5,
            LocationId = 60 // Location is in Plant 2!
        };

        var result = await handler.Handle(new CreateDieMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Selected storage location must belong to a warehouse in the selected plant", result.Message);
    }

    [Fact]
    public async Task CreateDieMaster_WithDuplicateCodeInSameBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedProfileAsync(context, 14, 1);

        var handler = new CreateDieMasterCommandHandler(context);
        var dto1 = new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-DUP",
            DieName = "Die 1",
            ProfileId = 14,
            CavityCount = 1,
            StatusId = 5
        };
        var res1 = await handler.Handle(new CreateDieMasterCommand(dto1), CancellationToken.None);
        Assert.True(res1.IsSuccess);

        var dto2 = new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-DUP",
            DieName = "Die Duplicate",
            ProfileId = 14,
            CavityCount = 2,
            StatusId = 5
        };
        var res2 = await handler.Handle(new CreateDieMasterCommand(dto2), CancellationToken.None);

        Assert.False(res2.IsSuccess);
        Assert.Contains("already exists", res2.Message);
    }

    [Fact]
    public async Task UpdateDieMaster_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedProfileAsync(context, 15, 1);

        var createHandler = new CreateDieMasterCommandHandler(context);
        var createRes = await createHandler.Handle(new CreateDieMasterCommand(new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-UPD",
            DieName = "Die to Update",
            ProfileId = 15,
            CavityCount = 1,
            StatusId = 5
        }), CancellationToken.None);

        var updateHandler = new UpdateDieMasterCommandHandler(context);
        var updateDto = new UpdateDieMasterDto
        {
            Id = createRes.Data,
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-UPD",
            DieName = "Die Updated Name",
            ProfileId = 15,
            CavityCount = 4,
            StatusId = 5,
            IsCustomDie = true,
            IsActive = true,
            UpdatedBy = 1
        };

        var updateRes = await updateHandler.Handle(new UpdateDieMasterCommand(updateDto), CancellationToken.None);

        Assert.True(updateRes.IsSuccess);
        var updated = await context.DieMaster.FindAsync(createRes.Data);
        Assert.NotNull(updated);
        Assert.Equal("Die Updated Name", updated.DieName);
        Assert.Equal(4, updated.CavityCount);
        Assert.True(updated.IsCustomDie);
    }

    [Fact]
    public async Task UpdateDieMaster_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var updateHandler = new UpdateDieMasterCommandHandler(context);

        var result = await updateHandler.Handle(new UpdateDieMasterCommand(new UpdateDieMasterDto
        {
            Id = 9999,
            BranchId = 1,
            PlantId = 1,
            DieCode = "NONE",
            DieName = "None",
            ProfileId = 1,
            CavityCount = 1,
            StatusId = 5
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Die not found", result.Message);
    }

    [Fact]
    public async Task DeleteDieMaster_ShouldSoftDeleteSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedProfileAsync(context, 16, 1);

        var createHandler = new CreateDieMasterCommandHandler(context);
        var createRes = await createHandler.Handle(new CreateDieMasterCommand(new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-DEL",
            DieName = "Die to Delete",
            ProfileId = 16,
            CavityCount = 1,
            StatusId = 5
        }), CancellationToken.None);

        var deleteHandler = new DeleteDieMasterCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteDieMasterCommand(createRes.Data), CancellationToken.None);

        Assert.True(deleteRes.IsSuccess);
        var deleted = await context.DieMaster.FindAsync(createRes.Data);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDelete);
    }

    [Fact]
    public async Task DeleteDieMaster_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var deleteHandler = new DeleteDieMasterCommandHandler(context);

        var result = await deleteHandler.Handle(new DeleteDieMasterCommand(9999), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Die not found", result.Message);
    }

    [Fact]
    public async Task CreateDieMaster_WithInvalidStatus_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedProfileAsync(context, 17, 1);

        var handler = new CreateDieMasterCommandHandler(context);
        var dto = new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-INV-STAT",
            DieName = "Invalid Status Die",
            ProfileId = 17,
            CavityCount = 1,
            StatusId = 9999 // Non-existent status!
        };

        var result = await handler.Handle(new CreateDieMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Selected status does not exist", result.Message);
    }

    [Fact]
    public async Task UpdateDieMaster_WithDuplicateCodeOfAnotherDie_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedProfileAsync(context, 18, 1);

        var createHandler = new CreateDieMasterCommandHandler(context);
        var res1 = await createHandler.Handle(new CreateDieMasterCommand(new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-ONE",
            DieName = "Die One",
            ProfileId = 18,
            CavityCount = 1,
            StatusId = 5
        }), CancellationToken.None);

        var res2 = await createHandler.Handle(new CreateDieMasterCommand(new CreateDieMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-TWO",
            DieName = "Die Two",
            ProfileId = 18,
            CavityCount = 1,
            StatusId = 5
        }), CancellationToken.None);

        var updateHandler = new UpdateDieMasterCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateDieMasterCommand(new UpdateDieMasterDto
        {
            Id = res2.Data,
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-ONE", // Duplicate!
            DieName = "Die Two Renamed",
            ProfileId = 18,
            CavityCount = 1,
            StatusId = 5
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }
}
