using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionResult.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionResult.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityInspectionResult.Queries;

public class QualityInspectionResultQueryTests
{
    private static QualityInspectionResultRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityInspectionResultRecordDto { QualityCheckId = 1, TextValue = "TEST-TextValue", QualityInspectionSampleId = 1, UomId = 1, IsActive = true, UpperLimit = 10m, MeasuredValue = 10m, QualityParameterId = 1, QualityPlanCheckpointParameterId = 1, TestCode = "TEST-TestCode", LowerLimit = 10m, ResultStatus = "TEST-ResultStatus" };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllQualityInspectionResult_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var r1 = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllQualityInspectionResultRecordsQueryHandler(ctx).Handle(
            new GetAllQualityInspectionResultRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllQualityInspectionResultRecordsQueryHandler(ctx).Handle(
            new GetAllQualityInspectionResultRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllQualityInspectionResult_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var active = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllQualityInspectionResultRecordsQueryHandler(ctx).Handle(
            new GetAllQualityInspectionResultRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdQualityInspectionResult_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var created = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityInspectionResultByIdQueryHandler(ctx).Handle(
            new GetQualityInspectionResultByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdQualityInspectionResult_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var created = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityInspectionResultByIdQueryHandler(ctx).Handle(
            new GetQualityInspectionResultByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdQualityInspectionResult_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var res = await new GetQualityInspectionResultByIdQueryHandler(ctx).Handle(
            new GetQualityInspectionResultByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllQualityInspectionResult_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionResult");
        var created = await new CreateQualityInspectionResultCommandHandler(ctx).Handle(
            new CreateQualityInspectionResultCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteQualityInspectionResultCommandHandler(ctx).Handle(
            new DeleteQualityInspectionResultCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllQualityInspectionResultRecordsQueryHandler(ctx).Handle(
            new GetAllQualityInspectionResultRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetQualityInspectionResultByIdQueryHandler(ctx).Handle(
            new GetQualityInspectionResultByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
