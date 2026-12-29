using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.BilletCastMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.BilletCastMaster.Commands;

public class BilletCastMasterCommandTests
{
    private static BilletCastMasterRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new BilletCastMasterRecordDto { BilletCode = "TEST-BilletCode", StandardLengthMm = 10m, AlloyId = 1, DiameterMm = 10m, Description = "TEST-Description", IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateBilletCastMaster_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var handler = new CreateBilletCastMasterCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.BilletCastMaster.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateBilletCastMaster_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var result = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.BilletCastMaster.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateBilletCastMaster_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var result = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateBilletCastMaster_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var result = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateBilletCastMaster_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var created = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateBilletCastMasterCommandHandler(ctx).Handle(
            new UpdateBilletCastMasterCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.BilletCastMaster.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateBilletCastMasterCommandHandler(ctx).Handle(
            new UpdateBilletCastMasterCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.BilletCastMaster.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateBilletCastMaster_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var created = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateBilletCastMasterCommandHandler(ctx).Handle(
            new UpdateBilletCastMasterCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateBilletCastMaster_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var res = await new UpdateBilletCastMasterCommandHandler(ctx).Handle(
            new UpdateBilletCastMasterCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteBilletCastMaster_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var created = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteBilletCastMasterCommandHandler(ctx).Handle(
            new DeleteBilletCastMasterCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.BilletCastMaster.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteBilletCastMaster_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var created = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteBilletCastMasterCommandHandler(ctx).Handle(
            new DeleteBilletCastMasterCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.BilletCastMaster.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteBilletCastMaster_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var res = await new DeleteBilletCastMasterCommandHandler(ctx).Handle(
            new DeleteBilletCastMasterCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
