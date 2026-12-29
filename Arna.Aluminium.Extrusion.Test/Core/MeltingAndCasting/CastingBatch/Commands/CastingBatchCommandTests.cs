using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingBatch.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.CastingBatch.Commands;

public class CastingBatchCommandTests
{
    private static CastingBatchRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new CastingBatchRecordDto { OutputUomId = 1, BatchNo = "TEST-BatchNo", AlloyId = 1, WarehouseLocationId = 1, NoOfBillets = 1, BilletCastMasterId = 1, StartTime = DateTime.UtcNow, MachineId = 1, OutputQuantity = 10m, OutputLotId = 1, OperatorUserId = 1, LossWeight = 10m, StatusId = 1, IsActive = true, EndTime = DateTime.UtcNow, Diameter = 10m, Weight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateCastingBatch_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var handler = new CreateCastingBatchRecordCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.CastingBatch.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateCastingBatch_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var result = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.CastingBatch.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateCastingBatch_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var result = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateCastingBatch_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var result = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateCastingBatch_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var created = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateCastingBatchCommandHandler(ctx).Handle(
            new UpdateCastingBatchCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.CastingBatch.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateCastingBatchCommandHandler(ctx).Handle(
            new UpdateCastingBatchCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.CastingBatch.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateCastingBatch_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var created = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateCastingBatchCommandHandler(ctx).Handle(
            new UpdateCastingBatchCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateCastingBatch_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var res = await new UpdateCastingBatchCommandHandler(ctx).Handle(
            new UpdateCastingBatchCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteCastingBatch_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var created = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteCastingBatchCommandHandler(ctx).Handle(
            new DeleteCastingBatchCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.CastingBatch.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteCastingBatch_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var created = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteCastingBatchCommandHandler(ctx).Handle(
            new DeleteCastingBatchCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.CastingBatch.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteCastingBatch_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var res = await new DeleteCastingBatchCommandHandler(ctx).Handle(
            new DeleteCastingBatchCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
