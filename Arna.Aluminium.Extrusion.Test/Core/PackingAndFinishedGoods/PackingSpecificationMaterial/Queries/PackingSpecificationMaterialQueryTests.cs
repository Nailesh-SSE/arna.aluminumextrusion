using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingSpecificationMaterial.Queries;

public class PackingSpecificationMaterialQueryTests
{
    private static PackingSpecificationMaterialRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new PackingSpecificationMaterialRecordDto { IsMandatory = true, MaterialInstruction = "TEST-MaterialInstruction", UomId = 1, QuantityPerBundle = 10m, PackingSpecificationId = 1, PackingMaterialId = 1, SequenceNo = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllPackingSpecificationMaterial_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var r1 = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllPackingSpecificationMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllPackingSpecificationMaterialRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllPackingSpecificationMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllPackingSpecificationMaterialRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllPackingSpecificationMaterial_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var active = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllPackingSpecificationMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllPackingSpecificationMaterialRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdPackingSpecificationMaterial_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var created = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetPackingSpecificationMaterialByIdQueryHandler(ctx).Handle(
            new GetPackingSpecificationMaterialByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdPackingSpecificationMaterial_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var created = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetPackingSpecificationMaterialByIdQueryHandler(ctx).Handle(
            new GetPackingSpecificationMaterialByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdPackingSpecificationMaterial_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var res = await new GetPackingSpecificationMaterialByIdQueryHandler(ctx).Handle(
            new GetPackingSpecificationMaterialByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllPackingSpecificationMaterial_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecificationMaterial");
        var created = await new CreatePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new CreatePackingSpecificationMaterialCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeletePackingSpecificationMaterialCommandHandler(ctx).Handle(
            new DeletePackingSpecificationMaterialCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllPackingSpecificationMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllPackingSpecificationMaterialRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetPackingSpecificationMaterialByIdQueryHandler(ctx).Handle(
            new GetPackingSpecificationMaterialByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
