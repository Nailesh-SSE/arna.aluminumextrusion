using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceVendorMovement.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SurfaceTreatmentAndFinishing.SurfaceVendorMovement.Commands;

public class SurfaceVendorMovementCommandTests
{
    private static SurfaceVendorMovementRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new SurfaceVendorMovementRecordDto { DocumentNo = "TEST-DocumentNo", SurfaceTreatmentItemId = 1, MovementDateTime = DateTime.UtcNow, DispatchId = 1, UomId = 1, MovementType = "TEST-MovementType", Quantity = 10m, RequestKey = Guid.NewGuid(), IsActive = true, PerformedByUserId = 1, Weight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateSurfaceVendorMovement_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceVendorMovement");
        var handler = new CreateSurfaceVendorMovementCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateSurfaceVendorMovementCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.SurfaceVendorMovement.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateSurfaceVendorMovement_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceVendorMovement");
        var result = await new CreateSurfaceVendorMovementCommandHandler(ctx).Handle(
            new CreateSurfaceVendorMovementCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.SurfaceVendorMovement.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateSurfaceVendorMovement_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceVendorMovement");
        var result = await new CreateSurfaceVendorMovementCommandHandler(ctx).Handle(
            new CreateSurfaceVendorMovementCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateSurfaceVendorMovement_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceVendorMovement");
        var result = await new CreateSurfaceVendorMovementCommandHandler(ctx).Handle(
            new CreateSurfaceVendorMovementCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateSurfaceVendorMovement_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceVendorMovement");
        var created = await new CreateSurfaceVendorMovementCommandHandler(ctx).Handle(
            new CreateSurfaceVendorMovementCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateSurfaceVendorMovementCommandHandler(ctx).Handle(
            new UpdateSurfaceVendorMovementCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.SurfaceVendorMovement.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateSurfaceVendorMovementCommandHandler(ctx).Handle(
            new UpdateSurfaceVendorMovementCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.SurfaceVendorMovement.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateSurfaceVendorMovement_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceVendorMovement");
        var created = await new CreateSurfaceVendorMovementCommandHandler(ctx).Handle(
            new CreateSurfaceVendorMovementCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateSurfaceVendorMovementCommandHandler(ctx).Handle(
            new UpdateSurfaceVendorMovementCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateSurfaceVendorMovement_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceVendorMovement");
        var res = await new UpdateSurfaceVendorMovementCommandHandler(ctx).Handle(
            new UpdateSurfaceVendorMovementCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteSurfaceVendorMovement_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceVendorMovement");
        var created = await new CreateSurfaceVendorMovementCommandHandler(ctx).Handle(
            new CreateSurfaceVendorMovementCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteSurfaceVendorMovementCommandHandler(ctx).Handle(
            new DeleteSurfaceVendorMovementCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.SurfaceVendorMovement.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteSurfaceVendorMovement_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceVendorMovement");
        var created = await new CreateSurfaceVendorMovementCommandHandler(ctx).Handle(
            new CreateSurfaceVendorMovementCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteSurfaceVendorMovementCommandHandler(ctx).Handle(
            new DeleteSurfaceVendorMovementCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.SurfaceVendorMovement.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteSurfaceVendorMovement_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceVendorMovement");
        var res = await new DeleteSurfaceVendorMovementCommandHandler(ctx).Handle(
            new DeleteSurfaceVendorMovementCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
