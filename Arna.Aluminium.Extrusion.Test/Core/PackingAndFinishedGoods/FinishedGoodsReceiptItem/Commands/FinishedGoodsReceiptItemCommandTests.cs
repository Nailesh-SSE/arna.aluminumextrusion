using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Commands;

public class FinishedGoodsReceiptItemCommandTests
{
    private static FinishedGoodsReceiptItemRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new FinishedGoodsReceiptItemRecordDto { Weight = 10m, UomId = 1, FinishedGoodsReceiptId = 1, QualityReleaseId = 1, Quantity = 10m, BundleId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateFinishedGoodsReceiptItem_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var handler = new CreateFinishedGoodsReceiptItemCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.FinishedGoodsReceiptItem.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateFinishedGoodsReceiptItem_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var result = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.FinishedGoodsReceiptItem.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateFinishedGoodsReceiptItem_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var result = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateFinishedGoodsReceiptItem_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var result = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateFinishedGoodsReceiptItem_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var created = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsReceiptItemCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.FinishedGoodsReceiptItem.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsReceiptItemCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.FinishedGoodsReceiptItem.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateFinishedGoodsReceiptItem_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var created = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsReceiptItemCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateFinishedGoodsReceiptItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var res = await new UpdateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new UpdateFinishedGoodsReceiptItemCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteFinishedGoodsReceiptItem_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var created = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new DeleteFinishedGoodsReceiptItemCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.FinishedGoodsReceiptItem.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteFinishedGoodsReceiptItem_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var created = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new DeleteFinishedGoodsReceiptItemCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.FinishedGoodsReceiptItem.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteFinishedGoodsReceiptItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var res = await new DeleteFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new DeleteFinishedGoodsReceiptItemCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
