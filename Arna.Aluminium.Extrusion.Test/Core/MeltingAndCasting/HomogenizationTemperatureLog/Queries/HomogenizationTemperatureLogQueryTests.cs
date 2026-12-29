using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationTemperatureLog.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.HomogenizationTemperatureLog.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.HomogenizationTemperatureLog.Queries;

public class HomogenizationTemperatureLogQueryTests
{
    private static HomogenizationTemperatureLogRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new HomogenizationTemperatureLogRecordDto { ZoneNo = 1, Temperature = 10m, RecordedByUserId = 1, HomogenizationBatchId = 1, IsActive = true, TargetTemperature = 10m, RecordedAt = DateTime.UtcNow };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllHomogenizationTemperatureLog_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var r1 = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllHomogenizationTemperatureLogRecordsQueryHandler(ctx).Handle(
            new GetAllHomogenizationTemperatureLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllHomogenizationTemperatureLogRecordsQueryHandler(ctx).Handle(
            new GetAllHomogenizationTemperatureLogRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllHomogenizationTemperatureLog_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var active = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllHomogenizationTemperatureLogRecordsQueryHandler(ctx).Handle(
            new GetAllHomogenizationTemperatureLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdHomogenizationTemperatureLog_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var created = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetHomogenizationTemperatureLogByIdQueryHandler(ctx).Handle(
            new GetHomogenizationTemperatureLogByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdHomogenizationTemperatureLog_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var created = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetHomogenizationTemperatureLogByIdQueryHandler(ctx).Handle(
            new GetHomogenizationTemperatureLogByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdHomogenizationTemperatureLog_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var res = await new GetHomogenizationTemperatureLogByIdQueryHandler(ctx).Handle(
            new GetHomogenizationTemperatureLogByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllHomogenizationTemperatureLog_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("HomogenizationTemperatureLog");
        var created = await new CreateHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new CreateHomogenizationTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteHomogenizationTemperatureLogCommandHandler(ctx).Handle(
            new DeleteHomogenizationTemperatureLogCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllHomogenizationTemperatureLogRecordsQueryHandler(ctx).Handle(
            new GetAllHomogenizationTemperatureLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetHomogenizationTemperatureLogByIdQueryHandler(ctx).Handle(
            new GetHomogenizationTemperatureLogByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
