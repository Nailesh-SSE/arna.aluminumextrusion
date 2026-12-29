using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransaction.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.WIPTransaction.Commands;

public class WIPTransactionCommandTests
{
    private static WIPTransactionRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new WIPTransactionRecordDto { ReversalOfTransactionId = 1, Direction = "TEST-Direction", ReferenceNo = "TEST-ReferenceNo", TransactionNo = "TEST-TransactionNo", ToLocationId = 1, ToProcessId = 1, IsActive = true, WIPTransferReceiptId = 1, RelatedWIPBatchId = 1, Quantity = 10m, UomId = 1, TransactionDate = DateTime.UtcNow, PerformedByUserId = 1, FromProcessId = 1, WIPTransferId = 1, TransactionType = "TEST-TransactionType", EventKey = Guid.NewGuid(), Weight = 10m, ReasonCodeId = 1, WIPBatchId = 1, ProductionOperationId = 1, FromLocationId = 1, ProductionOutputId = 1, LegNo = 1, ProductionRejectionId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateWIPTransaction_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var handler = new CreateWIPTransactionCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateWIPTransactionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.WIPTransaction.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateWIPTransaction_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var result = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.WIPTransaction.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateWIPTransaction_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var result = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateWIPTransaction_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var result = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateWIPTransaction_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var created = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateWIPTransactionCommandHandler(ctx).Handle(
            new UpdateWIPTransactionCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.WIPTransaction.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateWIPTransactionCommandHandler(ctx).Handle(
            new UpdateWIPTransactionCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.WIPTransaction.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateWIPTransaction_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var created = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateWIPTransactionCommandHandler(ctx).Handle(
            new UpdateWIPTransactionCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateWIPTransaction_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var res = await new UpdateWIPTransactionCommandHandler(ctx).Handle(
            new UpdateWIPTransactionCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteWIPTransaction_ImmutableLedgerRecord_ShouldBeBlockedAndRetained()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var created = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteWIPTransactionCommandHandler(ctx).Handle(
            new DeleteWIPTransactionCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.False(deleted.IsSuccess);
        var saved = await ctx.WIPTransaction.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }
}
