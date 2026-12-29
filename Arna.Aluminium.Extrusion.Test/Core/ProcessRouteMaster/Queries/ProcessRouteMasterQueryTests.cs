using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using DomainRouteMaster = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProcessRouteMaster;
using DomainRouteStep = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProcessRouteStep;

namespace Arna.Aluminium.Extrusion.Test.Core.ProcessRouteMaster.Queries;

public class ProcessRouteMasterQueryTests
{
    [Fact]
    public async Task GetProcessRouteMasterByIdQuery_ShouldReturnHeaderWithOrderedSteps()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var route = new DomainRouteMaster
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-QUERY-TEST",
            RouteName = "Query Test Route",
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

        context.ProcessRouteStep.AddRange(
            new DomainRouteStep { ProcessRouteMasterId = route.Id, SequenceNo = 20, ProcessId = 2, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now },
            new DomainRouteStep { ProcessRouteMasterId = route.Id, SequenceNo = 10, ProcessId = 1, IsActive = true, CreatedBy = 1, CreatedOn = DateTime.Now, UpdatedBy = 1, UpdatedOn = DateTime.Now }
        );
        await context.SaveChangesAsync();

        var handler = new GetProcessRouteMasterByIdQueryHandler(context);
        var result = await handler.Handle(new GetProcessRouteMasterByIdQuery(route.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("RT-QUERY-TEST", result.RouteCode);
        Assert.Equal(2, result.Steps.Count);
        // Verify steps are ordered ascending by sequence number
        Assert.Equal(10, result.Steps[0].SequenceNo);
        Assert.Equal(20, result.Steps[1].SequenceNo);
    }
}
