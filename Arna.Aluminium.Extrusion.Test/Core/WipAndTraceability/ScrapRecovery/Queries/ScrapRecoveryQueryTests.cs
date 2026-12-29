using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ScrapRecovery.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ScrapRecovery.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.ScrapRecovery.Queries;

public class ScrapRecoveryQueryTests
{
    private static ScrapRecoveryRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new ScrapRecoveryRecordDto { RecoveryDateTime = DateTime.UtcNow, WarehouseLocationId = 1, RecoveryNo = "TEST-RecoveryNo", UomId = 1, RecoveryQuantity = 10m, ProductionRejectionId = 1, DestinationItemId = 1, RecoveredByUserId = 1, WIPBatchId = 1, RecoveryWeight = 10m, StatusId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllScrapRecovery_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var r1 = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllScrapRecoveryRecordsQueryHandler(ctx).Handle(
            new GetAllScrapRecoveryRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllScrapRecoveryRecordsQueryHandler(ctx).Handle(
            new GetAllScrapRecoveryRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllScrapRecovery_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var active = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllScrapRecoveryRecordsQueryHandler(ctx).Handle(
            new GetAllScrapRecoveryRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdScrapRecovery_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var created = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetScrapRecoveryByIdQueryHandler(ctx).Handle(
            new GetScrapRecoveryByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdScrapRecovery_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var created = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetScrapRecoveryByIdQueryHandler(ctx).Handle(
            new GetScrapRecoveryByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdScrapRecovery_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var res = await new GetScrapRecoveryByIdQueryHandler(ctx).Handle(
            new GetScrapRecoveryByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllScrapRecovery_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("ScrapRecovery");
        var created = await new CreateScrapRecoveryCommandHandler(ctx).Handle(
            new CreateScrapRecoveryCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteScrapRecoveryCommandHandler(ctx).Handle(
            new DeleteScrapRecoveryCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllScrapRecoveryRecordsQueryHandler(ctx).Handle(
            new GetAllScrapRecoveryRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetScrapRecoveryByIdQueryHandler(ctx).Handle(
            new GetScrapRecoveryByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
