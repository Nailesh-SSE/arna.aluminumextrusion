using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionSample.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityInspectionSample.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityInspectionSample.Queries;

public class QualityInspectionSampleQueryTests
{
    private static QualityInspectionSampleRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityInspectionSampleRecordDto { IsActive = true, UomId = 1, Quantity = 10m, SampleIdentifier = "TEST-SampleIdentifier", SampleNo = "TEST-SampleNo", QualityCheckId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllQualityInspectionSample_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var r1 = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllQualityInspectionSampleRecordsQueryHandler(ctx).Handle(
            new GetAllQualityInspectionSampleRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllQualityInspectionSampleRecordsQueryHandler(ctx).Handle(
            new GetAllQualityInspectionSampleRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllQualityInspectionSample_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var active = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllQualityInspectionSampleRecordsQueryHandler(ctx).Handle(
            new GetAllQualityInspectionSampleRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdQualityInspectionSample_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var created = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityInspectionSampleByIdQueryHandler(ctx).Handle(
            new GetQualityInspectionSampleByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdQualityInspectionSample_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var created = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityInspectionSampleByIdQueryHandler(ctx).Handle(
            new GetQualityInspectionSampleByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdQualityInspectionSample_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var res = await new GetQualityInspectionSampleByIdQueryHandler(ctx).Handle(
            new GetQualityInspectionSampleByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllQualityInspectionSample_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityInspectionSample");
        var created = await new CreateQualityInspectionSampleCommandHandler(ctx).Handle(
            new CreateQualityInspectionSampleCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteQualityInspectionSampleCommandHandler(ctx).Handle(
            new DeleteQualityInspectionSampleCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllQualityInspectionSampleRecordsQueryHandler(ctx).Handle(
            new GetAllQualityInspectionSampleRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetQualityInspectionSampleByIdQueryHandler(ctx).Handle(
            new GetQualityInspectionSampleByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
