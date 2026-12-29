using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.NonConformance.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.NonConformance.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.NonConformance.Queries;

public class NonConformanceQueryTests
{
    private static NonConformanceRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new NonConformanceRecordDto { RawMaterialLotId = 1, NCRNo = "TEST-NCRNo", StatusId = 1, QualityCheckId = 1, Severity = "TEST-Severity", UomId = 1, Disposition = "TEST-Disposition", ProductionRejectionId = 1, ProductionBatchId = 1, RaisedByUserId = 1, WIPBatchId = 1, ProcessId = 1, AffectedQuantity = 10m, AffectedWeight = 10m, ReasonCodeId = 1, IsActive = true };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllNonConformance_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var r1 = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllNonConformanceRecordsQueryHandler(ctx).Handle(
            new GetAllNonConformanceRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllNonConformanceRecordsQueryHandler(ctx).Handle(
            new GetAllNonConformanceRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllNonConformance_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var active = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllNonConformanceRecordsQueryHandler(ctx).Handle(
            new GetAllNonConformanceRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdNonConformance_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var created = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetNonConformanceByIdQueryHandler(ctx).Handle(
            new GetNonConformanceByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdNonConformance_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var created = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetNonConformanceByIdQueryHandler(ctx).Handle(
            new GetNonConformanceByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdNonConformance_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var res = await new GetNonConformanceByIdQueryHandler(ctx).Handle(
            new GetNonConformanceByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllNonConformance_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("NonConformance");
        var created = await new CreateNonConformanceCommandHandler(ctx).Handle(
            new CreateNonConformanceCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteNonConformanceCommandHandler(ctx).Handle(
            new DeleteNonConformanceCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllNonConformanceRecordsQueryHandler(ctx).Handle(
            new GetAllNonConformanceRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetNonConformanceByIdQueryHandler(ctx).Handle(
            new GetNonConformanceByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
