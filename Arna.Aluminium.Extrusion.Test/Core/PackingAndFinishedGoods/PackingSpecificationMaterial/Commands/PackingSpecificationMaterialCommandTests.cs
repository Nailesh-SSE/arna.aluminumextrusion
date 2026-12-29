using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Commands;

public class PackingSpecificationMaterialCommandTests
{
    private static PackingSpecificationMaterialRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new PackingSpecificationMaterialRecordDto { IsMandatory = true, MaterialInstruction = "TEST-MaterialInstruction", UomId = 1, QuantityPerBundle = 10m, PackingSpecificationId = 1, PackingMaterialId = 1, SequenceNo = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreatePackingSpecificationMaterial_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var handler = new CreatePackingSpecificationMaterialCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.PackingSpecificationMaterial.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreatePackingSpecificationMaterial_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var result = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.PackingSpecificationMaterial.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreatePackingSpecificationMaterial_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var result = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreatePackingSpecificationMaterial_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var result = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdatePackingSpecificationMaterial_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var created = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new UpdatePackingSpecificationMaterialCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.PackingSpecificationMaterial.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new UpdatePackingSpecificationMaterialCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.PackingSpecificationMaterial.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdatePackingSpecificationMaterial_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var created = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new UpdatePackingSpecificationMaterialCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdatePackingSpecificationMaterial_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var res = await new UpdatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new UpdatePackingSpecificationMaterialCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeletePackingSpecificationMaterial_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var created = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeletePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new DeletePackingSpecificationMaterialCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.PackingSpecificationMaterial.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeletePackingSpecificationMaterial_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var created = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeletePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new DeletePackingSpecificationMaterialCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.PackingSpecificationMaterial.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeletePackingSpecificationMaterial_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var res = await new DeletePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new DeletePackingSpecificationMaterialCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
