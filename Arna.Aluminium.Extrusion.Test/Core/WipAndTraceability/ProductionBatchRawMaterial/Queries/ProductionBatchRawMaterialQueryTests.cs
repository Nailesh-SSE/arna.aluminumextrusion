using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.ProductionBatchRawMaterial.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.WipAndTraceability.ProductionBatchRawMaterial.Queries;

public class ProductionBatchRawMaterialQueryTests
{
    private static ProductionBatchRawMaterialRecordDto CreateValidDto(int id = 0, bool isActive = true)
    {
        var dto = new ProductionBatchRawMaterialRecordDto { RawMaterialLotId = 1, BilletHeatingChargeItemId = 1, MaterialIssueItemId = 1, UomId = 1, ConsumptionDateTime = DateTime.UtcNow, ProductionBatchId = 1, Quantity = 10m, ExtrusionRunItemId = 1, IsActive = true, Weight = 10m };
        dto.Id = id;
        dto.IsActive = isActive;
        return dto;
    }

    [Fact]
    public async Task GetAllProductionBatchRawMaterial_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var r1 = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var r2 = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id),
            CancellationToken.None);
        Assert.True(r1.IsSuccess && r2.IsSuccess);

        var list1 = await new GetAllProductionBatchRawMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllProductionBatchRawMaterialRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        var list2 = await new GetAllProductionBatchRawMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllProductionBatchRawMaterialRecordsQuery(DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);

        Assert.Single(list1);
        Assert.Equal(r1.Data, list1[0].Id);
        Assert.Single(list2);
        Assert.Equal(r2.Data, list2[0].Id);
    }

    [Fact]
    public async Task GetAllProductionBatchRawMaterial_ShouldIncludeInactiveRecords_ForAdminReactivation()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var active = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        var inactive = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(0, false), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(active.IsSuccess && inactive.IsSuccess);

        var list = await new GetAllProductionBatchRawMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllProductionBatchRawMaterialRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Id == active.Data && x.IsActive);
        Assert.Contains(list, x => x.Id == inactive.Data && !x.IsActive);
    }

    [Fact]
    public async Task GetByIdProductionBatchRawMaterial_WhenFoundInScope_ShouldReturnDto()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var created = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetProductionBatchRawMaterialByIdQueryHandler(ctx).Handle(
            new GetProductionBatchRawMaterialByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);

        Assert.True(res.IsSuccess);
        Assert.NotNull(res.Data);
        Assert.Equal(created.Data, res.Data!.Id);
    }

    [Fact]
    public async Task GetByIdProductionBatchRawMaterial_WhenCrossScope_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var created = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(0, true), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        var res = await new GetProductionBatchRawMaterialByIdQueryHandler(ctx).Handle(
            new GetProductionBatchRawMaterialByIdQuery(created.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetByIdProductionBatchRawMaterial_WhenNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var res = await new GetProductionBatchRawMaterialByIdQueryHandler(ctx).Handle(
            new GetProductionBatchRawMaterialByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task GetAllProductionBatchRawMaterial_ShouldExcludeSoftDeletedRecords()
    {
        await using var ctx = DownstreamTestDb.Create("ProductionBatchRawMaterial");
        var created = await new CreateProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new CreateProductionBatchRawMaterialCommand(CreateValidDto(), DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);
        Assert.True(created.IsSuccess);

        await new DeleteProductionBatchRawMaterialCommandHandler(ctx).Handle(
            new DeleteProductionBatchRawMaterialCommand(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id),
            CancellationToken.None);

        var list = await new GetAllProductionBatchRawMaterialRecordsQueryHandler(ctx).Handle(
            new GetAllProductionBatchRawMaterialRecordsQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.Empty(list);

        var byId = await new GetProductionBatchRawMaterialByIdQueryHandler(ctx).Handle(
            new GetProductionBatchRawMaterialByIdQuery(created.Data, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id),
            CancellationToken.None);
        Assert.False(byId.IsSuccess);
    }
}
