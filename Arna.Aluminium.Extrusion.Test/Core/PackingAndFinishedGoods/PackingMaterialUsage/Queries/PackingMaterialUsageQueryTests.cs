using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingMaterialUsage.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingMaterialUsage.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingMaterialUsage.Queries;

public class PackingMaterialUsageQueryTests
{
    private static PackingMaterialUsageRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new PackingMaterialUsageRecordDto { IsActive = true, UomId = 1, StockBalanceId = 1, BundleId = 1, PackingMaterialId = 1, Quantity = 10m, RequestKey = Guid.NewGuid(), ReversalOfUsageId = 1, Weight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllPackingMaterialUsage_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var r1 = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllPackingMaterialUsageRecordsQueryHandler(ctx).Handle(
            new GetAllPackingMaterialUsageRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllPackingMaterialUsageRecordsQueryHandler(ctx).Handle(
            new GetAllPackingMaterialUsageRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllPackingMaterialUsage_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var active = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllPackingMaterialUsageRecordsQueryHandler(ctx).Handle(
            new GetAllPackingMaterialUsageRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdPackingMaterialUsage_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var created = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetPackingMaterialUsageByIdQueryHandler(ctx).Handle(
            new GetPackingMaterialUsageByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdPackingMaterialUsage_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var created = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetPackingMaterialUsageByIdQueryHandler(ctx).Handle(
            new GetPackingMaterialUsageByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdPackingMaterialUsage_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var res = await new GetPackingMaterialUsageByIdQueryHandler(ctx).Handle(
            new GetPackingMaterialUsageByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllPackingMaterialUsage_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("PackingMaterialUsage");
        var created = await new CreatePackingMaterialUsageCommandHandler(ctx).Handle(
            new CreatePackingMaterialUsageCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeletePackingMaterialUsageCommandHandler(ctx).Handle(
            new DeletePackingMaterialUsageCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllPackingMaterialUsageRecordsQueryHandler(ctx).Handle(
            new GetAllPackingMaterialUsageRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetPackingMaterialUsageByIdQueryHandler(ctx).Handle(
            new GetPackingMaterialUsageByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
