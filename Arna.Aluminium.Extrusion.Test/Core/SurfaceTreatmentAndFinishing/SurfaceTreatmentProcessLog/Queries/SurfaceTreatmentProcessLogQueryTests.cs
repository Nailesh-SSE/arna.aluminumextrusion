using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Commands;
using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLog.Queries;

public class SurfaceTreatmentProcessLogQueryTests
{
    private static SurfaceTreatmentProcessLogRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new SurfaceTreatmentProcessLogRecordDto { OperatorUserId = 1, SurfaceTreatmentItemId = 1, OutputWeight = 10m, StartTime = DateTime.UtcNow, InputWeight = 10m, SequenceNo = 1, OutputQuantity = 10m, MachineId = 1, SurfaceTreatmentOrderId = 1, ParameterData = "TEST-ParameterData", InputQuantity = 10m, StatusId = 1, EndTime = DateTime.UtcNow, TreatmentMasterId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllSurfaceTreatmentProcessLog_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var r1 = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllSurfaceTreatmentProcessLogRecordsQueryHandler(ctx).Handle(
            new GetAllSurfaceTreatmentProcessLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllSurfaceTreatmentProcessLogRecordsQueryHandler(ctx).Handle(
            new GetAllSurfaceTreatmentProcessLogRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllSurfaceTreatmentProcessLog_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var active = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllSurfaceTreatmentProcessLogRecordsQueryHandler(ctx).Handle(
            new GetAllSurfaceTreatmentProcessLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdSurfaceTreatmentProcessLog_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var created = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetSurfaceTreatmentProcessLogByIdQueryHandler(ctx).Handle(
            new GetSurfaceTreatmentProcessLogByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdSurfaceTreatmentProcessLog_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var created = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetSurfaceTreatmentProcessLogByIdQueryHandler(ctx).Handle(
            new GetSurfaceTreatmentProcessLogByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdSurfaceTreatmentProcessLog_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var res = await new GetSurfaceTreatmentProcessLogByIdQueryHandler(ctx).Handle(
            new GetSurfaceTreatmentProcessLogByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllSurfaceTreatmentProcessLog_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentProcessLog");
        var created = await new CreateSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentProcessLogCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteSurfaceTreatmentProcessLogCommandHandler(ctx).Handle(
            new DeleteSurfaceTreatmentProcessLogCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllSurfaceTreatmentProcessLogRecordsQueryHandler(ctx).Handle(
            new GetAllSurfaceTreatmentProcessLogRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetSurfaceTreatmentProcessLogByIdQueryHandler(ctx).Handle(
            new GetSurfaceTreatmentProcessLogByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
