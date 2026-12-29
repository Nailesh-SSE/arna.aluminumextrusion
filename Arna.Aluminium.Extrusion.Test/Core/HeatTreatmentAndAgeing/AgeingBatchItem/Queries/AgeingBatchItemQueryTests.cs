using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Commands;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingBatchItem.Queries;

public class AgeingBatchItemQueryTests
{
    private static AgeingBatchItemRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new AgeingBatchItemRecordDto { IsActive = true, OutputWeight = 10m, UomId = 1, OutputWIPBatchId = 1, OutputQuantity = 10m, TemperId = 1, AgeingPlanItemId = 1, ProductionBatchId = 1, ChargeWeight = 10m, ProductionRejectionId = 1, ChargeQuantity = 10m, SourceWIPBatchId = 1, AgeingBatchId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllAgeingBatchItem_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var r1 = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllAgeingBatchItemRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingBatchItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllAgeingBatchItemRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingBatchItemRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllAgeingBatchItem_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var active = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllAgeingBatchItemRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingBatchItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdAgeingBatchItem_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var created = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetAgeingBatchItemByIdQueryHandler(ctx).Handle(
            new GetAgeingBatchItemByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdAgeingBatchItem_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var created = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetAgeingBatchItemByIdQueryHandler(ctx).Handle(
            new GetAgeingBatchItemByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdAgeingBatchItem_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var res = await new GetAgeingBatchItemByIdQueryHandler(ctx).Handle(
            new GetAgeingBatchItemByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllAgeingBatchItem_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingBatchItem");
        var created = await new CreateAgeingBatchItemCommandHandler(ctx).Handle(
            new CreateAgeingBatchItemCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteAgeingBatchItemCommandHandler(ctx).Handle(
            new DeleteAgeingBatchItemCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllAgeingBatchItemRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingBatchItemRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetAgeingBatchItemByIdQueryHandler(ctx).Handle(
            new GetAgeingBatchItemByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
