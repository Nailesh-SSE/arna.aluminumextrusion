using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkResult.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.ReworkResult.Commands;

public class ReworkResultCommandTests
{
    private static ReworkResultRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new ReworkResultRecordDto { IsActive = true, GoodWeight = 10m, OutputWIPBatchId = 1, ReworkOrderId = 1, GoodQuantity = 10m, CompletedByUserId = 1, CompletionDate = DateTime.UtcNow, ProductionRejectionId = 1, RejectedWeight = 10m, RejectedQuantity = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateReworkResult_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ReworkResult");
        var handler = new CreateReworkResultCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateReworkResultCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.ReworkResult.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateReworkResult_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkResult");
        var result = await new CreateReworkResultCommandHandler(ctx).Handle(
            new CreateReworkResultCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.ReworkResult.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateReworkResult_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkResult");
        var result = await new CreateReworkResultCommandHandler(ctx).Handle(
            new CreateReworkResultCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateReworkResult_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkResult");
        var result = await new CreateReworkResultCommandHandler(ctx).Handle(
            new CreateReworkResultCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateReworkResult_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ReworkResult");
        var created = await new CreateReworkResultCommandHandler(ctx).Handle(
            new CreateReworkResultCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateReworkResultCommandHandler(ctx).Handle(
            new UpdateReworkResultCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.ReworkResult.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateReworkResultCommandHandler(ctx).Handle(
            new UpdateReworkResultCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.ReworkResult.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateReworkResult_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkResult");
        var created = await new CreateReworkResultCommandHandler(ctx).Handle(
            new CreateReworkResultCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateReworkResultCommandHandler(ctx).Handle(
            new UpdateReworkResultCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateReworkResult_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkResult");
        var res = await new UpdateReworkResultCommandHandler(ctx).Handle(
            new UpdateReworkResultCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteReworkResult_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ReworkResult");
        var created = await new CreateReworkResultCommandHandler(ctx).Handle(
            new CreateReworkResultCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteReworkResultCommandHandler(ctx).Handle(
            new DeleteReworkResultCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.ReworkResult.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteReworkResult_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("ReworkResult");
        var created = await new CreateReworkResultCommandHandler(ctx).Handle(
            new CreateReworkResultCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteReworkResultCommandHandler(ctx).Handle(
            new DeleteReworkResultCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.ReworkResult.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteReworkResult_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkResult");
        var res = await new DeleteReworkResultCommandHandler(ctx).Handle(
            new DeleteReworkResultCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
