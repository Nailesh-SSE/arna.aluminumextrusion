using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlan.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityPlan.Commands;

public class QualityPlanCommandTests
{
    private static QualityPlanRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityPlanRecordDto { QualityPlanCode = "TEST-QualityPlanCode", VersionNo = 1, EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow), StatusId = 1, CustomerId = 1, EffectiveTo = DateOnly.FromDateTime(DateTime.UtcNow), IsActive = true, ProfileId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateQualityPlan_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var handler = new CreateQualityPlanRecordCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.QualityPlan.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateQualityPlan_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var result = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.QualityPlan.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateQualityPlan_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var result = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateQualityPlan_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var result = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityPlan_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var created = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateQualityPlanCommandHandler(ctx).Handle(
            new UpdateQualityPlanCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.QualityPlan.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateQualityPlanCommandHandler(ctx).Handle(
            new UpdateQualityPlanCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.QualityPlan.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateQualityPlan_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var created = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateQualityPlanCommandHandler(ctx).Handle(
            new UpdateQualityPlanCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateQualityPlan_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var res = await new UpdateQualityPlanCommandHandler(ctx).Handle(
            new UpdateQualityPlanCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteQualityPlan_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var created = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteQualityPlanCommandHandler(ctx).Handle(
            new DeleteQualityPlanCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.QualityPlan.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteQualityPlan_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var created = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteQualityPlanCommandHandler(ctx).Handle(
            new DeleteQualityPlanCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.QualityPlan.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteQualityPlan_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var res = await new DeleteQualityPlanCommandHandler(ctx).Handle(
            new DeleteQualityPlanCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
