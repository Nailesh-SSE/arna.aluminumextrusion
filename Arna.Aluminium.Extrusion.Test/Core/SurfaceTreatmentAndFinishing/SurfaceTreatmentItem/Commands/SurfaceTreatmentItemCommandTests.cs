using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentItem.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentItem.Commands;

public class SurfaceTreatmentItemCommandTests
{
    private static SurfaceTreatmentItemRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new SurfaceTreatmentItemRecordDto { CoatingWeight = 10m, IsActive = true, OutputWeight = 10m, UomId = 1, OutputWIPBatchId = 1, InputWeight = 10m, RequiredColourCode = "TEST-RequiredColourCode", OutputQuantity = 10m, ProductionBatchId = 1, SurfaceTreatmentOrderId = 1, InputQuantity = 10m, ProductionRejectionId = 1, SourceWIPBatchId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateSurfaceTreatmentItem_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentItem");
        var handler = new CreateSurfaceTreatmentItemCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateSurfaceTreatmentItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.SurfaceTreatmentItem.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateSurfaceTreatmentItem_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentItem");
        var result = await new CreateSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentItemCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.SurfaceTreatmentItem.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateSurfaceTreatmentItem_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentItem");
        var result = await new CreateSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentItemCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateSurfaceTreatmentItem_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentItem");
        var result = await new CreateSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateSurfaceTreatmentItem_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentItem");
        var created = await new CreateSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentItemCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.SurfaceTreatmentItem.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentItemCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.SurfaceTreatmentItem.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateSurfaceTreatmentItem_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentItem");
        var created = await new CreateSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentItemCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateSurfaceTreatmentItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentItem");
        var res = await new UpdateSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentItemCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteSurfaceTreatmentItem_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentItem");
        var created = await new CreateSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new DeleteSurfaceTreatmentItemCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.SurfaceTreatmentItem.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteSurfaceTreatmentItem_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentItem");
        var created = await new CreateSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new DeleteSurfaceTreatmentItemCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.SurfaceTreatmentItem.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteSurfaceTreatmentItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentItem");
        var res = await new DeleteSurfaceTreatmentItemCommandHandler(ctx).Handle(
            new DeleteSurfaceTreatmentItemCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
