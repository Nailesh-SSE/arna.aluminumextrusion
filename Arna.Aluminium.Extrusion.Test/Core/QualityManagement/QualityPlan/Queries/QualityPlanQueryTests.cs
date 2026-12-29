using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlan.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.QualityPlan.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.QualityPlan.Queries;

public class QualityPlanQueryTests
{
    private static QualityPlanRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new QualityPlanRecordDto { QualityPlanCode = "TEST-QualityPlanCode", VersionNo = 1, EffectiveFrom = DateOnly.FromDateTime(DateTime.UtcNow), StatusId = 1, CustomerId = 1, EffectiveTo = DateOnly.FromDateTime(DateTime.UtcNow), IsActive = true, ProfileId = 1 };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllQualityPlan_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var r1 = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllQualityPlanRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllQualityPlanRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllQualityPlan_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var active = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllQualityPlanRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdQualityPlan_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var created = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityPlanByIdQueryHandler(ctx).Handle(
            new GetQualityPlanByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdQualityPlan_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var created = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetQualityPlanByIdQueryHandler(ctx).Handle(
            new GetQualityPlanByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdQualityPlan_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var res = await new GetQualityPlanByIdQueryHandler(ctx).Handle(
            new GetQualityPlanByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllQualityPlan_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("QualityPlan");
        var created = await new CreateQualityPlanRecordCommandHandler(ctx).Handle(
            new CreateQualityPlanRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteQualityPlanCommandHandler(ctx).Handle(
            new DeleteQualityPlanCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllQualityPlanRecordsQueryHandler(ctx).Handle(
            new GetAllQualityPlanRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetQualityPlanByIdQueryHandler(ctx).Handle(
            new GetQualityPlanByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
