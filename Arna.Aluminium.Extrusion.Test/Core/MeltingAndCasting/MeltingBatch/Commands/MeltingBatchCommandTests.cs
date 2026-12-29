using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingBatch.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingBatch.Commands;

public class MeltingBatchCommandTests
{
    private static MeltingBatchRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new MeltingBatchRecordDto { TargetAlloyId = 1, OperatorUserId = 1, TotalOutputWeight = 10m, HeatNo = "TEST-HeatNo", SupervisorUserId = 1, TotalInputWeight = 10m, StartTime = DateTime.UtcNow, MachineId = 1, StatusId = 1, IsActive = true, EndTime = DateTime.UtcNow, Code = "TEST-Code", ActualAlloyId = 1, RejectedWeight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateMeltingBatch_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var handler = new CreateMeltingBatchRecordCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.MeltingBatch.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateMeltingBatch_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var result = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.MeltingBatch.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateMeltingBatch_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var result = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateMeltingBatch_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var result = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateMeltingBatch_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var created = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateMeltingBatchCommandHandler(ctx).Handle(
            new UpdateMeltingBatchCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.MeltingBatch.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateMeltingBatchCommandHandler(ctx).Handle(
            new UpdateMeltingBatchCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.MeltingBatch.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateMeltingBatch_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var created = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateMeltingBatchCommandHandler(ctx).Handle(
            new UpdateMeltingBatchCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateMeltingBatch_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var res = await new UpdateMeltingBatchCommandHandler(ctx).Handle(
            new UpdateMeltingBatchCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteMeltingBatch_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var created = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteMeltingBatchCommandHandler(ctx).Handle(
            new DeleteMeltingBatchCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.MeltingBatch.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteMeltingBatch_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var created = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteMeltingBatchCommandHandler(ctx).Handle(
            new DeleteMeltingBatchCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.MeltingBatch.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteMeltingBatch_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var res = await new DeleteMeltingBatchCommandHandler(ctx).Handle(
            new DeleteMeltingBatchCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
