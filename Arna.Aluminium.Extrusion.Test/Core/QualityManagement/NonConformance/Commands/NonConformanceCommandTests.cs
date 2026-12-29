using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.NonConformance.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.NonConformance.Commands;

public class NonConformanceCommandTests
{
    private static NonConformanceRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new NonConformanceRecordDto { RawMaterialLotId = 1, NCRNo = "TEST-NCRNo", StatusId = 1, QualityCheckId = 1, Severity = "TEST-Severity", UomId = 1, Disposition = "TEST-Disposition", ProductionRejectionId = 1, ProductionBatchId = 1, RaisedByUserId = 1, WIPBatchId = 1, ProcessId = 1, AffectedQuantity = 10m, AffectedWeight = 10m, ReasonCodeId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateNonConformance_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var handler = new CreateNonConformanceCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateNonConformanceCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.NonConformance.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateNonConformance_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var result = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.NonConformance.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateNonConformance_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var result = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateNonConformance_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var result = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateNonConformance_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var created = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateNonConformanceCommandHandler(ctx).Handle(
            new UpdateNonConformanceCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.NonConformance.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateNonConformanceCommandHandler(ctx).Handle(
            new UpdateNonConformanceCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.NonConformance.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateNonConformance_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var created = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateNonConformanceCommandHandler(ctx).Handle(
            new UpdateNonConformanceCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateNonConformance_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var res = await new UpdateNonConformanceCommandHandler(ctx).Handle(
            new UpdateNonConformanceCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteNonConformance_ShouldSoftDelete_WithoutDeletingRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var created = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteNonConformanceCommandHandler(ctx).Handle(
            new DeleteNonConformanceCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.True(deleted.IsSuccess);
        var saved = await ctx.NonConformance.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.True(saved!.IsDelete);
        Assert.False(saved.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, saved.UpdatedBy);
    }

    [Fact]
    public async Task DeleteNonConformance_WhenCrossScope_ShouldFailAndPreserveRow()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var created = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var res = await new DeleteNonConformanceCommandHandler(ctx).Handle(
            new DeleteNonConformanceCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert
        Assert.False(res.IsSuccess);
        var saved = await ctx.NonConformance.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }

    [Fact]
    public async Task DeleteNonConformance_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var res = await new DeleteNonConformanceCommandHandler(ctx).Handle(
            new DeleteNonConformanceCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }
}
