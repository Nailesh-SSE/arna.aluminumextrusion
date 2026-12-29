using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatch.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.HomogenizationBatch.Commands;

public class HomogenizationBatchCommandTests
{
    private static HomogenizationBatchRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new HomogenizationBatchRecordDto { TargetSoakTimeMinutes = 1, BatchNo = "TEST-BatchNo", IsActive = true, ActualSoakTimeMinutes = 1, StartTime = DateTime.UtcNow, OperatorUserId = 1, StatusId = 1, FurnaceMachineProcessId = 1, ActualPeakTemperature = 10m, EndTime = DateTime.UtcNow, TargetTemperature = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateHomogenizationBatch_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var handler = new CreateHomogenizationBatchCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.HomogenizationBatch.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateHomogenizationBatch_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var result = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.HomogenizationBatch.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateHomogenizationBatch_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var result = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateHomogenizationBatch_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var result = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateHomogenizationBatch_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var created = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateHomogenizationBatchCommandHandler(ctx).Handle(
            new UpdateHomogenizationBatchCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.HomogenizationBatch.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateHomogenizationBatchCommandHandler(ctx).Handle(
            new UpdateHomogenizationBatchCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.HomogenizationBatch.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateHomogenizationBatch_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var created = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateHomogenizationBatchCommandHandler(ctx).Handle(
            new UpdateHomogenizationBatchCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateHomogenizationBatch_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var res = await new UpdateHomogenizationBatchCommandHandler(ctx).Handle(
            new UpdateHomogenizationBatchCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteHomogenizationBatch_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var created = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteHomogenizationBatchCommandHandler(ctx).Handle(
            new DeleteHomogenizationBatchCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.HomogenizationBatch.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteHomogenizationBatch_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var created = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteHomogenizationBatchCommandHandler(ctx).Handle(
            new DeleteHomogenizationBatchCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.HomogenizationBatch.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteHomogenizationBatch_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var res = await new DeleteHomogenizationBatchCommandHandler(ctx).Handle(
            new DeleteHomogenizationBatchCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
