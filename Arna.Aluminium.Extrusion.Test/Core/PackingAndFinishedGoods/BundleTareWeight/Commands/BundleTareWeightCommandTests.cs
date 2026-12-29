using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.BundleTareWeight.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.BundleTareWeight.Commands;

public class BundleTareWeightCommandTests
{
    private static BundleTareWeightRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new BundleTareWeightRecordDto { Weight = 10m, UomId = 1, BundleId = 1, PackingMaterialId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateBundleTareWeight_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BundleTareWeight");
        var handler = new CreateBundleTareWeightCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateBundleTareWeightCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.BundleTareWeight.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateBundleTareWeight_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("BundleTareWeight");
        var result = await new CreateBundleTareWeightCommandHandler(ctx).Handle(
            new CreateBundleTareWeightCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.BundleTareWeight.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateBundleTareWeight_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BundleTareWeight");
        var result = await new CreateBundleTareWeightCommandHandler(ctx).Handle(
            new CreateBundleTareWeightCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateBundleTareWeight_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BundleTareWeight");
        var result = await new CreateBundleTareWeightCommandHandler(ctx).Handle(
            new CreateBundleTareWeightCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateBundleTareWeight_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BundleTareWeight");
        var created = await new CreateBundleTareWeightCommandHandler(ctx).Handle(
            new CreateBundleTareWeightCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateBundleTareWeightCommandHandler(ctx).Handle(
            new UpdateBundleTareWeightCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.BundleTareWeight.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateBundleTareWeightCommandHandler(ctx).Handle(
            new UpdateBundleTareWeightCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.BundleTareWeight.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateBundleTareWeight_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BundleTareWeight");
        var created = await new CreateBundleTareWeightCommandHandler(ctx).Handle(
            new CreateBundleTareWeightCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateBundleTareWeightCommandHandler(ctx).Handle(
            new UpdateBundleTareWeightCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateBundleTareWeight_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BundleTareWeight");
        var res = await new UpdateBundleTareWeightCommandHandler(ctx).Handle(
            new UpdateBundleTareWeightCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteBundleTareWeight_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BundleTareWeight");
        var created = await new CreateBundleTareWeightCommandHandler(ctx).Handle(
            new CreateBundleTareWeightCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteBundleTareWeightCommandHandler(ctx).Handle(
            new DeleteBundleTareWeightCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.BundleTareWeight.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteBundleTareWeight_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BundleTareWeight");
        var created = await new CreateBundleTareWeightCommandHandler(ctx).Handle(
            new CreateBundleTareWeightCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteBundleTareWeightCommandHandler(ctx).Handle(
            new DeleteBundleTareWeightCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.BundleTareWeight.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteBundleTareWeight_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BundleTareWeight");
        var res = await new DeleteBundleTareWeightCommandHandler(ctx).Handle(
            new DeleteBundleTareWeightCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
