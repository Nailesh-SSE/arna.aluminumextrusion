using Arna.Aluminium.Extrusion.Application.Core.Alloy.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.Alloy.Commands;

public class AlloyCommandTests
{
    [Fact]
    public async Task CreateAlloy_WithValidData_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateAlloyCommandHandler(context);

        var dto = new CreateAlloyDto
        {
            BranchId = 1,
            AlloyCode = "6063",
            AlloyName = "Architectural Aluminium 6063",
            StandardName = "ASTM B221",
            Description = "Standard extrusion alloy with good anodizing properties.",
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateAlloyCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.Alloy.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("6063", saved.AlloyCode);
        Assert.Equal("Architectural Aluminium 6063", saved.AlloyName);
        Assert.Equal(1, saved.BranchId);
        Assert.False(saved.IsDelete);
        Assert.True(saved.IsActive);
    }

    [Fact]
    public async Task CreateAlloy_WithNonExistentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateAlloyCommandHandler(context);

        var dto = new CreateAlloyDto
        {
            BranchId = 9999,
            AlloyCode = "6060",
            AlloyName = "Alloy 6060"
        };

        var result = await handler.Handle(new CreateAlloyCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Selected branch does not exist", result.Message);
    }

    [Fact]
    public async Task CreateAlloy_WithDuplicateCodeInSameBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateAlloyCommandHandler(context);

        var dto1 = new CreateAlloyDto { BranchId = 1, AlloyCode = "6082", AlloyName = "Structural 6082" };
        var res1 = await handler.Handle(new CreateAlloyCommand(dto1), CancellationToken.None);
        Assert.True(res1.IsSuccess);

        var dto2 = new CreateAlloyDto { BranchId = 1, AlloyCode = "6082", AlloyName = "Duplicate Alloy" };
        var res2 = await handler.Handle(new CreateAlloyCommand(dto2), CancellationToken.None);

        Assert.False(res2.IsSuccess);
        Assert.Contains("already exists", res2.Message);
    }

    [Fact]
    public async Task UpdateAlloy_WithValidData_ShouldUpdatePropertiesCorrectly()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateAlloyCommandHandler(context);
        var res = await createHandler.Handle(new CreateAlloyCommand(new CreateAlloyDto
        {
            BranchId = 1,
            AlloyCode = "6005A",
            AlloyName = "Medium Strength 6005A"
        }), CancellationToken.None);

        var updateHandler = new UpdateAlloyCommandHandler(context);
        var updateDto = new UpdateAlloyDto
        {
            Id = res.Data,
            BranchId = 1,
            AlloyCode = "6005A",
            AlloyName = "Updated 6005A Name",
            StandardName = "EN 573-3",
            Description = "Updated description",
            IsActive = true,
            UpdatedBy = 1
        };

        var updateRes = await updateHandler.Handle(new UpdateAlloyCommand(updateDto), CancellationToken.None);
        Assert.True(updateRes.IsSuccess);

        var updated = await context.Alloy.FindAsync(res.Data);
        Assert.NotNull(updated);
        Assert.Equal("Updated 6005A Name", updated.AlloyName);
        Assert.Equal("EN 573-3", updated.StandardName);
        Assert.Equal("Updated description", updated.Description);
    }

    [Fact]
    public async Task UpdateAlloy_WhenAlloyNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var updateHandler = new UpdateAlloyCommandHandler(context);

        var updateDto = new UpdateAlloyDto
        {
            Id = 9999,
            BranchId = 1,
            AlloyCode = "NON_EXIST",
            AlloyName = "Non Existent"
        };

        var result = await updateHandler.Handle(new UpdateAlloyCommand(updateDto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Alloy not found", result.Message);
    }

    [Fact]
    public async Task UpdateAlloy_WithDuplicateCodeOfAnotherAlloy_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateAlloyCommandHandler(context);

        var res1 = await createHandler.Handle(new CreateAlloyCommand(new CreateAlloyDto
        {
            BranchId = 1,
            AlloyCode = "ALLOY-1",
            AlloyName = "Alloy One"
        }), CancellationToken.None);

        var res2 = await createHandler.Handle(new CreateAlloyCommand(new CreateAlloyDto
        {
            BranchId = 1,
            AlloyCode = "ALLOY-2",
            AlloyName = "Alloy Two"
        }), CancellationToken.None);

        var updateHandler = new UpdateAlloyCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateAlloyCommand(new UpdateAlloyDto
        {
            Id = res2.Data,
            BranchId = 1,
            AlloyCode = "ALLOY-1", // duplicate of alloy 1
            AlloyName = "Alloy Two Renamed"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task DeleteAlloy_ReferencedByActiveProfile_ShouldBePrevented()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateAlloyCommandHandler(context);
        var res = await createHandler.Handle(new CreateAlloyCommand(new CreateAlloyDto
        {
            BranchId = 1,
            AlloyCode = "6101",
            AlloyName = "Electrical Alloy 6101"
        }), CancellationToken.None);

        // Add a profile referencing this alloy
        context.ProfileMaster.Add(new ProfileMasterEntity
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-BUSBAR-01",
            ProfileName = "Busbar Section",
            AlloyId = res.Data,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var deleteHandler = new DeleteAlloyCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteAlloyCommand(res.Data), CancellationToken.None);

        Assert.False(deleteRes.IsSuccess);
        Assert.Contains("referencing it", deleteRes.Message);
    }

    [Fact]
    public async Task DeleteAlloy_WhenUnreferenced_ShouldSoftDeleteSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateAlloyCommandHandler(context);
        var res = await createHandler.Handle(new CreateAlloyCommand(new CreateAlloyDto
        {
            BranchId = 1,
            AlloyCode = "6061-T6",
            AlloyName = "Structural 6061"
        }), CancellationToken.None);

        var deleteHandler = new DeleteAlloyCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteAlloyCommand(res.Data), CancellationToken.None);

        Assert.True(deleteRes.IsSuccess);
        var deleted = await context.Alloy.FindAsync(res.Data);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDelete);
    }

    [Fact]
    public async Task DeleteAlloy_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var deleteHandler = new DeleteAlloyCommandHandler(context);

        var result = await deleteHandler.Handle(new DeleteAlloyCommand(9999), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Alloy not found", result.Message);
    }
}
