using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using DomainRouteMaster = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProcessRouteMaster;
using DomainRouteStep = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProcessRouteStep;

namespace Arna.Aluminium.Extrusion.Test.Core.ProcessRouteStep.Queries;

public class ProcessRouteStepQueryTests
{
    [Fact]
    public async Task GetStepsByRouteMasterQuery_ShouldReturnStepsForRoute()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var route = new DomainRouteMaster
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-STEPS-QRY",
            RouteName = "Query Steps Route",
            VersionNo = 1,
            EffectiveFrom = DateTime.UtcNow.Date,
            StatusId = 5,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.ProcessRouteMaster.Add(route);
        await context.SaveChangesAsync();

        context.ProcessRouteStep.Add(new DomainRouteStep
        {
            ProcessRouteMasterId = route.Id,
            SequenceNo = 10,
            ProcessId = 1,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        });
        await context.SaveChangesAsync();

        var handler = new GetStepsByRouteMasterQueryHandler(context);
        var result = await handler.Handle(new GetStepsByRouteMasterQuery(route.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(10, result[0].SequenceNo);
    }
}
