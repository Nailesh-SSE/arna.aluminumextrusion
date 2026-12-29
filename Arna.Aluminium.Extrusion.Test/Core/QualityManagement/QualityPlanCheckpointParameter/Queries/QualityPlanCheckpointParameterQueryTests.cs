using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpointParameter.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlanCheckpointParameter.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityPlanCheckpointParameter.Queries;

public class QualityPlanCheckpointParameterQueryTests
{
    private static QualityPlanCheckpointParameterRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityPlanCheckpointParameterRecordDto { IsActive = true, SamplingUomId = 1, SpecificationText = "TEST-SpecificationText", SequenceNo = 1, SamplingQuantity = 10m, UpperLimit = 10m, TargetValue = 10m, QualityParameterId = 1, IsMandatory = true, QualityPlanCheckpointId = 1, LowerLimit = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllQualityPlanCheckpointParameter_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var r1 = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllQualityPlanCheckpointParameterRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanCheckpointParameterRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllQualityPlanCheckpointParameterRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanCheckpointParameterRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllQualityPlanCheckpointParameter_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var active = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllQualityPlanCheckpointParameterRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanCheckpointParameterRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdQualityPlanCheckpointParameter_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var created = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityPlanCheckpointParameterByIdQueryHandler(ctx).Handle(
            new GetQualityPlanCheckpointParameterByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdQualityPlanCheckpointParameter_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var created = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityPlanCheckpointParameterByIdQueryHandler(ctx).Handle(
            new GetQualityPlanCheckpointParameterByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdQualityPlanCheckpointParameter_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var res = await new GetQualityPlanCheckpointParameterByIdQueryHandler(ctx).Handle(
            new GetQualityPlanCheckpointParameterByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllQualityPlanCheckpointParameter_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlanCheckpointParameter");
        var created = await new CreateQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new CreateQualityPlanCheckpointParameterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteQualityPlanCheckpointParameterCommandHandler(ctx).Handle(
            new DeleteQualityPlanCheckpointParameterCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllQualityPlanCheckpointParameterRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanCheckpointParameterRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetQualityPlanCheckpointParameterByIdQueryHandler(ctx).Handle(
            new GetQualityPlanCheckpointParameterByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
