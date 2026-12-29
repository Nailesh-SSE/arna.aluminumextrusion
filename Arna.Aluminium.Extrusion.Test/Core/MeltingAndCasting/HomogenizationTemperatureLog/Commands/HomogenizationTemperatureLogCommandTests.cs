using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationTemperatureLog.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.HomogenizationTemperatureLog.Commands;

public class HomogenizationTemperatureLogCommandTests
{
    private static HomogenizationTemperatureLogRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new HomogenizationTemperatureLogRecordDto { ZoneNo = 1, Temperature = 10m, RecordedByUserId = 1, HomogenizationBatchId = 1, IsActive = true, TargetTemperature = 10m, RecordedAt = DateTime.UtcNow };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateHomogenizationTemperatureLog_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var handler = new CreateHomogenizationTemperatureLogCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.HomogenizationTemperatureLog.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateHomogenizationTemperatureLog_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var result = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.HomogenizationTemperatureLog.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateHomogenizationTemperatureLog_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var result = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateHomogenizationTemperatureLog_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var result = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateHomogenizationTemperatureLog_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var created = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new UpdateHomogenizationTemperatureLogCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.HomogenizationTemperatureLog.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new UpdateHomogenizationTemperatureLogCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.HomogenizationTemperatureLog.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateHomogenizationTemperatureLog_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var created = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new UpdateHomogenizationTemperatureLogCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateHomogenizationTemperatureLog_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var res = await new UpdateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new UpdateHomogenizationTemperatureLogCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteHomogenizationTemperatureLog_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var created = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new DeleteHomogenizationTemperatureLogCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.HomogenizationTemperatureLog.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteHomogenizationTemperatureLog_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var created = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new DeleteHomogenizationTemperatureLogCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.HomogenizationTemperatureLog.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteHomogenizationTemperatureLog_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var res = await new DeleteHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new DeleteHomogenizationTemperatureLogCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
