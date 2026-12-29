using Arna.Aluminium.Extrusion.Application.Core.PackingType.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingType.Commands;

public class PackingTypeCommandTests
{
    [Fact]
    public async Task CreatePackingType_WithValidData_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreatePackingTypeCommandHandler(context);

        var dto = new CreatePackingTypeDto
        {
            BranchId = 1,
            PackingTypeCode = "PKG-WOOD-CRATE",
            PackingTypeName = "Wooden Box Packaging with Interleaving Paper",
            Description = "Standard export packing for architectural sections.",
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreatePackingTypeCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.PackingType.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("PKG-WOOD-CRATE", saved.PackingTypeCode);
        Assert.Equal("Wooden Box Packaging with Interleaving Paper", saved.PackingTypeName);
        Assert.False(saved.IsDelete);
        Assert.True(saved.IsActive);
    }

    [Fact]
    public async Task CreatePackingType_WithNonExistentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreatePackingTypeCommandHandler(context);

        var dto = new CreatePackingTypeDto
        {
            BranchId = 9999,
            PackingTypeCode = "PKG-NO-COMP",
            PackingTypeName = "No Comp Packing"
        };

        var result = await handler.Handle(new CreatePackingTypeCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Selected branch does not exist", result.Message);
    }

    [Fact]
    public async Task CreatePackingType_WithDuplicateCodeInSameBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreatePackingTypeCommandHandler(context);

        var dto1 = new CreatePackingTypeDto { BranchId = 1, PackingTypeCode = "PKG-STRAP", PackingTypeName = "Steel Strap" };
        var res1 = await handler.Handle(new CreatePackingTypeCommand(dto1), CancellationToken.None);
        Assert.True(res1.IsSuccess);

        var dto2 = new CreatePackingTypeDto { BranchId = 1, PackingTypeCode = "PKG-STRAP", PackingTypeName = "Duplicate Strap" };
        var result = await handler.Handle(new CreatePackingTypeCommand(dto2), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdatePackingType_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreatePackingTypeCommandHandler(context);

        var createRes = await createHandler.Handle(new CreatePackingTypeCommand(new CreatePackingTypeDto
        {
            BranchId = 1,
            PackingTypeCode = "PKG-POLY",
            PackingTypeName = "Polythene Wrap"
        }), CancellationToken.None);

        var updateHandler = new UpdatePackingTypeCommandHandler(context);
        var updateDto = new UpdatePackingTypeDto
        {
            Id = createRes.Data,
            BranchId = 1,
            PackingTypeCode = "PKG-POLY",
            PackingTypeName = "Polythene Shrink Film Wrap",
            Description = "Heavy duty protective wrapping",
            IsActive = true,
            UpdatedBy = 1
        };

        var updateRes = await updateHandler.Handle(new UpdatePackingTypeCommand(updateDto), CancellationToken.None);

        Assert.True(updateRes.IsSuccess);
        var updated = await context.PackingType.FindAsync(createRes.Data);
        Assert.NotNull(updated);
        Assert.Equal("Polythene Shrink Film Wrap", updated.PackingTypeName);
        Assert.Equal("Heavy duty protective wrapping", updated.Description);
    }

    [Fact]
    public async Task UpdatePackingType_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var updateHandler = new UpdatePackingTypeCommandHandler(context);

        var result = await updateHandler.Handle(new UpdatePackingTypeCommand(new UpdatePackingTypeDto
        {
            Id = 9999,
            BranchId = 1,
            PackingTypeCode = "NONE",
            PackingTypeName = "None"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Packing type not found", result.Message);
    }

    [Fact]
    public async Task UpdatePackingType_WithDuplicateCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreatePackingTypeCommandHandler(context);

        await createHandler.Handle(new CreatePackingTypeCommand(new CreatePackingTypeDto
        {
            BranchId = 1,
            PackingTypeCode = "PKG-A",
            PackingTypeName = "Packing A"
        }), CancellationToken.None);

        var resB = await createHandler.Handle(new CreatePackingTypeCommand(new CreatePackingTypeDto
        {
            BranchId = 1,
            PackingTypeCode = "PKG-B",
            PackingTypeName = "Packing B"
        }), CancellationToken.None);

        var updateHandler = new UpdatePackingTypeCommandHandler(context);
        var result = await updateHandler.Handle(new UpdatePackingTypeCommand(new UpdatePackingTypeDto
        {
            Id = resB.Data,
            BranchId = 1,
            PackingTypeCode = "PKG-A", // Duplicate!
            PackingTypeName = "Renamed"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task DeletePackingType_ShouldPerformSoftDelete()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreatePackingTypeCommandHandler(context);

        var createRes = await createHandler.Handle(new CreatePackingTypeCommand(new CreatePackingTypeDto
        {
            BranchId = 1,
            PackingTypeCode = "PKG-DEL",
            PackingTypeName = "To Delete"
        }), CancellationToken.None);

        var deleteHandler = new DeletePackingTypeCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeletePackingTypeCommand(createRes.Data), CancellationToken.None);

        Assert.True(deleteRes.IsSuccess);
        var entity = await context.PackingType.FindAsync(createRes.Data);
        Assert.NotNull(entity);
        Assert.True(entity.IsDelete);
    }

    [Fact]
    public async Task DeletePackingType_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var deleteHandler = new DeletePackingTypeCommandHandler(context);

        var result = await deleteHandler.Handle(new DeletePackingTypeCommand(9999), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Packing type not found", result.Message);
    }
}
