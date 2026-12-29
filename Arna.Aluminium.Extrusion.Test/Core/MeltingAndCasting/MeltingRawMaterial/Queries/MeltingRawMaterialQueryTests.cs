using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingRawMaterial.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingRawMaterial.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingRawMaterial.Queries;

public class MeltingRawMaterialQueryTests
{
    private static MeltingRawMaterialRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new MeltingRawMaterialRecordDto { ItemId = 1, UomId = 1, ScrapRecoveryId = 1, Weight = 10m, Quantity = 10m, RawMaterialLotId = 1, MeltingBatchId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllMeltingRawMaterial_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingRawMaterial");
        var r1 = await new CreateMeltingRawMaterialCommandHandler(ctx).Handle(
            new CreateMeltingRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateMeltingRawMaterialCommandHandler(ctx).Handle(
            new CreateMeltingRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllMeltingRawMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingRawMaterialRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllMeltingRawMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingRawMaterialRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllMeltingRawMaterial_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingRawMaterial");
        var active = await new CreateMeltingRawMaterialCommandHandler(ctx).Handle(
            new CreateMeltingRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateMeltingRawMaterialCommandHandler(ctx).Handle(
            new CreateMeltingRawMaterialCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllMeltingRawMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingRawMaterialRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdMeltingRawMaterial_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingRawMaterial");
        var created = await new CreateMeltingRawMaterialCommandHandler(ctx).Handle(
            new CreateMeltingRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetMeltingRawMaterialByIdQueryHandler(ctx).Handle(
            new GetMeltingRawMaterialByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdMeltingRawMaterial_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingRawMaterial");
        var created = await new CreateMeltingRawMaterialCommandHandler(ctx).Handle(
            new CreateMeltingRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetMeltingRawMaterialByIdQueryHandler(ctx).Handle(
            new GetMeltingRawMaterialByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdMeltingRawMaterial_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingRawMaterial");
        var res = await new GetMeltingRawMaterialByIdQueryHandler(ctx).Handle(
            new GetMeltingRawMaterialByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllMeltingRawMaterial_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingRawMaterial");
        var created = await new CreateMeltingRawMaterialCommandHandler(ctx).Handle(
            new CreateMeltingRawMaterialCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteMeltingRawMaterialCommandHandler(ctx).Handle(
            new DeleteMeltingRawMaterialCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllMeltingRawMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingRawMaterialRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetMeltingRawMaterialByIdQueryHandler(ctx).Handle(
            new GetMeltingRawMaterialByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
