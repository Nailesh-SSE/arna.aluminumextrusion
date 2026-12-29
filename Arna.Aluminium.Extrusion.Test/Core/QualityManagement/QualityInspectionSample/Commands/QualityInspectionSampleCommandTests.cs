using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionSample.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityInspectionSample.Commands;

public class QualityInspectionSampleCommandTests
{
    private static QualityInspectionSampleRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityInspectionSampleRecordDto { IsActive = true, UomId = 1, Quantity = 10m, SampleIdentifier = "TEST-SampleIdentifier", SampleNo = "TEST-SampleNo", QualityCheckId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateQualityInspectionSample_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var handler = new CreateQualityInspectionSampleCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.QualityInspectionSample.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateQualityInspectionSample_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var result = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.QualityInspectionSample.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateQualityInspectionSample_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var result = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateQualityInspectionSample_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var result = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityInspectionSample_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var created = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateQualityInspectionSampleCommandHandler(ctx).Handle(
            new UpdateQualityInspectionSampleCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.QualityInspectionSample.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateQualityInspectionSampleCommandHandler(ctx).Handle(
            new UpdateQualityInspectionSampleCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.QualityInspectionSample.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateQualityInspectionSample_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var created = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateQualityInspectionSampleCommandHandler(ctx).Handle(
            new UpdateQualityInspectionSampleCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityInspectionSample_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var res = await new UpdateQualityInspectionSampleCommandHandler(ctx).Handle(
            new UpdateQualityInspectionSampleCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteQualityInspectionSample_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var created = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteQualityInspectionSampleCommandHandler(ctx).Handle(
            new DeleteQualityInspectionSampleCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.QualityInspectionSample.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteQualityInspectionSample_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var created = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteQualityInspectionSampleCommandHandler(ctx).Handle(
            new DeleteQualityInspectionSampleCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.QualityInspectionSample.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteQualityInspectionSample_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var res = await new DeleteQualityInspectionSampleCommandHandler(ctx).Handle(
            new DeleteQualityInspectionSampleCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
