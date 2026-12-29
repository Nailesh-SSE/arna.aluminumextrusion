using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ScrapRecovery.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.ScrapRecovery.Commands;

public class ScrapRecoveryCommandTests
{
    private static ScrapRecoveryRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new ScrapRecoveryRecordDto { RecoveryDateTime = DateTime.UtcNow, WarehouseLocationId = 1, RecoveryNo = "TEST-RecoveryNo", UomId = 1, RecoveryQuantity = 10m, ProductionRejectionId = 1, DestinationItemId = 1, RecoveredByUserId = 1, WIPBatchId = 1, RecoveryWeight = 10m, StatusId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateScrapRecovery_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var handler = new CreateScrapRecoveryCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.ScrapRecovery.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateScrapRecovery_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var result = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.ScrapRecovery.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateScrapRecovery_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var result = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateScrapRecovery_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var result = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateScrapRecovery_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var created = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateScrapRecoveryCommandHandler(ctx).Handle(
            new UpdateScrapRecoveryCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.ScrapRecovery.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateScrapRecoveryCommandHandler(ctx).Handle(
            new UpdateScrapRecoveryCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.ScrapRecovery.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateScrapRecovery_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var created = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateScrapRecoveryCommandHandler(ctx).Handle(
            new UpdateScrapRecoveryCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateScrapRecovery_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var res = await new UpdateScrapRecoveryCommandHandler(ctx).Handle(
            new UpdateScrapRecoveryCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteScrapRecovery_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var created = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteScrapRecoveryCommandHandler(ctx).Handle(
            new DeleteScrapRecoveryCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.ScrapRecovery.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteScrapRecovery_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var created = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteScrapRecoveryCommandHandler(ctx).Handle(
            new DeleteScrapRecoveryCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.ScrapRecovery.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteScrapRecovery_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var res = await new DeleteScrapRecoveryCommandHandler(ctx).Handle(
            new DeleteScrapRecoveryCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
