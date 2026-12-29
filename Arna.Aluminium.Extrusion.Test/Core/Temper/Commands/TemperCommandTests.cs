using Arna.Aluminium.Extrusion.Application.Core.Temper.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.Temper.Commands;

public class TemperCommandTests
{
    [Fact]
    public async Task CreateTemper_WithValidData_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateTemperCommandHandler(context);

        var dto = new CreateTemperDto
        {
            BranchId = 1,
            TemperCode = "T6",
            TemperName = "Solution heat treated and artificially aged",
            TemperType = "Thermally Treated",
            Description = "Standard structural heat treatment condition.",
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateTemperCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.Temper.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("T6", saved.TemperCode);
        Assert.Equal("Solution heat treated and artificially aged", saved.TemperName);
        Assert.False(saved.IsDelete);
        Assert.True(saved.IsActive);
    }

    [Fact]
    public async Task CreateTemper_WithNonExistentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateTemperCommandHandler(context);

        var dto = new CreateTemperDto
        {
            BranchId = 9999,
            TemperCode = "T1",
            TemperName = "Cooled from an elevated temperature"
        };

        var result = await handler.Handle(new CreateTemperCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Selected branch does not exist", result.Message);
    }

    [Fact]
    public async Task CreateTemper_WithDuplicateCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateTemperCommandHandler(context);

        await handler.Handle(new CreateTemperCommand(new CreateTemperDto
        {
            BranchId = 1,
            TemperCode = "T4",
            TemperName = "Naturally Aged"
        }), CancellationToken.None);

        var result = await handler.Handle(new CreateTemperCommand(new CreateTemperDto
        {
            BranchId = 1,
            TemperCode = "T4",
            TemperName = "Duplicate T4"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdateTemper_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateTemperCommandHandler(context);

        var createRes = await createHandler.Handle(new CreateTemperCommand(new CreateTemperDto
        {
            BranchId = 1,
            TemperCode = "T5",
            TemperName = "Artificially Aged Only"
        }), CancellationToken.None);

        var updateHandler = new UpdateTemperCommandHandler(context);
        var updateDto = new UpdateTemperDto
        {
            Id = createRes.Data,
            BranchId = 1,
            TemperCode = "T5",
            TemperName = "Cooled from elevated temperature and artificially aged",
            TemperType = "Thermal",
            Description = "Standard commercial extrusion temper",
            IsActive = true,
            UpdatedBy = 1
        };

        var updateRes = await updateHandler.Handle(new UpdateTemperCommand(updateDto), CancellationToken.None);

        Assert.True(updateRes.IsSuccess);
        var updated = await context.Temper.FindAsync(createRes.Data);
        Assert.NotNull(updated);
        Assert.Equal("Cooled from elevated temperature and artificially aged", updated.TemperName);
        Assert.Equal("Thermal", updated.TemperType);
    }

    [Fact]
    public async Task UpdateTemper_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var updateHandler = new UpdateTemperCommandHandler(context);

        var result = await updateHandler.Handle(new UpdateTemperCommand(new UpdateTemperDto
        {
            Id = 9999,
            BranchId = 1,
            TemperCode = "NONE",
            TemperName = "None"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Temper not found", result.Message);
    }

    [Fact]
    public async Task UpdateTemper_WithDuplicateCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateTemperCommandHandler(context);

        await createHandler.Handle(new CreateTemperCommand(new CreateTemperDto
        {
            BranchId = 1,
            TemperCode = "T51",
            TemperName = "Temper 51"
        }), CancellationToken.None);

        var res2 = await createHandler.Handle(new CreateTemperCommand(new CreateTemperDto
        {
            BranchId = 1,
            TemperCode = "T52",
            TemperName = "Temper 52"
        }), CancellationToken.None);

        var updateHandler = new UpdateTemperCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateTemperCommand(new UpdateTemperDto
        {
            Id = res2.Data,
            BranchId = 1,
            TemperCode = "T51", // Duplicate!
            TemperName = "Temper 52 Renamed"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task DeleteTemper_ReferencedByProfile_ShouldBePrevented()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateTemperCommandHandler(context);

        var res = await createHandler.Handle(new CreateTemperCommand(new CreateTemperDto
        {
            BranchId = 1,
            TemperCode = "T66",
            TemperName = "High strength structural temper"
        }), CancellationToken.None);

        context.ProfileMaster.Add(new ProfileMasterEntity
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-T66-ARCH",
            ProfileName = "T66 Profile",
            AlloyId = 1,
            TemperId = res.Data,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var deleteHandler = new DeleteTemperCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteTemperCommand(res.Data), CancellationToken.None);

        Assert.False(deleteRes.IsSuccess);
        Assert.Contains("active Profiles are referencing it", deleteRes.Message);
    }

    [Fact]
    public async Task DeleteTemper_WhenUnreferenced_ShouldSoftDeleteSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateTemperCommandHandler(context);

        var res = await createHandler.Handle(new CreateTemperCommand(new CreateTemperDto
        {
            BranchId = 1,
            TemperCode = "T-DEL",
            TemperName = "To Delete"
        }), CancellationToken.None);

        var deleteHandler = new DeleteTemperCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteTemperCommand(res.Data), CancellationToken.None);

        Assert.True(deleteRes.IsSuccess);
        var entity = await context.Temper.FindAsync(res.Data);
        Assert.NotNull(entity);
        Assert.True(entity.IsDelete);
    }

    [Fact]
    public async Task DeleteTemper_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var deleteHandler = new DeleteTemperCommandHandler(context);

        var result = await deleteHandler.Handle(new DeleteTemperCommand(9999), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Temper not found", result.Message);
    }
}
