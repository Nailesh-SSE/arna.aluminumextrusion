using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItem.Queries;

public class FinishedGoodsReceiptItemQueryTests
{
    private static FinishedGoodsReceiptItemRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new FinishedGoodsReceiptItemRecordDto { Weight = 10m, UomId = 1, FinishedGoodsReceiptId = 1, QualityReleaseId = 1, Quantity = 10m, BundleId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllFinishedGoodsReceiptItem_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var r1 = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllFinishedGoodsReceiptItemRecordsQueryHandler(ctx).Handle(
            new GetAllFinishedGoodsReceiptItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllFinishedGoodsReceiptItemRecordsQueryHandler(ctx).Handle(
            new GetAllFinishedGoodsReceiptItemRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllFinishedGoodsReceiptItem_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var active = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllFinishedGoodsReceiptItemRecordsQueryHandler(ctx).Handle(
            new GetAllFinishedGoodsReceiptItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdFinishedGoodsReceiptItem_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var created = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetFinishedGoodsReceiptItemByIdQueryHandler(ctx).Handle(
            new GetFinishedGoodsReceiptItemByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdFinishedGoodsReceiptItem_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var created = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetFinishedGoodsReceiptItemByIdQueryHandler(ctx).Handle(
            new GetFinishedGoodsReceiptItemByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdFinishedGoodsReceiptItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var res = await new GetFinishedGoodsReceiptItemByIdQueryHandler(ctx).Handle(
            new GetFinishedGoodsReceiptItemByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllFinishedGoodsReceiptItem_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("FinishedGoodsReceiptItem");
        var created = await new CreateFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new CreateFinishedGoodsReceiptItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteFinishedGoodsReceiptItemCommandHandler(ctx).Handle(
            new DeleteFinishedGoodsReceiptItemCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllFinishedGoodsReceiptItemRecordsQueryHandler(ctx).Handle(
            new GetAllFinishedGoodsReceiptItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetFinishedGoodsReceiptItemByIdQueryHandler(ctx).Handle(
            new GetFinishedGoodsReceiptItemByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
