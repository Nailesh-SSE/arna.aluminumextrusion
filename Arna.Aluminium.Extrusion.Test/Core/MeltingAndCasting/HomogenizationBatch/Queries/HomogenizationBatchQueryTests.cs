using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatch.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationBatch.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.HomogenizationBatch.Queries;

public class HomogenizationBatchQueryTests
{
    private static HomogenizationBatchRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new HomogenizationBatchRecordDto { TargetSoakTimeMinutes = 1, BatchNo = "TEST-BatchNo", IsActive = true, ActualSoakTimeMinutes = 1, StartTime = DateTime.UtcNow, OperatorUserId = 1, StatusId = 1, FurnaceMachineProcessId = 1, ActualPeakTemperature = 10m, EndTime = DateTime.UtcNow, TargetTemperature = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllHomogenizationBatch_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var r1 = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllHomogenizationBatchRecordsQueryHandler(ctx).Handle(
            new GetAllHomogenizationBatchRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllHomogenizationBatchRecordsQueryHandler(ctx).Handle(
            new GetAllHomogenizationBatchRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllHomogenizationBatch_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var active = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllHomogenizationBatchRecordsQueryHandler(ctx).Handle(
            new GetAllHomogenizationBatchRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdHomogenizationBatch_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var created = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetHomogenizationBatchByIdQueryHandler(ctx).Handle(
            new GetHomogenizationBatchByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdHomogenizationBatch_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var created = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetHomogenizationBatchByIdQueryHandler(ctx).Handle(
            new GetHomogenizationBatchByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdHomogenizationBatch_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var res = await new GetHomogenizationBatchByIdQueryHandler(ctx).Handle(
            new GetHomogenizationBatchByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllHomogenizationBatch_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationBatch");
        var created = await new CreateHomogenizationBatchCommandHandler(ctx).Handle(
            new CreateHomogenizationBatchCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteHomogenizationBatchCommandHandler(ctx).Handle(
            new DeleteHomogenizationBatchCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllHomogenizationBatchRecordsQueryHandler(ctx).Handle(
            new GetAllHomogenizationBatchRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetHomogenizationBatchByIdQueryHandler(ctx).Handle(
            new GetHomogenizationBatchByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
