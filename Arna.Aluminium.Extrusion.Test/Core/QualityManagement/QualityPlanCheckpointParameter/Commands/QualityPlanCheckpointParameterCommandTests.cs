using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpointParameter.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityPlanCheckpointParameter.Commands;

public class QualityPlanCheckpointParameterCommandTests
{
    private static QualityPlanCheckpointParameterRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityPlanCheckpointParameterRecordDto { IsActive = true, SamplingUomId = 1, SpecificationText = "TEST-SpecificationText", SequenceNo = 1, SamplingQuantity = 10m, UpperLimit = 10m, TargetValue = 10m, QualityParameterId = 1, IsMandatory = true, QualityPlanCheckpointId = 1, LowerLimit = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateQualityPlanCheckpointParameter_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var handler = new CreateQualityPlanCheckpointParameterCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.QualityPlanCheckpointParameter.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateQualityPlanCheckpointParameter_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var result = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.QualityPlanCheckpointParameter.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateQualityPlanCheckpointParameter_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var result = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateQualityPlanCheckpointParameter_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var result = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityPlanCheckpointParameter_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var created = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new UpdateQualityPlanCheckpointParameterCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.QualityPlanCheckpointParameter.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new UpdateQualityPlanCheckpointParameterCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.QualityPlanCheckpointParameter.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateQualityPlanCheckpointParameter_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var created = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new UpdateQualityPlanCheckpointParameterCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityPlanCheckpointParameter_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var res = await new UpdateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new UpdateQualityPlanCheckpointParameterCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteQualityPlanCheckpointParameter_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var created = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new DeleteQualityPlanCheckpointParameterCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.QualityPlanCheckpointParameter.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteQualityPlanCheckpointParameter_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var created = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new DeleteQualityPlanCheckpointParameterCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.QualityPlanCheckpointParameter.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteQualityPlanCheckpointParameter_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var res = await new DeleteQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new DeleteQualityPlanCheckpointParameterCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
