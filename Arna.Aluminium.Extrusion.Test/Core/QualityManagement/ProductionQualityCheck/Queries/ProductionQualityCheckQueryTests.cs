using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Core.Modules8To13;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.QualityManagement.ProductionQualityCheck.Queries;

public class ProductionQualityCheckQueryTests
{
    [Fact]
    public async Task GetAll_ShouldReturnOnlyAuthorizedScopeRecords()
    {
        await using var ctx = DownstreamTestDb.Create("PQC_QRY");
        await new SaveProductionQualityCheckCommandHandler(ctx).Handle(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto { SubjectType = "AGEING", ProductionBatchId = 1, InspectedQuantity = 10, InspectedWeight = 40 },
                DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id), CancellationToken.None);
        await new SaveProductionQualityCheckCommandHandler(ctx).Handle(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto { SubjectType = "AGEING", ProductionBatchId = 2, InspectedQuantity = 10, InspectedWeight = 40 },
                DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.User2Id), CancellationToken.None);

        var b1 = await new GetAllProductionQualityChecksQueryHandler(ctx).Handle(
            new GetAllProductionQualityChecksQuery(DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id), CancellationToken.None);
        Assert.Single(b1);
    }

    [Fact]
    public async Task GetById_WhenCrossScopeOrNotFound_ShouldFail()
    {
        await using var ctx = DownstreamTestDb.Create("PQC_QRY");
        var save = await new SaveProductionQualityCheckCommandHandler(ctx).Handle(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto { SubjectType = "FINISH", ProductionBatchId = 5, InspectedQuantity = 15, InspectedWeight = 60 },
                DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.User1Id), CancellationToken.None);

        var cross = await new GetProductionQualityCheckByIdQueryHandler(ctx).Handle(
            new GetProductionQualityCheckByIdQuery(save.Data, DownstreamTestDb.Branch2Id, DownstreamTestDb.Plant2Id, DownstreamTestDb.Company2Id), CancellationToken.None);
        Assert.False(cross.IsSuccess);

        var missing = await new GetProductionQualityCheckByIdQueryHandler(ctx).Handle(
            new GetProductionQualityCheckByIdQuery(999999, DownstreamTestDb.Branch1Id, DownstreamTestDb.Plant1Id, DownstreamTestDb.Company1Id), CancellationToken.None);
        Assert.False(missing.IsSuccess);
    }
}
