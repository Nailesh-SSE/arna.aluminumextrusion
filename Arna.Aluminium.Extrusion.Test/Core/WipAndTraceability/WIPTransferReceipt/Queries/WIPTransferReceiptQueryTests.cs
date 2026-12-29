using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransferReceipt.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransferReceipt.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.WIPTransferReceipt.Queries;

public class WIPTransferReceiptQueryTests
{
    private static WIPTransferReceiptRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new WIPTransferReceiptRecordDto { ReversalOfReceiptId = 1, IsActive = true, ReceivedByUserId = 1, UomId = 1, ReceivedDateTime = DateTime.UtcNow, ReceiptNo = "TEST-ReceiptNo", ReceivedQuantity = 10m, RequestKey = Guid.NewGuid(), WIPTransferId = 1, ReceivedWeight = 10m, ReasonCodeId = 1, DestinationWIPBatchId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllWIPTransferReceipt_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var r1 = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllWIPTransferReceiptRecordsQueryHandler(ctx).Handle(
            new GetAllWIPTransferReceiptRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllWIPTransferReceiptRecordsQueryHandler(ctx).Handle(
            new GetAllWIPTransferReceiptRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllWIPTransferReceipt_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var active = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllWIPTransferReceiptRecordsQueryHandler(ctx).Handle(
            new GetAllWIPTransferReceiptRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdWIPTransferReceipt_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var created = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetWIPTransferReceiptByIdQueryHandler(ctx).Handle(
            new GetWIPTransferReceiptByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdWIPTransferReceipt_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var created = await new CreateWIPTransferReceiptCommandHandler(ctx).Handle(
            new CreateWIPTransferReceiptCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetWIPTransferReceiptByIdQueryHandler(ctx).Handle(
            new GetWIPTransferReceiptByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdWIPTransferReceipt_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransferReceipt");
        var res = await new GetWIPTransferReceiptByIdQueryHandler(ctx).Handle(
            new GetWIPTransferReceiptByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }


}
