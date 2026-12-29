using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityParameterMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityParameterMaster.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityParameterMaster.Queries;

public class QualityParameterMasterQueryTests
{
    private static QualityParameterMasterRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityParameterMasterRecordDto { ParameterCode = "TEST-ParameterCode", Description = "TEST-Description", DefaultUomId = 1, IsActive = true, ParameterName = "TEST-ParameterName", ParameterType = "TEST-ParameterType" };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllQualityParameterMaster_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var r1 = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllQualityParameterMasterRecordsQueryHandler(ctx).Handle(
            new GetAllQualityParameterMasterRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllQualityParameterMasterRecordsQueryHandler(ctx).Handle(
            new GetAllQualityParameterMasterRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllQualityParameterMaster_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var active = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllQualityParameterMasterRecordsQueryHandler(ctx).Handle(
            new GetAllQualityParameterMasterRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdQualityParameterMaster_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var created = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityParameterMasterByIdQueryHandler(ctx).Handle(
            new GetQualityParameterMasterByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdQualityParameterMaster_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var created = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityParameterMasterByIdQueryHandler(ctx).Handle(
            new GetQualityParameterMasterByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdQualityParameterMaster_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var res = await new GetQualityParameterMasterByIdQueryHandler(ctx).Handle(
            new GetQualityParameterMasterByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllQualityParameterMaster_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityParameterMaster");
        var created = await new CreateQualityParameterMasterCommandHandler(ctx).Handle(
            new CreateQualityParameterMasterCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteQualityParameterMasterCommandHandler(ctx).Handle(
            new DeleteQualityParameterMasterCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllQualityParameterMasterRecordsQueryHandler(ctx).Handle(
            new GetAllQualityParameterMasterRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetQualityParameterMasterByIdQueryHandler(ctx).Handle(
            new GetQualityParameterMasterByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
