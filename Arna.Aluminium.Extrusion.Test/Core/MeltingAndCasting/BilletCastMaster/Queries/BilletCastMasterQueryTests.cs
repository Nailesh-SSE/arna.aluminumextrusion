using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.BilletCastMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.BilletCastMaster.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.BilletCastMaster.Queries;

public class BilletCastMasterQueryTests
{
    private static BilletCastMasterRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new BilletCastMasterRecordDto { BilletCode = "TEST-BilletCode", StandardLengthMm = 10m, AlloyId = 1, DiameterMm = 10m, Description = "TEST-Description", IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllBilletCastMaster_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var r1 = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllBilletCastMasterRecordsQueryHandler(ctx).Handle(
            new GetAllBilletCastMasterRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllBilletCastMasterRecordsQueryHandler(ctx).Handle(
            new GetAllBilletCastMasterRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllBilletCastMaster_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var active = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllBilletCastMasterRecordsQueryHandler(ctx).Handle(
            new GetAllBilletCastMasterRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdBilletCastMaster_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var created = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetBilletCastMasterByIdQueryHandler(ctx).Handle(
            new GetBilletCastMasterByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdBilletCastMaster_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var created = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetBilletCastMasterByIdQueryHandler(ctx).Handle(
            new GetBilletCastMasterByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdBilletCastMaster_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var res = await new GetBilletCastMasterByIdQueryHandler(ctx).Handle(
            new GetBilletCastMasterByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllBilletCastMaster_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("BilletCastMaster");
        var created = await new CreateBilletCastMasterCommandHandler(ctx).Handle(
            new CreateBilletCastMasterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteBilletCastMasterCommandHandler(ctx).Handle(
            new DeleteBilletCastMasterCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllBilletCastMasterRecordsQueryHandler(ctx).Handle(
            new GetAllBilletCastMasterRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetBilletCastMasterByIdQueryHandler(ctx).Handle(
            new GetBilletCastMasterByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
