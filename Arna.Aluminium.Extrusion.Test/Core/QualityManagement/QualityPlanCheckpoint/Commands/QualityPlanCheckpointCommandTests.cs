using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpoint.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityPlanCheckpoint.Commands;

public class QualityPlanCheckpointCommandTests
{
    private static QualityPlanCheckpointRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityPlanCheckpointRecordDto { CheckpointCode = "TEST-CheckpointCode", CheckpointName = "TEST-CheckpointName", InspectionType = "TEST-InspectionType", SequenceNo = 1, IsActive = true, IsMandatory = true, ProcessId = 1, Description = "TEST-Description", QualityPlanId = 1, SamplingMethod = "TEST-SamplingMethod" };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateQualityPlanCheckpoint_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var handler = new CreateQualityPlanCheckpointCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.QualityPlanCheckpoint.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateQualityPlanCheckpoint_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var result = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.QualityPlanCheckpoint.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateQualityPlanCheckpoint_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var result = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateQualityPlanCheckpoint_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var result = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityPlanCheckpoint_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var created = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new UpdateQualityPlanCheckpointCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.QualityPlanCheckpoint.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new UpdateQualityPlanCheckpointCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.QualityPlanCheckpoint.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateQualityPlanCheckpoint_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var created = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new UpdateQualityPlanCheckpointCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityPlanCheckpoint_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var res = await new UpdateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new UpdateQualityPlanCheckpointCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteQualityPlanCheckpoint_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var created = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteQualityPlanCheckpointCommandHandler(ctx).Handle(
            new DeleteQualityPlanCheckpointCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.QualityPlanCheckpoint.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteQualityPlanCheckpoint_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var created = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteQualityPlanCheckpointCommandHandler(ctx).Handle(
            new DeleteQualityPlanCheckpointCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.QualityPlanCheckpoint.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteQualityPlanCheckpoint_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var res = await new DeleteQualityPlanCheckpointCommandHandler(ctx).Handle(
            new DeleteQualityPlanCheckpointCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
