using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingObservation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingObservation.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingObservation.Queries;

public class MeltingObservationQueryTests
{
    private static MeltingObservationRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new MeltingObservationRecordDto { UomId = 1, ObservationValue = "TEST-ObservationValue", ObservedByUserId = 1, ObservationCode = "TEST-ObservationCode", ObservedAt = DateTime.UtcNow, MeltingBatchId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllMeltingObservation_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingObservation");
        var r1 = await new CreateMeltingObservationCommandHandler(ctx).Handle(
            new CreateMeltingObservationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateMeltingObservationCommandHandler(ctx).Handle(
            new CreateMeltingObservationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllMeltingObservationRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingObservationRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllMeltingObservationRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingObservationRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllMeltingObservation_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingObservation");
        var active = await new CreateMeltingObservationCommandHandler(ctx).Handle(
            new CreateMeltingObservationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateMeltingObservationCommandHandler(ctx).Handle(
            new CreateMeltingObservationCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllMeltingObservationRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingObservationRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdMeltingObservation_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingObservation");
        var created = await new CreateMeltingObservationCommandHandler(ctx).Handle(
            new CreateMeltingObservationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetMeltingObservationByIdQueryHandler(ctx).Handle(
            new GetMeltingObservationByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdMeltingObservation_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingObservation");
        var created = await new CreateMeltingObservationCommandHandler(ctx).Handle(
            new CreateMeltingObservationCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetMeltingObservationByIdQueryHandler(ctx).Handle(
            new GetMeltingObservationByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdMeltingObservation_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingObservation");
        var res = await new GetMeltingObservationByIdQueryHandler(ctx).Handle(
            new GetMeltingObservationByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllMeltingObservation_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingObservation");
        var created = await new CreateMeltingObservationCommandHandler(ctx).Handle(
            new CreateMeltingObservationCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteMeltingObservationCommandHandler(ctx).Handle(
            new DeleteMeltingObservationCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllMeltingObservationRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingObservationRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetMeltingObservationByIdQueryHandler(ctx).Handle(
            new GetMeltingObservationByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
