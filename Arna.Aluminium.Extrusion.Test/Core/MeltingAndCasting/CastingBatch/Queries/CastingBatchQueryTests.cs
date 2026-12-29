using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingBatch.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingBatch.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.CastingBatch.Queries;

public class CastingBatchQueryTests
{
    private static CastingBatchRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new CastingBatchRecordDto { OutputUomId = 1, BatchNo = "TEST-BatchNo", AlloyId = 1, WarehouseLocationId = 1, NoOfBillets = 1, BilletCastMasterId = 1, StartTime = DateTime.UtcNow, MachineId = 1, OutputQuantity = 10m, OutputLotId = 1, OperatorUserId = 1, LossWeight = 10m, StatusId = 1, IsActive = true, EndTime = DateTime.UtcNow, Diameter = 10m, Weight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllCastingBatch_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var r1 = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllCastingBatchRecordsQueryHandler(ctx).Handle(
            new GetAllCastingBatchRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllCastingBatchRecordsQueryHandler(ctx).Handle(
            new GetAllCastingBatchRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllCastingBatch_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var active = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllCastingBatchRecordsQueryHandler(ctx).Handle(
            new GetAllCastingBatchRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdCastingBatch_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var created = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetCastingBatchByIdQueryHandler(ctx).Handle(
            new GetCastingBatchByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdCastingBatch_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var created = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetCastingBatchByIdQueryHandler(ctx).Handle(
            new GetCastingBatchByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdCastingBatch_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var res = await new GetCastingBatchByIdQueryHandler(ctx).Handle(
            new GetCastingBatchByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllCastingBatch_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("CastingBatch");
        var created = await new CreateCastingBatchRecordCommandHandler(ctx).Handle(
            new CreateCastingBatchRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteCastingBatchCommandHandler(ctx).Handle(
            new DeleteCastingBatchCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllCastingBatchRecordsQueryHandler(ctx).Handle(
            new GetAllCastingBatchRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetCastingBatchByIdQueryHandler(ctx).Handle(
            new GetCastingBatchByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
