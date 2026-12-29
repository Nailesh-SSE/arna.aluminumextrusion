using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Commands;

public class FinishedGoodsReceiptCommandTests
{
    private static FinishedGoodsReceiptRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new FinishedGoodsReceiptRecordDto { WarehouseId = 1, ReceiptByUserId = 1, StatusId = 1, ReceiptNo = "TEST-ReceiptNo", ReceiptDateTime = DateTime.UtcNow, WarehouseLocationId = 1, IsActive = true, ProductionOrderId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateFinishedGoodsReceipt_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var handler = new CreateFinishedGoodsReceiptRecordCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.FinishedGoodsReceipt.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateFinishedGoodsReceipt_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var result = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.FinishedGoodsReceipt.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateFinishedGoodsReceipt_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var result = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateFinishedGoodsReceipt_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var result = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateFinishedGoodsReceipt_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var created = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateFinishedGoodsReceiptCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsReceiptCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.FinishedGoodsReceipt.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateFinishedGoodsReceiptCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsReceiptCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.FinishedGoodsReceipt.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateFinishedGoodsReceipt_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var created = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateFinishedGoodsReceiptCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsReceiptCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateFinishedGoodsReceipt_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var res = await new UpdateFinishedGoodsReceiptCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsReceiptCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteFinishedGoodsReceipt_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var created = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteFinishedGoodsReceiptCommandHandler(ctx).Handle(
            new DeleteFinishedGoodsReceiptCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.FinishedGoodsReceipt.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteFinishedGoodsReceipt_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var created = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteFinishedGoodsReceiptCommandHandler(ctx).Handle(
            new DeleteFinishedGoodsReceiptCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.FinishedGoodsReceipt.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteFinishedGoodsReceipt_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var res = await new DeleteFinishedGoodsReceiptCommandHandler(ctx).Handle(
            new DeleteFinishedGoodsReceiptCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
