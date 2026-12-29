using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransfer.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransfer.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.WIPTransfer.Queries;

public class WIPTransferQueryTests
{
    private static WIPTransferRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new WIPTransferRecordDto { StatusId = 1, IsActive = true, TransferQuantity = 10m, TransferredByUserId = 1, UomId = 1, ToProductionOperationId = 1, ToLocationId = 1, FromProductionOperationId = 1, FromLocationId = 1, TransferDateTime = DateTime.UtcNow, RequestKey = Guid.NewGuid(), TransferNo = "TEST-TransferNo", TransferWeight = 10m, SourceWIPBatchId = 1, ReasonCodeId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllWIPTransfer_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransfer");
        var r1 = await new CreateWIPTransferRecordCommandHandler(ctx).Handle(
            new CreateWIPTransferRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateWIPTransferRecordCommandHandler(ctx).Handle(
            new CreateWIPTransferRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllWIPTransferRecordsQueryHandler(ctx).Handle(
            new GetAllWIPTransferRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllWIPTransferRecordsQueryHandler(ctx).Handle(
            new GetAllWIPTransferRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllWIPTransfer_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransfer");
        var active = await new CreateWIPTransferRecordCommandHandler(ctx).Handle(
            new CreateWIPTransferRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateWIPTransferRecordCommandHandler(ctx).Handle(
            new CreateWIPTransferRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllWIPTransferRecordsQueryHandler(ctx).Handle(
            new GetAllWIPTransferRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdWIPTransfer_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransfer");
        var created = await new CreateWIPTransferRecordCommandHandler(ctx).Handle(
            new CreateWIPTransferRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetWIPTransferByIdQueryHandler(ctx).Handle(
            new GetWIPTransferByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdWIPTransfer_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransfer");
        var created = await new CreateWIPTransferRecordCommandHandler(ctx).Handle(
            new CreateWIPTransferRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetWIPTransferByIdQueryHandler(ctx).Handle(
            new GetWIPTransferByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdWIPTransfer_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransfer");
        var res = await new GetWIPTransferByIdQueryHandler(ctx).Handle(
            new GetWIPTransferByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllWIPTransfer_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransfer");
        var created = await new CreateWIPTransferRecordCommandHandler(ctx).Handle(
            new CreateWIPTransferRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteWIPTransferCommandHandler(ctx).Handle(
            new DeleteWIPTransferCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllWIPTransferRecordsQueryHandler(ctx).Handle(
            new GetAllWIPTransferRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetWIPTransferByIdQueryHandler(ctx).Handle(
            new GetWIPTransferByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
