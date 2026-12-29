using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Commands;
using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Queries;

public class SurfaceTreatmentOrderQueryTests
{
    private static SurfaceTreatmentOrderRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new SurfaceTreatmentOrderRecordDto { SalesOrderId = 1, TreatmentMasterId = 1, IsActive = true, ProductionOperationId = 1, RequiredDate = DateOnly.FromDateTime(DateTime.UtcNow), OperatorUserId = 1, RequestKey = Guid.NewGuid(), StatusId = 1, IsOutsourced = true, OrderNo = "TEST-OrderNo", VendorSupplierId = 1, FinishMasterId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllSurfaceTreatmentOrder_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var r1 = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllSurfaceTreatmentOrderRecordsQueryHandler(ctx).Handle(
            new GetAllSurfaceTreatmentOrderRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllSurfaceTreatmentOrderRecordsQueryHandler(ctx).Handle(
            new GetAllSurfaceTreatmentOrderRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllSurfaceTreatmentOrder_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var active = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllSurfaceTreatmentOrderRecordsQueryHandler(ctx).Handle(
            new GetAllSurfaceTreatmentOrderRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdSurfaceTreatmentOrder_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var created = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetSurfaceTreatmentOrderByIdQueryHandler(ctx).Handle(
            new GetSurfaceTreatmentOrderByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdSurfaceTreatmentOrder_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var created = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetSurfaceTreatmentOrderByIdQueryHandler(ctx).Handle(
            new GetSurfaceTreatmentOrderByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdSurfaceTreatmentOrder_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var res = await new GetSurfaceTreatmentOrderByIdQueryHandler(ctx).Handle(
            new GetSurfaceTreatmentOrderByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllSurfaceTreatmentOrder_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("SurfaceTreatmentOrder");
        var created = await new CreateSurfaceTreatmentOrderRecordCommandHandler(ctx).Handle(
            new CreateSurfaceTreatmentOrderRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteSurfaceTreatmentOrderCommandHandler(ctx).Handle(
            new DeleteSurfaceTreatmentOrderCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllSurfaceTreatmentOrderRecordsQueryHandler(ctx).Handle(
            new GetAllSurfaceTreatmentOrderRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetSurfaceTreatmentOrderByIdQueryHandler(ctx).Handle(
            new GetSurfaceTreatmentOrderByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
