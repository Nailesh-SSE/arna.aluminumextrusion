using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Commands;

public class AgeingTemperatureLogCommandTests
{
    private static AgeingTemperatureLogRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new AgeingTemperatureLogRecordDto { ZoneNo = 1, Temperature = 10m, AgeingBatchId = 1, RecordedByUserId = 1, IsActive = true, TargetTemperature = 10m, RecordedAt = DateTime.UtcNow };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateAgeingTemperatureLog_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var handler = new CreateAgeingTemperatureLogCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.AgeingTemperatureLog.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateAgeingTemperatureLog_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var result = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.AgeingTemperatureLog.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateAgeingTemperatureLog_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var result = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateAgeingTemperatureLog_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var result = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateAgeingTemperatureLog_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var created = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new UpdateAgeingTemperatureLogCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.AgeingTemperatureLog.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new UpdateAgeingTemperatureLogCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.AgeingTemperatureLog.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateAgeingTemperatureLog_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var created = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new UpdateAgeingTemperatureLogCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateAgeingTemperatureLog_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var res = await new UpdateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new UpdateAgeingTemperatureLogCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteAgeingTemperatureLog_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var created = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteAgeingTemperatureLogCommandHandler(ctx).Handle(
            new DeleteAgeingTemperatureLogCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.AgeingTemperatureLog.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteAgeingTemperatureLog_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var created = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteAgeingTemperatureLogCommandHandler(ctx).Handle(
            new DeleteAgeingTemperatureLogCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.AgeingTemperatureLog.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteAgeingTemperatureLog_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var res = await new DeleteAgeingTemperatureLogCommandHandler(ctx).Handle(
            new DeleteAgeingTemperatureLogCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
