using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransaction.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPTransaction.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.WIPTransaction.Queries;

public class WIPTransactionQueryTests
{
    private static WIPTransactionRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new WIPTransactionRecordDto { ReversalOfTransactionId = 1, Direction = "TEST-Direction", ReferenceNo = "TEST-ReferenceNo", TransactionNo = "TEST-TransactionNo", ToLocationId = 1, ToProcessId = 1, IsActive = true, WIPTransferReceiptId = 1, RelatedWIPBatchId = 1, Quantity = 10m, UomId = 1, TransactionDate = DateTime.UtcNow, PerformedByUserId = 1, FromProcessId = 1, WIPTransferId = 1, TransactionType = "TEST-TransactionType", EventKey = Guid.NewGuid(), Weight = 10m, ReasonCodeId = 1, WIPBatchId = 1, ProductionOperationId = 1, FromLocationId = 1, ProductionOutputId = 1, LegNo = 1, ProductionRejectionId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllWIPTransaction_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var r1 = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllWIPTransactionRecordsQueryHandler(ctx).Handle(
            new GetAllWIPTransactionRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllWIPTransactionRecordsQueryHandler(ctx).Handle(
            new GetAllWIPTransactionRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllWIPTransaction_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var active = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllWIPTransactionRecordsQueryHandler(ctx).Handle(
            new GetAllWIPTransactionRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdWIPTransaction_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var created = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetWIPTransactionByIdQueryHandler(ctx).Handle(
            new GetWIPTransactionByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdWIPTransaction_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var created = await new CreateWIPTransactionCommandHandler(ctx).Handle(
            new CreateWIPTransactionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetWIPTransactionByIdQueryHandler(ctx).Handle(
            new GetWIPTransactionByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdWIPTransaction_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("WIPTransaction");
        var res = await new GetWIPTransactionByIdQueryHandler(ctx).Handle(
            new GetWIPTransactionByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }


}
