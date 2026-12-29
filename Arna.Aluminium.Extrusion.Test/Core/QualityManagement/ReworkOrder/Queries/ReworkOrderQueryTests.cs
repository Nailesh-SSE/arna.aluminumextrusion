using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkOrder.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ReworkOrder.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.ReworkOrder.Queries;

public class ReworkOrderQueryTests
{
    private static ReworkOrderRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new ReworkOrderRecordDto { PlannedWeight = 10m, IsActive = true, UomId = 1, ReworkNo = "TEST-ReworkNo", SourceWIPBatchId = 1, ProductionBatchId = 1, PlannedQuantity = 10m, StatusId = 1, NonConformanceId = 1, PlannedByUserId = 1, ReworkProcessId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllReworkOrder_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkOrder");
        var r1 = await new CreateReworkOrderRecordCommandHandler(ctx).Handle(
            new CreateReworkOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateReworkOrderRecordCommandHandler(ctx).Handle(
            new CreateReworkOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllReworkOrderRecordsQueryHandler(ctx).Handle(
            new GetAllReworkOrderRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllReworkOrderRecordsQueryHandler(ctx).Handle(
            new GetAllReworkOrderRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllReworkOrder_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkOrder");
        var active = await new CreateReworkOrderRecordCommandHandler(ctx).Handle(
            new CreateReworkOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateReworkOrderRecordCommandHandler(ctx).Handle(
            new CreateReworkOrderRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllReworkOrderRecordsQueryHandler(ctx).Handle(
            new GetAllReworkOrderRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdReworkOrder_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkOrder");
        var created = await new CreateReworkOrderRecordCommandHandler(ctx).Handle(
            new CreateReworkOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetReworkOrderByIdQueryHandler(ctx).Handle(
            new GetReworkOrderByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdReworkOrder_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkOrder");
        var created = await new CreateReworkOrderRecordCommandHandler(ctx).Handle(
            new CreateReworkOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetReworkOrderByIdQueryHandler(ctx).Handle(
            new GetReworkOrderByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdReworkOrder_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkOrder");
        var res = await new GetReworkOrderByIdQueryHandler(ctx).Handle(
            new GetReworkOrderByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllReworkOrder_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("ReworkOrder");
        var created = await new CreateReworkOrderRecordCommandHandler(ctx).Handle(
            new CreateReworkOrderRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteReworkOrderCommandHandler(ctx).Handle(
            new DeleteReworkOrderCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllReworkOrderRecordsQueryHandler(ctx).Handle(
            new GetAllReworkOrderRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetReworkOrderByIdQueryHandler(ctx).Handle(
            new GetReworkOrderByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
