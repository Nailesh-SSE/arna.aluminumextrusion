using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsTransaction.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.FinishedGoodsTransaction.Commands;

public class FinishedGoodsTransactionCommandTests
{
    private static FinishedGoodsTransactionRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new FinishedGoodsTransactionRecordDto { WarehouseId = 1, TransactionType = "TEST-TransactionType", UomId = 1, ReversalOfTransactionId = 1, BundleId = 1, TransactionDate = DateTime.UtcNow, Quantity = 10m, RequestKey = Guid.NewGuid(), IsActive = true, FromLocationId = 1, PerformedByUserId = 1, ToLocationId = 1, FinishedGoodsReceiptItemId = 1, Weight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateFinishedGoodsTransaction_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsTransaction");
        var handler = new CreateFinishedGoodsTransactionCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateFinishedGoodsTransactionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.FinishedGoodsTransaction.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateFinishedGoodsTransaction_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsTransaction");
        var result = await new CreateFinishedGoodsTransactionCommandHandler(ctx).Handle(
            new CreateFinishedGoodsTransactionCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.FinishedGoodsTransaction.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateFinishedGoodsTransaction_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsTransaction");
        var result = await new CreateFinishedGoodsTransactionCommandHandler(ctx).Handle(
            new CreateFinishedGoodsTransactionCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateFinishedGoodsTransaction_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsTransaction");
        var result = await new CreateFinishedGoodsTransactionCommandHandler(ctx).Handle(
            new CreateFinishedGoodsTransactionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateFinishedGoodsTransaction_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsTransaction");
        var created = await new CreateFinishedGoodsTransactionCommandHandler(ctx).Handle(
            new CreateFinishedGoodsTransactionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateFinishedGoodsTransactionCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsTransactionCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.FinishedGoodsTransaction.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateFinishedGoodsTransactionCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsTransactionCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.FinishedGoodsTransaction.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateFinishedGoodsTransaction_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsTransaction");
        var created = await new CreateFinishedGoodsTransactionCommandHandler(ctx).Handle(
            new CreateFinishedGoodsTransactionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateFinishedGoodsTransactionCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsTransactionCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateFinishedGoodsTransaction_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsTransaction");
        var res = await new UpdateFinishedGoodsTransactionCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsTransactionCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteFinishedGoodsTransaction_ImmutableLedgerRecord_ShouldBeBlockedAndRetained()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsTransaction");
        var created = await new CreateFinishedGoodsTransactionCommandHandler(ctx).Handle(
            new CreateFinishedGoodsTransactionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteFinishedGoodsTransactionCommandHandler(ctx).Handle(
            new DeleteFinishedGoodsTransactionCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.False(deleted.IsSuccess);
        var saved = await ctx.FinishedGoodsTransaction.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }
}
