using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrder.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingOrder.Commands;

public class PackingOrderCommandTests
{
    private static PackingOrderRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new PackingOrderRecordDto { IsActive = true, RequestKey = Guid.NewGuid(), StatusId = 1, PlannedDate = DateOnly.FromDateTime(DateTime.UtcNow), SalesOrderId = 1, ProductionOrderId = 1, PackingOrderNo = "TEST-PackingOrderNo" };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreatePackingOrder_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingOrder");
        var handler = new CreatePackingOrderRecordCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreatePackingOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.PackingOrder.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreatePackingOrder_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrder");
        var result = await new CreatePackingOrderRecordCommandHandler(ctx).Handle(
            new CreatePackingOrderRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.PackingOrder.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreatePackingOrder_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrder");
        var result = await new CreatePackingOrderRecordCommandHandler(ctx).Handle(
            new CreatePackingOrderRecordCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreatePackingOrder_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrder");
        var result = await new CreatePackingOrderRecordCommandHandler(ctx).Handle(
            new CreatePackingOrderRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdatePackingOrder_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingOrder");
        var created = await new CreatePackingOrderRecordCommandHandler(ctx).Handle(
            new CreatePackingOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdatePackingOrderCommandHandler(ctx).Handle(
            new UpdatePackingOrderCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.PackingOrder.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdatePackingOrderCommandHandler(ctx).Handle(
            new UpdatePackingOrderCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.PackingOrder.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdatePackingOrder_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrder");
        var created = await new CreatePackingOrderRecordCommandHandler(ctx).Handle(
            new CreatePackingOrderRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdatePackingOrderCommandHandler(ctx).Handle(
            new UpdatePackingOrderCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdatePackingOrder_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrder");
        var res = await new UpdatePackingOrderCommandHandler(ctx).Handle(
            new UpdatePackingOrderCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeletePackingOrder_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingOrder");
        var created = await new CreatePackingOrderRecordCommandHandler(ctx).Handle(
            new CreatePackingOrderRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeletePackingOrderCommandHandler(ctx).Handle(
            new DeletePackingOrderCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.PackingOrder.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeletePackingOrder_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("PackingOrder");
        var created = await new CreatePackingOrderRecordCommandHandler(ctx).Handle(
            new CreatePackingOrderRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeletePackingOrderCommandHandler(ctx).Handle(
            new DeletePackingOrderCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.PackingOrder.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeletePackingOrder_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrder");
        var res = await new DeletePackingOrderCommandHandler(ctx).Handle(
            new DeletePackingOrderCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
