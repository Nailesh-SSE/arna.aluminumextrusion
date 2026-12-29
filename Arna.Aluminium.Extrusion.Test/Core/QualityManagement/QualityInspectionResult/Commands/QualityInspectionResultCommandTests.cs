using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionResult.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityInspectionResult.Commands;

public class QualityInspectionResultCommandTests
{
    private static QualityInspectionResultRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityInspectionResultRecordDto { QualityCheckId = 1, TextValue = "TEST-TextValue", QualityInspectionSampleId = 1, UomId = 1, IsActive = true, UpperLimit = 10m, MeasuredValue = 10m, QualityParameterId = 1, QualityPlanCheckpointParameterId = 1, TestCode = "TEST-TestCode", LowerLimit = 10m, ResultStatus = "TEST-ResultStatus" };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateQualityInspectionResult_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var handler = new CreateQualityInspectionResultCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.QualityInspectionResult.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateQualityInspectionResult_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var result = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.QualityInspectionResult.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateQualityInspectionResult_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var result = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateQualityInspectionResult_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var result = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityInspectionResult_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var created = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateQualityInspectionResultCommandHandler(ctx).Handle(
            new UpdateQualityInspectionResultCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.QualityInspectionResult.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateQualityInspectionResultCommandHandler(ctx).Handle(
            new UpdateQualityInspectionResultCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.QualityInspectionResult.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateQualityInspectionResult_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var created = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateQualityInspectionResultCommandHandler(ctx).Handle(
            new UpdateQualityInspectionResultCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityInspectionResult_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var res = await new UpdateQualityInspectionResultCommandHandler(ctx).Handle(
            new UpdateQualityInspectionResultCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteQualityInspectionResult_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var created = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteQualityInspectionResultCommandHandler(ctx).Handle(
            new DeleteQualityInspectionResultCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.QualityInspectionResult.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteQualityInspectionResult_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var created = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteQualityInspectionResultCommandHandler(ctx).Handle(
            new DeleteQualityInspectionResultCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.QualityInspectionResult.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteQualityInspectionResult_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var res = await new DeleteQualityInspectionResultCommandHandler(ctx).Handle(
            new DeleteQualityInspectionResultCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
