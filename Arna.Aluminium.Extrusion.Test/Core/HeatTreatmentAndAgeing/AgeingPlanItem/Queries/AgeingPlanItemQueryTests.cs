using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlanItem.Commands;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlanItem.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingPlanItem.Queries;

public class AgeingPlanItemQueryTests
{
    private static AgeingPlanItemRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new AgeingPlanItemRecordDto { TemperId = 1, ProductionBatchId = 1, UomId = 1, SourceWIPBatchId = 1, PlannedWeight = 10m, PlannedQuantity = 10m, AgeingPlanId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllAgeingPlanItem_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlanItem");
        var r1 = await new CreateAgeingPlanItemCommandHandler(ctx).Handle(
            new CreateAgeingPlanItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateAgeingPlanItemCommandHandler(ctx).Handle(
            new CreateAgeingPlanItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllAgeingPlanItemRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingPlanItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllAgeingPlanItemRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingPlanItemRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllAgeingPlanItem_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlanItem");
        var active = await new CreateAgeingPlanItemCommandHandler(ctx).Handle(
            new CreateAgeingPlanItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateAgeingPlanItemCommandHandler(ctx).Handle(
            new CreateAgeingPlanItemCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllAgeingPlanItemRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingPlanItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdAgeingPlanItem_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlanItem");
        var created = await new CreateAgeingPlanItemCommandHandler(ctx).Handle(
            new CreateAgeingPlanItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetAgeingPlanItemByIdQueryHandler(ctx).Handle(
            new GetAgeingPlanItemByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdAgeingPlanItem_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlanItem");
        var created = await new CreateAgeingPlanItemCommandHandler(ctx).Handle(
            new CreateAgeingPlanItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetAgeingPlanItemByIdQueryHandler(ctx).Handle(
            new GetAgeingPlanItemByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdAgeingPlanItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlanItem");
        var res = await new GetAgeingPlanItemByIdQueryHandler(ctx).Handle(
            new GetAgeingPlanItemByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllAgeingPlanItem_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlanItem");
        var created = await new CreateAgeingPlanItemCommandHandler(ctx).Handle(
            new CreateAgeingPlanItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteAgeingPlanItemCommandHandler(ctx).Handle(
            new DeleteAgeingPlanItemCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllAgeingPlanItemRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingPlanItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetAgeingPlanItemByIdQueryHandler(ctx).Handle(
            new GetAgeingPlanItemByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
