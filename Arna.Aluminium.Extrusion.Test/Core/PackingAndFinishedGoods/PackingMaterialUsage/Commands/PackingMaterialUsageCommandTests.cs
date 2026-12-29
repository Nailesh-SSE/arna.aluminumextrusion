using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingMaterialUsage.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingMaterialUsage.Commands;

public class PackingMaterialUsageCommandTests
{
    private static PackingMaterialUsageRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new PackingMaterialUsageRecordDto { IsActive = true, UomId = 1, StockBalanceId = 1, BundleId = 1, PackingMaterialId = 1, Quantity = 10m, RequestKey = Guid.NewGuid(), ReversalOfUsageId = 1, Weight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreatePackingMaterialUsage_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var handler = new CreatePackingMaterialUsageCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.PackingMaterialUsage.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreatePackingMaterialUsage_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var result = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.PackingMaterialUsage.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreatePackingMaterialUsage_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var result = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreatePackingMaterialUsage_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var result = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdatePackingMaterialUsage_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var created = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdatePackingMaterialUsageCommandHandler(ctx).Handle(
            new UpdatePackingMaterialUsageCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.PackingMaterialUsage.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdatePackingMaterialUsageCommandHandler(ctx).Handle(
            new UpdatePackingMaterialUsageCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.PackingMaterialUsage.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdatePackingMaterialUsage_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var created = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdatePackingMaterialUsageCommandHandler(ctx).Handle(
            new UpdatePackingMaterialUsageCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdatePackingMaterialUsage_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var res = await new UpdatePackingMaterialUsageCommandHandler(ctx).Handle(
            new UpdatePackingMaterialUsageCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeletePackingMaterialUsage_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var created = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeletePackingMaterialUsageCommandHandler(ctx).Handle(
            new DeletePackingMaterialUsageCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.PackingMaterialUsage.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeletePackingMaterialUsage_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var created = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeletePackingMaterialUsageCommandHandler(ctx).Handle(
            new DeletePackingMaterialUsageCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.PackingMaterialUsage.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeletePackingMaterialUsage_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var res = await new DeletePackingMaterialUsageCommandHandler(ctx).Handle(
            new DeletePackingMaterialUsageCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
