using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrderItem.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingOrderItem.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingOrderItem.Queries;

public class PackingOrderItemQueryTests
{
    private static PackingOrderItemRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new PackingOrderItemRecordDto { RequiredLengthMm = 10m, ItemId = 1, UomId = 1, CustomerSpecification = "TEST-CustomerSpecification", ProductionBatchId = 1, LineNo = 1, StatusId = 1, QualityReleaseId = 1, PackingSpecificationId = 1, SourceWIPBatchId = 1, PackingTypeId = 1, PackingOrderId = 1, IsActive = true, RequiredQuantity = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllPackingOrderItem_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrderItem");
        var r1 = await new CreatePackingOrderItemCommandHandler(ctx).Handle(
            new CreatePackingOrderItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreatePackingOrderItemCommandHandler(ctx).Handle(
            new CreatePackingOrderItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllPackingOrderItemRecordsQueryHandler(ctx).Handle(
            new GetAllPackingOrderItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllPackingOrderItemRecordsQueryHandler(ctx).Handle(
            new GetAllPackingOrderItemRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllPackingOrderItem_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrderItem");
        var active = await new CreatePackingOrderItemCommandHandler(ctx).Handle(
            new CreatePackingOrderItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreatePackingOrderItemCommandHandler(ctx).Handle(
            new CreatePackingOrderItemCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllPackingOrderItemRecordsQueryHandler(ctx).Handle(
            new GetAllPackingOrderItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdPackingOrderItem_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrderItem");
        var created = await new CreatePackingOrderItemCommandHandler(ctx).Handle(
            new CreatePackingOrderItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetPackingOrderItemByIdQueryHandler(ctx).Handle(
            new GetPackingOrderItemByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdPackingOrderItem_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrderItem");
        var created = await new CreatePackingOrderItemCommandHandler(ctx).Handle(
            new CreatePackingOrderItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetPackingOrderItemByIdQueryHandler(ctx).Handle(
            new GetPackingOrderItemByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdPackingOrderItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrderItem");
        var res = await new GetPackingOrderItemByIdQueryHandler(ctx).Handle(
            new GetPackingOrderItemByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllPackingOrderItem_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("PackingOrderItem");
        var created = await new CreatePackingOrderItemCommandHandler(ctx).Handle(
            new CreatePackingOrderItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeletePackingOrderItemCommandHandler(ctx).Handle(
            new DeletePackingOrderItemCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllPackingOrderItemRecordsQueryHandler(ctx).Handle(
            new GetAllPackingOrderItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetPackingOrderItemByIdQueryHandler(ctx).Handle(
            new GetPackingOrderItemByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
