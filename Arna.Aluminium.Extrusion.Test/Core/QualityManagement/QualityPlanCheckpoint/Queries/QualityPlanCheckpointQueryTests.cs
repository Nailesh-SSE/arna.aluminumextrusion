using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpoint.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpoint.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityPlanCheckpoint.Queries;

public class QualityPlanCheckpointQueryTests
{
    private static QualityPlanCheckpointRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityPlanCheckpointRecordDto { CheckpointCode = "TEST-CheckpointCode", CheckpointName = "TEST-CheckpointName", InspectionType = "TEST-InspectionType", SequenceNo = 1, IsActive = true, IsMandatory = true, ProcessId = 1, Description = "TEST-Description", QualityPlanId = 1, SamplingMethod = "TEST-SamplingMethod" };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllQualityPlanCheckpoint_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var r1 = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllQualityPlanCheckpointRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanCheckpointRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllQualityPlanCheckpointRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanCheckpointRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllQualityPlanCheckpoint_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var active = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllQualityPlanCheckpointRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanCheckpointRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdQualityPlanCheckpoint_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var created = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityPlanCheckpointByIdQueryHandler(ctx).Handle(
            new GetQualityPlanCheckpointByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdQualityPlanCheckpoint_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var created = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityPlanCheckpointByIdQueryHandler(ctx).Handle(
            new GetQualityPlanCheckpointByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdQualityPlanCheckpoint_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var res = await new GetQualityPlanCheckpointByIdQueryHandler(ctx).Handle(
            new GetQualityPlanCheckpointByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllQualityPlanCheckpoint_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpoint");
        var created = await new CreateQualityPlanCheckpointCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteQualityPlanCheckpointCommandHandler(ctx).Handle(
            new DeleteQualityPlanCheckpointCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllQualityPlanCheckpointRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanCheckpointRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetQualityPlanCheckpointByIdQueryHandler(ctx).Handle(
            new GetQualityPlanCheckpointByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
