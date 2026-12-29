using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingBatch.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.MeltingBatch.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.MeltingBatch.Queries;

public class MeltingBatchQueryTests
{
    private static MeltingBatchRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new MeltingBatchRecordDto { TargetAlloyId = 1, OperatorUserId = 1, TotalOutputWeight = 10m, HeatNo = "TEST-HeatNo", SupervisorUserId = 1, TotalInputWeight = 10m, StartTime = DateTime.UtcNow, MachineId = 1, StatusId = 1, IsActive = true, EndTime = DateTime.UtcNow, Code = "TEST-Code", ActualAlloyId = 1, RejectedWeight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllMeltingBatch_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var r1 = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllMeltingBatchRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingBatchRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllMeltingBatchRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingBatchRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllMeltingBatch_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var active = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllMeltingBatchRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingBatchRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdMeltingBatch_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var created = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetMeltingBatchByIdQueryHandler(ctx).Handle(
            new GetMeltingBatchByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdMeltingBatch_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var created = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetMeltingBatchByIdQueryHandler(ctx).Handle(
            new GetMeltingBatchByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdMeltingBatch_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var res = await new GetMeltingBatchByIdQueryHandler(ctx).Handle(
            new GetMeltingBatchByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllMeltingBatch_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("MeltingBatch");
        var created = await new CreateMeltingBatchRecordCommandHandler(ctx).Handle(
            new CreateMeltingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteMeltingBatchCommandHandler(ctx).Handle(
            new DeleteMeltingBatchCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllMeltingBatchRecordsQueryHandler(ctx).Handle(
            new GetAllMeltingBatchRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetMeltingBatchByIdQueryHandler(ctx).Handle(
            new GetMeltingBatchByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
