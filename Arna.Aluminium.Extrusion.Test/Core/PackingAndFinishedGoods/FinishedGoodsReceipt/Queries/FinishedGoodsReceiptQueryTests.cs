using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.FinishedGoodsReceipt.Queries;

public class FinishedGoodsReceiptQueryTests
{
    private static FinishedGoodsReceiptRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new FinishedGoodsReceiptRecordDto { WarehouseId = 1, ReceiptByUserId = 1, StatusId = 1, ReceiptNo = "TEST-ReceiptNo", ReceiptDateTime = DateTime.UtcNow, WarehouseLocationId = 1, IsActive = true, ProductionOrderId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllFinishedGoodsReceipt_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var r1 = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllFinishedGoodsReceiptRecordsQueryHandler(ctx).Handle(
            new GetAllFinishedGoodsReceiptRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllFinishedGoodsReceiptRecordsQueryHandler(ctx).Handle(
            new GetAllFinishedGoodsReceiptRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllFinishedGoodsReceipt_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var active = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllFinishedGoodsReceiptRecordsQueryHandler(ctx).Handle(
            new GetAllFinishedGoodsReceiptRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdFinishedGoodsReceipt_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var created = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetFinishedGoodsReceiptByIdQueryHandler(ctx).Handle(
            new GetFinishedGoodsReceiptByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdFinishedGoodsReceipt_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var created = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetFinishedGoodsReceiptByIdQueryHandler(ctx).Handle(
            new GetFinishedGoodsReceiptByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdFinishedGoodsReceipt_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var res = await new GetFinishedGoodsReceiptByIdQueryHandler(ctx).Handle(
            new GetFinishedGoodsReceiptByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllFinishedGoodsReceipt_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceipt");
        var created = await new CreateFinishedGoodsReceiptRecordCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteFinishedGoodsReceiptCommandHandler(ctx).Handle(
            new DeleteFinishedGoodsReceiptCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllFinishedGoodsReceiptRecordsQueryHandler(ctx).Handle(
            new GetAllFinishedGoodsReceiptRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetFinishedGoodsReceiptByIdQueryHandler(ctx).Handle(
            new GetFinishedGoodsReceiptByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
