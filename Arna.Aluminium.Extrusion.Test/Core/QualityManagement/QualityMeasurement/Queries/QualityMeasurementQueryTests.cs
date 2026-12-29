using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityMeasurement.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityMeasurement.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityMeasurement.Queries;

public class QualityMeasurementQueryTests
{
    private static QualityMeasurementRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityMeasurementRecordDto { QualityInspectionResultId = 1, Value = 10m, MeasuredAt = DateTime.UtcNow, MeasurementPoint = "TEST-MeasurementPoint", IsActive = true, ReadingSequence = 1, MeasuredByUserId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllQualityMeasurement_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityMeasurement");
        var r1 = await new CreateQualityMeasurementCommandHandler(ctx).Handle(
            new CreateQualityMeasurementCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateQualityMeasurementCommandHandler(ctx).Handle(
            new CreateQualityMeasurementCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllQualityMeasurementRecordsQueryHandler(ctx).Handle(
            new GetAllQualityMeasurementRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllQualityMeasurementRecordsQueryHandler(ctx).Handle(
            new GetAllQualityMeasurementRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllQualityMeasurement_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("QualityMeasurement");
        var active = await new CreateQualityMeasurementCommandHandler(ctx).Handle(
            new CreateQualityMeasurementCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateQualityMeasurementCommandHandler(ctx).Handle(
            new CreateQualityMeasurementCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllQualityMeasurementRecordsQueryHandler(ctx).Handle(
            new GetAllQualityMeasurementRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdQualityMeasurement_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("QualityMeasurement");
        var created = await new CreateQualityMeasurementCommandHandler(ctx).Handle(
            new CreateQualityMeasurementCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityMeasurementByIdQueryHandler(ctx).Handle(
            new GetQualityMeasurementByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdQualityMeasurement_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityMeasurement");
        var created = await new CreateQualityMeasurementCommandHandler(ctx).Handle(
            new CreateQualityMeasurementCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityMeasurementByIdQueryHandler(ctx).Handle(
            new GetQualityMeasurementByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdQualityMeasurement_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityMeasurement");
        var res = await new GetQualityMeasurementByIdQueryHandler(ctx).Handle(
            new GetQualityMeasurementByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllQualityMeasurement_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityMeasurement");
        var created = await new CreateQualityMeasurementCommandHandler(ctx).Handle(
            new CreateQualityMeasurementCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteQualityMeasurementCommandHandler(ctx).Handle(
            new DeleteQualityMeasurementCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllQualityMeasurementRecordsQueryHandler(ctx).Handle(
            new GetAllQualityMeasurementRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetQualityMeasurementByIdQueryHandler(ctx).Handle(
            new GetQualityMeasurementByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
