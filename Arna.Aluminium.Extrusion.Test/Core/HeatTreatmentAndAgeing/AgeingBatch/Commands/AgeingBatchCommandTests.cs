using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatch.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingBatch.Commands;

public class AgeingBatchCommandTests
{
    private static AgeingBatchRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new AgeingBatchRecordDto { AgeingPlanId = 1, IsActive = true, ChargeShiftId = 1, ActualSoakTimeMinutes = 1, StartTime = DateTime.UtcNow, TargetTemperature = 10m, OperatorUserId = 1, FurnaceId = 1, StatusId = 1, ActualPeakTemperature = 10m, EndTime = DateTime.UtcNow, Code = "TEST-Code", TargetSoakTimeMinutes = 1, ChargeDate = DateTime.UtcNow };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateAgeingBatch_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingBatch");
        var handler = new CreateAgeingBatchRecordCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateAgeingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.AgeingBatch.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateAgeingBatch_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatch");
        var result = await new CreateAgeingBatchRecordCommandHandler(ctx).Handle(
            new CreateAgeingBatchRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.AgeingBatch.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateAgeingBatch_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatch");
        var result = await new CreateAgeingBatchRecordCommandHandler(ctx).Handle(
            new CreateAgeingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateAgeingBatch_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatch");
        var result = await new CreateAgeingBatchRecordCommandHandler(ctx).Handle(
            new CreateAgeingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateAgeingBatch_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingBatch");
        var created = await new CreateAgeingBatchRecordCommandHandler(ctx).Handle(
            new CreateAgeingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateAgeingBatchCommandHandler(ctx).Handle(
            new UpdateAgeingBatchCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.AgeingBatch.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateAgeingBatchCommandHandler(ctx).Handle(
            new UpdateAgeingBatchCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.AgeingBatch.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateAgeingBatch_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatch");
        var created = await new CreateAgeingBatchRecordCommandHandler(ctx).Handle(
            new CreateAgeingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateAgeingBatchCommandHandler(ctx).Handle(
            new UpdateAgeingBatchCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateAgeingBatch_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatch");
        var res = await new UpdateAgeingBatchCommandHandler(ctx).Handle(
            new UpdateAgeingBatchCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteAgeingBatch_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingBatch");
        var created = await new CreateAgeingBatchRecordCommandHandler(ctx).Handle(
            new CreateAgeingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteAgeingBatchCommandHandler(ctx).Handle(
            new DeleteAgeingBatchCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.AgeingBatch.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteAgeingBatch_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingBatch");
        var created = await new CreateAgeingBatchRecordCommandHandler(ctx).Handle(
            new CreateAgeingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteAgeingBatchCommandHandler(ctx).Handle(
            new DeleteAgeingBatchCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.AgeingBatch.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteAgeingBatch_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatch");
        var res = await new DeleteAgeingBatchCommandHandler(ctx).Handle(
            new DeleteAgeingBatchCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
