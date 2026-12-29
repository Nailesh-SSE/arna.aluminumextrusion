using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlan.Commands;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.AgeingPlan.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.HeatTreatmentAndAgeing.AgeingPlan.Queries;

public class AgeingPlanQueryTests
{
    private static AgeingPlanRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new AgeingPlanRecordDto { SoakTimeMinutes = 1, IsActive = true, PlanDate = DateOnly.FromDateTime(DateTime.UtcNow), TemperId = 1, MachineProcessMappingId = 1, StatusId = 1, PlanNo = "TEST-PlanNo", ProfileId = 1, CoolingMethod = "TEST-CoolingMethod", AgeingType = "TEST-AgeingType", RampRate = 10m, TargetTemperature = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllAgeingPlan_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlan");
        var r1 = await new CreateAgeingPlanRecordCommandHandler(ctx).Handle(
            new CreateAgeingPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateAgeingPlanRecordCommandHandler(ctx).Handle(
            new CreateAgeingPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllAgeingPlanRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingPlanRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllAgeingPlanRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingPlanRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllAgeingPlan_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlan");
        var active = await new CreateAgeingPlanRecordCommandHandler(ctx).Handle(
            new CreateAgeingPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateAgeingPlanRecordCommandHandler(ctx).Handle(
            new CreateAgeingPlanRecordCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllAgeingPlanRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingPlanRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdAgeingPlan_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlan");
        var created = await new CreateAgeingPlanRecordCommandHandler(ctx).Handle(
            new CreateAgeingPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetAgeingPlanByIdQueryHandler(ctx).Handle(
            new GetAgeingPlanByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdAgeingPlan_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlan");
        var created = await new CreateAgeingPlanRecordCommandHandler(ctx).Handle(
            new CreateAgeingPlanRecordCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetAgeingPlanByIdQueryHandler(ctx).Handle(
            new GetAgeingPlanByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdAgeingPlan_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlan");
        var res = await new GetAgeingPlanByIdQueryHandler(ctx).Handle(
            new GetAgeingPlanByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllAgeingPlan_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("AgeingPlan");
        var created = await new CreateAgeingPlanRecordCommandHandler(ctx).Handle(
            new CreateAgeingPlanRecordCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteAgeingPlanCommandHandler(ctx).Handle(
            new DeleteAgeingPlanCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllAgeingPlanRecordsQueryHandler(ctx).Handle(
            new GetAllAgeingPlanRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetAgeingPlanByIdQueryHandler(ctx).Handle(
            new GetAgeingPlanByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
