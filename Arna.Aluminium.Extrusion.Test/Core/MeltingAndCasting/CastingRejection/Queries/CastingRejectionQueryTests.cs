using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingRejection.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingRejection.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.CastingRejection.Queries;

public class CastingRejectionQueryTests
{
    private static CastingRejectionRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new CastingRejectionRecordDto { RejectionDate = DateTime.UtcNow, ReasonCodeId = 1, RejectionWeight = 10m, IsActive = true, CastingBatchId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllCastingRejection_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("CastingRejection");
        var r1 = await new CreateCastingRejectionCommandHandler(ctx).Handle(
            new CreateCastingRejectionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateCastingRejectionCommandHandler(ctx).Handle(
            new CreateCastingRejectionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllCastingRejectionRecordsQueryHandler(ctx).Handle(
            new GetAllCastingRejectionRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllCastingRejectionRecordsQueryHandler(ctx).Handle(
            new GetAllCastingRejectionRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllCastingRejection_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("CastingRejection");
        var active = await new CreateCastingRejectionCommandHandler(ctx).Handle(
            new CreateCastingRejectionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateCastingRejectionCommandHandler(ctx).Handle(
            new CreateCastingRejectionCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllCastingRejectionRecordsQueryHandler(ctx).Handle(
            new GetAllCastingRejectionRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdCastingRejection_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("CastingRejection");
        var created = await new CreateCastingRejectionCommandHandler(ctx).Handle(
            new CreateCastingRejectionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetCastingRejectionByIdQueryHandler(ctx).Handle(
            new GetCastingRejectionByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdCastingRejection_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingRejection");
        var created = await new CreateCastingRejectionCommandHandler(ctx).Handle(
            new CreateCastingRejectionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetCastingRejectionByIdQueryHandler(ctx).Handle(
            new GetCastingRejectionByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdCastingRejection_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingRejection");
        var res = await new GetCastingRejectionByIdQueryHandler(ctx).Handle(
            new GetCastingRejectionByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllCastingRejection_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("CastingRejection");
        var created = await new CreateCastingRejectionCommandHandler(ctx).Handle(
            new CreateCastingRejectionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteCastingRejectionCommandHandler(ctx).Handle(
            new DeleteCastingRejectionCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllCastingRejectionRecordsQueryHandler(ctx).Handle(
            new GetAllCastingRejectionRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetCastingRejectionByIdQueryHandler(ctx).Handle(
            new GetCastingRejectionByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
