using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Commands;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingTemperatureLog.Queries;

public class AgeingTemperatureLogQueryTests
{
    private static AgeingTemperatureLogRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new AgeingTemperatureLogRecordDto { ZoneNo = 1, Temperature = 10m, AgeingBatchId = 1, RecordedByUserId = 1, IsActive = true, TargetTemperature = 10m, RecordedAt = DateTime.UtcNow };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllAgeingTemperatureLog_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var r1 = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllAgeingTemperatureLogRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingTemperatureLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllAgeingTemperatureLogRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingTemperatureLogRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllAgeingTemperatureLog_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var active = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllAgeingTemperatureLogRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingTemperatureLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdAgeingTemperatureLog_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var created = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetAgeingTemperatureLogByIdQueryHandler(ctx).Handle(
            new GetAgeingTemperatureLogByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdAgeingTemperatureLog_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var created = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetAgeingTemperatureLogByIdQueryHandler(ctx).Handle(
            new GetAgeingTemperatureLogByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdAgeingTemperatureLog_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var res = await new GetAgeingTemperatureLogByIdQueryHandler(ctx).Handle(
            new GetAgeingTemperatureLogByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllAgeingTemperatureLog_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingTemperatureLog");
        var created = await new CreateAgeingTemperatureLogCommandHandler(ctx).Handle(
            new CreateAgeingTemperatureLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteAgeingTemperatureLogCommandHandler(ctx).Handle(
            new DeleteAgeingTemperatureLogCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllAgeingTemperatureLogRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingTemperatureLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetAgeingTemperatureLogByIdQueryHandler(ctx).Handle(
            new GetAgeingTemperatureLogByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
