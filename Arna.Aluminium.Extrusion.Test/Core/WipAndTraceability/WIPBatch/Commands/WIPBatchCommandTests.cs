using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.WIPBatch.Commands;

public class WIPBatchCommandTests
{
    private static ApplicationDbContext CreateSeededDb()
    {
        var ctx = DownstreamTestDb.Create("WIPBatch_CMD");
        ctx.ProductionBatch.Add(new ProductionBatch { Id = 1, BranchId = DownstreamTestDb.Branch1Id, PlantId = DownstreamTestDb.Plant1Id, BatchNo = "PB-1", IsActive = true, IsDelete = false });
        ctx.ProductionOperation.Add(new ProductionOperation { Id = 1, BranchId = DownstreamTestDb.Branch1Id, PlantId = DownstreamTestDb.Plant1Id, IsActive = true, IsDelete = false });
        ctx.ProcessMaster.Add(new Domain.Entities.Core.ProcessMaster { Id = 1, BranchId = DownstreamTestDb.Branch1Id, ProcessCode = "EXT", ProcessName = "Extrusion", IsActive = true, IsDelete = false });
        ctx.Uom.Add(new Domain.Entities.Core.Uom { Id = 1, BranchId = DownstreamTestDb.Branch1Id, UomCode = "KG", UomName = "Kilogram", IsActive = true, IsDelete = false });
        ctx.ProductionBatch.Add(new ProductionBatch { Id = 2, BranchId = DownstreamTestDb.Branch2Id, PlantId = DownstreamTestDb.Plant2Id, BatchNo = "PB-2", IsActive = true, IsDelete = false });
        ctx.SaveChanges();
        return ctx;
    }

    private static WIPBatchRecordDto CreateValidDto(int id = 0, bool isActive = true) => new()
    {
        Id = id,
        WIPBatchNo = $"WIP-{Guid.NewGuid():N}"[..16],
        ProductionBatchId = 1,
        ProductionOperationId = 1,
        ProcessId = 1,
        UomId = 1,
        Quantity = 10,
        Weight = 100,
        StatusId = 1,
        ReceivedDateTime = DateTime.UtcNow,
        IsActive = isActive
    };

    [Fact]
    public async Task CreateWIPBatch_WithValidData_ShouldSucceedAndPersistScopeAndAudit()
    {
        await using var ctx = CreateSeededDb();
        var result = await new CreateWIPBatchCommandHandler(ctx).Handle(
            new CreateWIPBatchCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);
        var saved = await ctx.WIPBatch.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal(DownstreamTestDb.Company1Id, saved!.CompanyId);
        Assert.Equal(DownstreamTestDb.Branch1Id, saved.BranchId);
        Assert.Equal(DownstreamTestDb.Plant1Id, saved.PlantId);
        Assert.Equal(DownstreamTestDb.User1Id, saved.CreatedBy);
        Assert.True(saved.IsActive);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateWIPBatch_WithInactiveFlag_ShouldPersistAsInactive()
    {
        await using var ctx = CreateSeededDb();
        var result = await new CreateWIPBatchCommandHandler(ctx).Handle(
            new CreateWIPBatchCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(result.IsSuccess);
        Assert.False((await ctx.WIPBatch.FindAsync(result.Data))!.IsActive);
    }

    [Fact]
    public async Task CreateWIPBatch_WithCrossScopeParentBatch_ShouldFail()
    {
        await using var ctx = CreateSeededDb();
        var dto = CreateValidDto();
        dto.ProductionBatchId = 2; // belongs to Branch 2
        var result = await new CreateWIPBatchCommandHandler(ctx).Handle(
            new CreateWIPBatchCommand(dto, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CreateWIPBatch_WithInactiveBranchOrPlant_ShouldFail()
    {
        await using var ctx = CreateSeededDb();
        Assert.False((await new CreateWIPBatchCommandHandler(ctx).Handle(
            new CreateWIPBatchCommand(CreateValidDto(), DownstreamTestDb.InactiveBranchId, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None)).IsSuccess);
        Assert.False((await new CreateWIPBatchCommandHandler(ctx).Handle(
            new CreateWIPBatchCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.InactivePlantId, DownstreamTestDb.User1Id),
            CancellationToken.None)).IsSuccess);
    }

    [Fact]
    public async Task UpdateWIPBatch_WhenDeactivatedThenReactivated_WithRowVersion_ShouldPersist()
    {
        await using var ctx = CreateSeededDb();
        var origDto = CreateValidDto();
        var created = await new CreateWIPBatchCommandHandler(ctx).Handle(
            new CreateWIPBatchCommand(origDto, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var entity = await ctx.WIPBatch.FindAsync(created.Data);
        entity!.RowVersion = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
        await ctx.SaveChangesAsync();

        origDto.Id = created.Data;
        origDto.RowVersion = entity.RowVersion;
        origDto.IsActive = false;
        Assert.True((await new UpdateWIPBatchCommandHandler(ctx).Handle(
            new UpdateWIPBatchCommand(origDto, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User2Id),
            CancellationToken.None)).IsSuccess);
        Assert.False((await ctx.WIPBatch.FindAsync(created.Data))!.IsActive);

        origDto.IsActive = true;
        origDto.RowVersion = entity.RowVersion;
        Assert.True((await new UpdateWIPBatchCommandHandler(ctx).Handle(
            new UpdateWIPBatchCommand(origDto, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None)).IsSuccess);
        Assert.True((await ctx.WIPBatch.FindAsync(created.Data))!.IsActive);
    }

    [Fact]
    public async Task UpdateWIPBatch_WithoutRowVersion_OrCrossScope_ShouldFail()
    {
        await using var ctx = CreateSeededDb();
        var created = await new CreateWIPBatchCommandHandler(ctx).Handle(
            new CreateWIPBatchCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var noRv = CreateValidDto(created.Data, false);
        noRv.RowVersion = null;
        Assert.False((await new UpdateWIPBatchCommandHandler(ctx).Handle(
            new UpdateWIPBatchCommand(noRv, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None)).IsSuccess);

        var cross = CreateValidDto(created.Data, false);
        cross.RowVersion = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
        Assert.False((await new UpdateWIPBatchCommandHandler(ctx).Handle(
            new UpdateWIPBatchCommand(cross, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None)).IsSuccess);
    }

    [Fact]
    public async Task DeleteWIPBatch_SoftDeletesOwnScope_AndRejectsCrossScopeAndMissing()
    {
        await using var ctx = CreateSeededDb();
        var created = await new CreateWIPBatchCommandHandler(ctx).Handle(
            new CreateWIPBatchCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        Assert.False((await new DeleteWIPBatchCommandHandler(ctx).Handle(
            new DeleteWIPBatchCommand(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None)).IsSuccess);
        Assert.False((await new DeleteWIPBatchCommandHandler(ctx).Handle(
            new DeleteWIPBatchCommand(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None)).IsSuccess);
        Assert.True((await new DeleteWIPBatchCommandHandler(ctx).Handle(
            new DeleteWIPBatchCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None)).IsSuccess);
        Assert.True((await ctx.WIPBatch.FindAsync(created.Data))!.IsDelete);
    }
}
