using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransferReceipt.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.WIPTransferReceipt.Commands;

public class WIPTransferReceiptCommandTests
{
    private static WIPTransferReceiptRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new WIPTransferReceiptRecordDto { ReversalOfReceiptId = 1, IsActive = true, ReceivedByUserId = 1, UomId = 1, ReceivedDateTime = DateTime.UtcNow, ReceiptNo = "TEST-ReceiptNo", ReceivedQuantity = 10m, RequestKey = Guid.NewGuid(), WIPTransferId = 1, ReceivedWeight = 10m, ReasonCodeId = 1, DestinationWIPBatchId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateWIPTransferReceipt_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var handler = new CreateWIPTransferReceiptCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.WIPTransferReceipt.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateWIPTransferReceipt_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var result = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.WIPTransferReceipt.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateWIPTransferReceipt_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var result = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateWIPTransferReceipt_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var result = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateWIPTransferReceipt_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var created = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateWIPTransferReceiptCommandHandler(ctx).Handle(
            new UpdateWIPTransferReceiptCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.WIPTransferReceipt.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateWIPTransferReceiptCommandHandler(ctx).Handle(
            new UpdateWIPTransferReceiptCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.WIPTransferReceipt.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateWIPTransferReceipt_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var created = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateWIPTransferReceiptCommandHandler(ctx).Handle(
            new UpdateWIPTransferReceiptCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateWIPTransferReceipt_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var res = await new UpdateWIPTransferReceiptCommandHandler(ctx).Handle(
            new UpdateWIPTransferReceiptCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteWIPTransferReceipt_ImmutableLedgerRecord_ShouldBeBlockedAndRetained()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var created = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteWIPTransferReceiptCommandHandler(ctx).Handle(
            new DeleteWIPTransferReceiptCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.False(deleted.IsSuccess);
        var saved = await ctx.WIPTransferReceipt.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }
}
