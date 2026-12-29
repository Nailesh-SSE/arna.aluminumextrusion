using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingChemicalComposition.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.CastingChemicalComposition.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MeltingAndCasting.CastingChemicalComposition.Queries;

public class CastingChemicalCompositionQueryTests
{
    private static CastingChemicalCompositionRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new CastingChemicalCompositionRecordDto { IsActive = true, UomId = 1, ChemicalValue = 10m, ChemicalKey = "TEST-ChemicalKey", TestedByUserId = 1, UpperLimit = 10m, CastingBatchId = 1, TestedOn = DateTime.UtcNow, SampleNo = "TEST-SampleNo", IsWithinSpecification = true, LowerLimit = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllCastingChemicalComposition_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var r1 = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllCastingChemicalCompositionRecordsQueryHandler(ctx).Handle(
            new GetAllCastingChemicalCompositionRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllCastingChemicalCompositionRecordsQueryHandler(ctx).Handle(
            new GetAllCastingChemicalCompositionRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllCastingChemicalComposition_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var active = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllCastingChemicalCompositionRecordsQueryHandler(ctx).Handle(
            new GetAllCastingChemicalCompositionRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdCastingChemicalComposition_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var created = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetCastingChemicalCompositionByIdQueryHandler(ctx).Handle(
            new GetCastingChemicalCompositionByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdCastingChemicalComposition_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var created = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetCastingChemicalCompositionByIdQueryHandler(ctx).Handle(
            new GetCastingChemicalCompositionByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdCastingChemicalComposition_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var res = await new GetCastingChemicalCompositionByIdQueryHandler(ctx).Handle(
            new GetCastingChemicalCompositionByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllCastingChemicalComposition_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("CastingChemicalComposition");
        var created = await new CreateCastingChemicalCompositionCommandHandler(ctx).Handle(
            new CreateCastingChemicalCompositionCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteCastingChemicalCompositionCommandHandler(ctx).Handle(
            new DeleteCastingChemicalCompositionCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllCastingChemicalCompositionRecordsQueryHandler(ctx).Handle(
            new GetAllCastingChemicalCompositionRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetCastingChemicalCompositionByIdQueryHandler(ctx).Handle(
            new GetCastingChemicalCompositionByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
