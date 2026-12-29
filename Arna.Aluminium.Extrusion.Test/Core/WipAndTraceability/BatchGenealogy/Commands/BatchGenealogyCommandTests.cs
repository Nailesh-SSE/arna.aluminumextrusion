using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.BatchGenealogy.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.BatchGenealogy.Commands;

public class BatchGenealogyCommandTests
{
    private static BatchGenealogyRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new BatchGenealogyRecordDto { IsActive = true, TransactionDateTime = DateTime.UtcNow, ProductionOperationId = 1, ParentBatchId = 1, UomId = 1, Quantity = 10m, ChildBatchId = 1, GenealogyType = "TEST-GenealogyType", EventKey = Guid.NewGuid(), PerformedByUserId = 1, Weight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task CreateBatchGenealogy_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BatchGenealogy");
        var handler = new CreateBatchGenealogyCommandHandler(ctx);

        // Act
        var result = await handler.Handle(
            new CreateBatchGenealogyCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.BatchGenealogy.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateBatchGenealogy_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = DownstreamTestDb.Create("BatchGenealogy");
        var result = await new CreateBatchGenealogyCommandHandler(ctx).Handle(
            new CreateBatchGenealogyCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await ctx.BatchGenealogy.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsActive);
    }

    [Fact]
    public async Task CreateBatchGenealogy_WithInactiveBranch_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BatchGenealogy");
        var result = await new CreateBatchGenealogyCommandHandler(ctx).Handle(
            new CreateBatchGenealogyCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateBatchGenealogy_WithInactivePlant_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BatchGenealogy");
        var result = await new CreateBatchGenealogyCommandHandler(ctx).Handle(
            new CreateBatchGenealogyCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task UpdateBatchGenealogy_WhenDeactivatedThenReactivated_ShouldPersistAndStampAudit()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BatchGenealogy");
        var created = await new CreateBatchGenealogyCommandHandler(ctx).Handle(
            new CreateBatchGenealogyCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act - Deactivate
        var deactivateRes = await new UpdateBatchGenealogyCommandHandler(ctx).Handle(
            new UpdateBatchGenealogyCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None);

        // Assert - Inactive persisted
        Assert.True(deactivateRes.IsSuccess);
        var afterDeactivate = await ctx.BatchGenealogy.FindAsync(created.Data);
        Assert.False(afterDeactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User2Id, afterDeactivate.UpdatedBy);

        // Act - Reactivate
        var reactivateRes = await new UpdateBatchGenealogyCommandHandler(ctx).Handle(
            new UpdateBatchGenealogyCommand(CreateValidDto(created.Data, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert - Active persisted
        Assert.True(reactivateRes.IsSuccess);
        var afterReactivate = await ctx.BatchGenealogy.FindAsync(created.Data);
        Assert.True(afterReactivate!.IsActive);
        Assert.Equal(DownstreamTestDb.User1Id, afterReactivate.UpdatedBy);
    }

    [Fact]
    public async Task UpdateBatchGenealogy_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BatchGenealogy");
        var created = await new CreateBatchGenealogyCommandHandler(ctx).Handle(
            new CreateBatchGenealogyCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new UpdateBatchGenealogyCommandHandler(ctx).Handle(
            new UpdateBatchGenealogyCommand(CreateValidDto(created.Data, false), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task UpdateBatchGenealogy_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BatchGenealogy");
        var res = await new UpdateBatchGenealogyCommandHandler(ctx).Handle(
            new UpdateBatchGenealogyCommand(CreateValidDto(999999, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task DeleteBatchGenealogy_ImmutableLedgerRecord_ShouldBeBlockedAndRetained()
    {
        // Arrange
        await using var ctx = DownstreamTestDb.Create("BatchGenealogy");
        var created = await new CreateBatchGenealogyCommandHandler(ctx).Handle(
            new CreateBatchGenealogyCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        // Act
        var deleted = await new DeleteBatchGenealogyCommandHandler(ctx).Handle(
            new DeleteBatchGenealogyCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        // Assert
        Assert.False(deleted.IsSuccess);
        var saved = await ctx.BatchGenealogy.FindAsync(created.Data);
        Assert.NotNull(saved);
        Assert.False(saved!.IsDelete);
    }
}
