using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Commands;

public class SurfaceTreatmentProcessLogCommandTests
{
    private static SurfaceTreatmentProcessLogRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new SurfaceTreatmentProcessLogRecordDto { OperatorUserId = 1, SurfaceTreatmentItemId = 1, OutputWeight = 10m, StartTime = DateTime.UtcNow, InputWeight = 10m, SequenceNo = 1, OutputQuantity = 10m, MachineId = 1, SurfaceTreatmentOrderId = 1, ParameterData = "TEST-ParameterData", InputQuantity = 10m, StatusId = 1, EndTime = DateTime.UtcNow, TreatmentMasterId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateSurfaceTreatmentProcessLog_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var handler = new CreateSurfaceTreatmentProcessLogCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.SurfaceTreatmentProcessLog.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateSurfaceTreatmentProcessLog_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var result = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.SurfaceTreatmentProcessLog.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateSurfaceTreatmentProcessLog_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var result = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateSurfaceTreatmentProcessLog_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var result = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateSurfaceTreatmentProcessLog_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var created = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentProcessLogCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.SurfaceTreatmentProcessLog.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentProcessLogCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.SurfaceTreatmentProcessLog.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateSurfaceTreatmentProcessLog_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var created = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentProcessLogCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateSurfaceTreatmentProcessLog_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var res = await new UpdateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new UpdateSurfaceTreatmentProcessLogCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteSurfaceTreatmentProcessLog_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var created = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new DeleteSurfaceTreatmentProcessLogCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.SurfaceTreatmentProcessLog.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteSurfaceTreatmentProcessLog_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var created = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new DeleteSurfaceTreatmentProcessLogCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.SurfaceTreatmentProcessLog.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteSurfaceTreatmentProcessLog_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var res = await new DeleteSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new DeleteSurfaceTreatmentProcessLogCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
