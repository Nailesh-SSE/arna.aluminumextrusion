using Arna.Aluminium.Extrusion.Application.Core.ProductionBatch.Queries;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Queries;
using Arna.Aluminium.Extrusion.Application.Core.JobCard.Queries;
using Arna.Aluminium.Extrusion.Application.Core.BilletHeatingCharge.Queries;
using Arna.Aluminium.Extrusion.Application.Core.ExtrusionRun.Queries;
using Arna.Aluminium.Extrusion.Application.Core.CoolingLog.Queries;
using Arna.Aluminium.Extrusion.Application.Core.StretchingLog.Queries;
using Arna.Aluminium.Extrusion.Application.Core.CuttingLog.Queries;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOutput.Queries;
using Arna.Aluminium.Extrusion.Application.Core.ProductionRejection.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Module07Execution.Queries;

public class Module07ExecutionQueryTests
{
    [Fact]
    public async Task AllModule07GetAllQueries_WhenEmptyScope_ReturnEmptyCollectionsSafely()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();

        Assert.Empty(await new GetAllProductionOperationsQueryHandler(ctx).Handle(new GetAllProductionOperationsQuery(BranchId: 99, PlantId: 99), CancellationToken.None));
        Assert.Empty(await new GetAllJobCardsQueryHandler(ctx).Handle(new GetAllJobCardsQuery(BranchId: 99, PlantId: 99), CancellationToken.None));
        Assert.Empty(await new GetAllBilletHeatingChargesQueryHandler(ctx).Handle(new GetAllBilletHeatingChargesQuery(BranchId: 99, PlantId: 99), CancellationToken.None));
        Assert.Empty(await new GetAllExtrusionRunsQueryHandler(ctx).Handle(new GetAllExtrusionRunsQuery(BranchId: 99, PlantId: 99), CancellationToken.None));
        Assert.Empty(await new GetAllCoolingLogsQueryHandler(ctx).Handle(new GetAllCoolingLogsQuery(BranchId: 99, PlantId: 99), CancellationToken.None));
        Assert.Empty(await new GetAllStretchingLogsQueryHandler(ctx).Handle(new GetAllStretchingLogsQuery(BranchId: 99, PlantId: 99), CancellationToken.None));
        Assert.Empty(await new GetAllProductionBatchesQueryHandler(ctx).Handle(new GetAllProductionBatchesQuery(BranchId: 99, PlantId: 99), CancellationToken.None));
        Assert.Empty(await new GetAllCuttingLogsQueryHandler(ctx).Handle(new GetAllCuttingLogsQuery(BranchId: 99, PlantId: 99), CancellationToken.None));
        Assert.Empty(await new GetAllProductionOutputsQueryHandler(ctx).Handle(new GetAllProductionOutputsQuery(BranchId: 99, PlantId: 99), CancellationToken.None));
        Assert.Empty(await new GetAllProductionRejectionsQueryHandler(ctx).Handle(new GetAllProductionRejectionsQuery(BranchId: 99, PlantId: 99), CancellationToken.None));
    }

    [Fact]
    public async Task AllModule07GetByIdQueries_WhenMissing_ReturnNull()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();

        Assert.Null(await new GetProductionOperationByIdQueryHandler(ctx).Handle(new GetProductionOperationByIdQuery(999999), CancellationToken.None));
        Assert.Null(await new GetJobCardByIdQueryHandler(ctx).Handle(new GetJobCardByIdQuery(999999), CancellationToken.None));
        Assert.Null(await new GetBilletHeatingChargeByIdQueryHandler(ctx).Handle(new GetBilletHeatingChargeByIdQuery(999999), CancellationToken.None));
        Assert.Null(await new GetExtrusionRunByIdQueryHandler(ctx).Handle(new GetExtrusionRunByIdQuery(999999), CancellationToken.None));
        Assert.Null(await new GetCoolingLogByIdQueryHandler(ctx).Handle(new GetCoolingLogByIdQuery(999999), CancellationToken.None));
        Assert.Null(await new GetStretchingLogByIdQueryHandler(ctx).Handle(new GetStretchingLogByIdQuery(999999), CancellationToken.None));
        Assert.Null(await new GetProductionBatchByIdQueryHandler(ctx).Handle(new GetProductionBatchByIdQuery(999999), CancellationToken.None));
        Assert.Null(await new GetCuttingLogByIdQueryHandler(ctx).Handle(new GetCuttingLogByIdQuery(999999), CancellationToken.None));
        Assert.Null(await new GetProductionOutputByIdQueryHandler(ctx).Handle(new GetProductionOutputByIdQuery(999999), CancellationToken.None));
    }
}
