using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingProcessLog.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingProcessLog.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingProcessLog.Queries;

public class MeltingProcessLogQueryTests
{
    private static MeltingProcessLogRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new MeltingProcessLogRecordDto { StartTime = DateTime.UtcNow, UserId = 1, EndTime = DateTime.UtcNow, ProcessId = 1, IsActive = true, MeltingBatchId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllMeltingProcessLog_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingProcessLog");
        var r1 = await new CreateMeltingProcessLogCommandHandler(ctx).Handle(
            new CreateMeltingProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateMeltingProcessLogCommandHandler(ctx).Handle(
            new CreateMeltingProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllMeltingProcessLogRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingProcessLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllMeltingProcessLogRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingProcessLogRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllMeltingProcessLog_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingProcessLog");
        var active = await new CreateMeltingProcessLogCommandHandler(ctx).Handle(
            new CreateMeltingProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateMeltingProcessLogCommandHandler(ctx).Handle(
            new CreateMeltingProcessLogCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllMeltingProcessLogRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingProcessLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdMeltingProcessLog_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingProcessLog");
        var created = await new CreateMeltingProcessLogCommandHandler(ctx).Handle(
            new CreateMeltingProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetMeltingProcessLogByIdQueryHandler(ctx).Handle(
            new GetMeltingProcessLogByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdMeltingProcessLog_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingProcessLog");
        var created = await new CreateMeltingProcessLogCommandHandler(ctx).Handle(
            new CreateMeltingProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetMeltingProcessLogByIdQueryHandler(ctx).Handle(
            new GetMeltingProcessLogByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdMeltingProcessLog_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingProcessLog");
        var res = await new GetMeltingProcessLogByIdQueryHandler(ctx).Handle(
            new GetMeltingProcessLogByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllMeltingProcessLog_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingProcessLog");
        var created = await new CreateMeltingProcessLogCommandHandler(ctx).Handle(
            new CreateMeltingProcessLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteMeltingProcessLogCommandHandler(ctx).Handle(
            new DeleteMeltingProcessLogCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllMeltingProcessLogRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingProcessLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetMeltingProcessLogByIdQueryHandler(ctx).Handle(
            new GetMeltingProcessLogByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
