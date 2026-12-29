using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Commands;

public class AgeingBatchItemCommandTests
{
    private static AgeingBatchItemRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new AgeingBatchItemRecordDto { IsActive = true, OutputWeight = 10m, UomId = 1, OutputWIPBatchId = 1, OutputQuantity = 10m, TemperId = 1, AgeingPlanItemId = 1, ProductionBatchId = 1, ChargeWeight = 10m, ProductionRejectionId = 1, ChargeQuantity = 10m, SourceWIPBatchId = 1, AgeingBatchId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateAgeingBatchItem_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var handler = new CreateAgeingBatchItemCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.AgeingBatchItem.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateAgeingBatchItem_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var result = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.AgeingBatchItem.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateAgeingBatchItem_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var result = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateAgeingBatchItem_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var result = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateAgeingBatchItem_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var created = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateAgeingBatchItemCommandHandler(ctx).Handle(
            new UpdateAgeingBatchItemCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.AgeingBatchItem.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateAgeingBatchItemCommandHandler(ctx).Handle(
            new UpdateAgeingBatchItemCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.AgeingBatchItem.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateAgeingBatchItem_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var created = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateAgeingBatchItemCommandHandler(ctx).Handle(
            new UpdateAgeingBatchItemCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateAgeingBatchItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var res = await new UpdateAgeingBatchItemCommandHandler(ctx).Handle(
            new UpdateAgeingBatchItemCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteAgeingBatchItem_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var created = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteAgeingBatchItemCommandHandler(ctx).Handle(
            new DeleteAgeingBatchItemCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.AgeingBatchItem.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteAgeingBatchItem_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var created = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteAgeingBatchItemCommandHandler(ctx).Handle(
            new DeleteAgeingBatchItemCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.AgeingBatchItem.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteAgeingBatchItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var res = await new DeleteAgeingBatchItemCommandHandler(ctx).Handle(
            new DeleteAgeingBatchItemCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
