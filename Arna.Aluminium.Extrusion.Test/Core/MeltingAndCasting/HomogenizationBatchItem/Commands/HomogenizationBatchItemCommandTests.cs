using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatchItem.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.HomogenizationBatchItem.Commands;

public class HomogenizationBatchItemCommandTests
{
    private static HomogenizationBatchItemRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new HomogenizationBatchItemRecordDto { LossWeight = 10m, WarehouseLocationId = 1, OutputWeight = 10m, OutputLotId = 1, UomId = 1, CastingBatchId = 1, Quantity = 10m, HomogenizationBatchId = 1, IsActive = true, Weight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateHomogenizationBatchItem_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatchItem");
        var handler = new CreateHomogenizationBatchItemCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateHomogenizationBatchItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.HomogenizationBatchItem.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateHomogenizationBatchItem_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatchItem");
        var result = await new CreateHomogenizationBatchItemCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchItemCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.HomogenizationBatchItem.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateHomogenizationBatchItem_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatchItem");
        var result = await new CreateHomogenizationBatchItemCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchItemCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateHomogenizationBatchItem_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatchItem");
        var result = await new CreateHomogenizationBatchItemCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateHomogenizationBatchItem_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatchItem");
        var created = await new CreateHomogenizationBatchItemCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateHomogenizationBatchItemCommandHandler(ctx).Handle(
            new UpdateHomogenizationBatchItemCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.HomogenizationBatchItem.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateHomogenizationBatchItemCommandHandler(ctx).Handle(
            new UpdateHomogenizationBatchItemCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.HomogenizationBatchItem.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateHomogenizationBatchItem_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatchItem");
        var created = await new CreateHomogenizationBatchItemCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateHomogenizationBatchItemCommandHandler(ctx).Handle(
            new UpdateHomogenizationBatchItemCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateHomogenizationBatchItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatchItem");
        var res = await new UpdateHomogenizationBatchItemCommandHandler(ctx).Handle(
            new UpdateHomogenizationBatchItemCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteHomogenizationBatchItem_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatchItem");
        var created = await new CreateHomogenizationBatchItemCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteHomogenizationBatchItemCommandHandler(ctx).Handle(
            new DeleteHomogenizationBatchItemCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.HomogenizationBatchItem.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteHomogenizationBatchItem_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatchItem");
        var created = await new CreateHomogenizationBatchItemCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteHomogenizationBatchItemCommandHandler(ctx).Handle(
            new DeleteHomogenizationBatchItemCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.HomogenizationBatchItem.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteHomogenizationBatchItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatchItem");
        var res = await new DeleteHomogenizationBatchItemCommandHandler(ctx).Handle(
            new DeleteHomogenizationBatchItemCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
