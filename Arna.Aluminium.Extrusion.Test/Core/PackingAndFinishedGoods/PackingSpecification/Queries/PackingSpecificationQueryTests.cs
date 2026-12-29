using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.PackingAndFinishedGoods.PackingSpecification.Queries;

public class PackingSpecificationQueryTests
{
    private static PackingSpecificationRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new PackingSpecificationRecordDto { PackingSpecificationName = "TEST-PackingSpecificationName", SpecialInstruction = "TEST-SpecialInstruction", EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow), LabelRequired = true, BundleQuantityUomId = 1, LabelInstruction = "TEST-LabelInstruction", CustomerId = 1, EffectiveTo = DateOnly.FromDateTime(DateTime.UtcNow), ItemId = 1, StatusId = 1, IsActive = true, ProfileId = 1, PackingSpecificationCode = "TEST-PackingSpecificationCode", PackingTypeId = 1, PackingBasis = "TEST-PackingBasis", IsDefault = true, BundleQuantity = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllPackingSpecification_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var r1 = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllPackingSpecificationRecordsQueryHandler(ctx).Handle(
            new GetAllPackingSpecificationRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllPackingSpecificationRecordsQueryHandler(ctx).Handle(
            new GetAllPackingSpecificationRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllPackingSpecification_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var active = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllPackingSpecificationRecordsQueryHandler(ctx).Handle(
            new GetAllPackingSpecificationRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdPackingSpecification_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var created = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetPackingSpecificationByIdQueryHandler(ctx).Handle(
            new GetPackingSpecificationByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdPackingSpecification_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var created = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetPackingSpecificationByIdQueryHandler(ctx).Handle(
            new GetPackingSpecificationByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdPackingSpecification_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var res = await new GetPackingSpecificationByIdQueryHandler(ctx).Handle(
            new GetPackingSpecificationByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllPackingSpecification_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("PackingSpecification");
        var created = await new CreatePackingSpecificationCommandHandler(ctx).Handle(
            new CreatePackingSpecificationCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeletePackingSpecificationCommandHandler(ctx).Handle(
            new DeletePackingSpecificationCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllPackingSpecificationRecordsQueryHandler(ctx).Handle(
            new GetAllPackingSpecificationRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetPackingSpecificationByIdQueryHandler(ctx).Handle(
            new GetPackingSpecificationByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
