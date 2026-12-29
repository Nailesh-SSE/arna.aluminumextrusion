using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Commands;

public class SurfaceTreatmentOrderCommandTests
{
    private static SurfaceTreatmentOrderRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new SurfaceTreatmentOrderRecordDto { SalesOrderId = 1, TreatmentMasterId = 1, IsActive = true, ProductionOperationId = 1, RequiredDate = DateOnly.FromDateTime(DateTime.UtcNow), OperatorUserId = 1, RequestKey = Guid.NewGuid(), StatusId = 1, IsOutsourced = true, OrderNo = "TEST-OrderNo", VendorSupplierId = 1, FinishMasterId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateSurfaceTreatmentOrder_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var handler = new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.SurfaceTreatmentOrder.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateSurfaceTreatmentOrder_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var result = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.SurfaceTreatmentOrder.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateSurfaceTreatmentOrder_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var result = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateSurfaceTreatmentOrder_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var result = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateSurfaceTreatmentOrder_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var created = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateSurfaceTreatmentOrderCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentOrderCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.SurfaceTreatmentOrder.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateSurfaceTreatmentOrderCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentOrderCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.SurfaceTreatmentOrder.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateSurfaceTreatmentOrder_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var created = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateSurfaceTreatmentOrderCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentOrderCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateSurfaceTreatmentOrder_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var res = await new UpdateSurfaceTreatmentOrderCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentOrderCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteSurfaceTreatmentOrder_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var created = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteSurfaceTreatmentOrderCommandHandler(ctx).Handle(
            new DeleteSurfaceTreatmentOrderCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.SurfaceTreatmentOrder.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteSurfaceTreatmentOrder_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var created = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteSurfaceTreatmentOrderCommandHandler(ctx).Handle(
            new DeleteSurfaceTreatmentOrderCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.SurfaceTreatmentOrder.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteSurfaceTreatmentOrder_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var res = await new DeleteSurfaceTreatmentOrderCommandHandler(ctx).Handle(
            new DeleteSurfaceTreatmentOrderCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
