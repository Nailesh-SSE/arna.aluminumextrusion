using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.WIPBatch.Queries;

public class WIPBatchQueryTests
{
    private static ApplicationDbContext CreateSeededDb()
    {
        var ctx = DownstreamTestDb.Create("WIPBatch_QRY");
        foreach (var s in new[] { 1, 2 })
        {
            ctx.ProductionBatch.Add(new ProductionBatch { Id = s, BranchId = s, PlantId = s, BatchNo = $"PB-{s}", IsActive = true, IsDelete = false });
            ctx.ProductionOperation.Add(new ProductionOperation { Id = s, BranchId = s, PlantId = s, IsActive = true, IsDelete = false });
            ctx.ProcessMaster.Add(new Domain.Entities.Core.ProcessMaster { Id = s, BranchId = s, ProcessCode = $"EXT{s}", ProcessName = $"Extrusion {s}", IsActive = true, IsDelete = false });
            ctx.Uom.Add(new Domain.Entities.Core.Uom { Id = s, BranchId = s, UomCode = "KG", UomName = "Kilogram", IsActive = true, IsDelete = false });
        }
        ctx.SaveChanges();
        return ctx;
    }

    private static WIPBatchRecordDto CreateValidDto(int scope = 1, bool isActive = true) => new()
    {
        WIPBatchNo = $"WIP-{scope}-{Guid.NewGuid():N}"[..16],
        ProductionBatchId = scope,
        ProductionOperationId = scope,
        ProcessId = scope,
        UomId = scope,
        Quantity = 10,
        Weight = 100,
        StatusId = 1,
        ReceivedDateTime = DateTime.UtcNow,
        IsActive = isActive
    };

    [Fact]
    public async Task GetAllWIPBatch_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = CreateSeededDb();
        var r1 = await new CreateWIPBatchCommandHandler(ctx).Handle(new CreateWIPBatchCommand(CreateValidDto(1, true), 1, 1, 1), CancellationToken.None);
        var r2 = await new CreateWIPBatchCommandHandler(ctx).Handle(new CreateWIPBatchCommand(CreateValidDto(2, true), 2, 2, 2), CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllWIPBatchRecordsQueryHandler(ctx).Handle(new GetAllWIPBatchRecordsQuery(1, 1, DownstreamTestDb.Company1Id), CancellationToken.None);
        var list2 = await new GetAllWIPBatchRecordsQueryHandler(ctx).Handle(new GetAllWIPBatchRecordsQuery(2, 2, DownstreamTestDb.Company2Id), CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllWIPBatch_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = CreateSeededDb();
        var active = await new CreateWIPBatchCommandHandler(ctx).Handle(new CreateWIPBatchCommand(CreateValidDto(1, true), 1, 1, 1), CancellationToken.None);
        var inactive = await new CreateWIPBatchCommandHandler(ctx).Handle(new CreateWIPBatchCommand(CreateValidDto(1, false), 1, 1, 1), CancellationToken.None);

        var list = await new GetAllWIPBatchRecordsQueryHandler(ctx).Handle(new GetAllWIPBatchRecordsQuery(1, 1, DownstreamTestDb.Company1Id), CancellationToken.None);
        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetAllWIPBatch_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = CreateSeededDb();
        var created = await new CreateWIPBatchCommandHandler(ctx).Handle(new CreateWIPBatchCommand(CreateValidDto(1, true), 1, 1, 1), CancellationToken.None);
        await new DeleteWIPBatchCommandHandler(ctx).Handle(new DeleteWIPBatchCommand(created.Data, 1, 1, 1), CancellationToken.None);

        var list = await new GetAllWIPBatchRecordsQueryHandler(ctx).Handle(new GetAllWIPBatchRecordsQuery(1, 1, DownstreamTestDb.Company1Id), CancellationToken.None);
        Assert.Empty(list);
    }

    [Fact]
    public async Task GetByIdWIPBatch_CrossScopeAndMissingId_ShouldFail()
    {
        await using var ctx = CreateSeededDb();
        var created = await new CreateWIPBatchCommandHandler(ctx).Handle(new CreateWIPBatchCommand(CreateValidDto(1, true), 1, 1, 1), CancellationToken.None);

        Assert.False((await new GetWIPBatchByIdQueryHandler(ctx).Handle(new GetWIPBatchByIdQuery(created.Data, 2, 2, DownstreamTestDb.Company2Id), CancellationToken.None)).IsSuccess);
        Assert.False((await new GetWIPBatchByIdQueryHandler(ctx).Handle(new GetWIPBatchByIdQuery(999999, 1, 1, DownstreamTestDb.Company1Id), CancellationToken.None)).IsSuccess);
    }
}
