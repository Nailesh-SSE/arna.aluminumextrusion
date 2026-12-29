using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using DomainRouteMaster = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProcessRouteMaster;
using DomainRouteStep = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProcessRouteStep;

namespace Arna.Aluminium.Extrusion.Test.Core.ProcessRouteStep.Commands;

public class ProcessRouteStepCommandTests
{
    [Fact]
    public async Task CreateProcessRouteStep_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var route = new DomainRouteMaster
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-STEP-TEST",
            RouteName = "Step Test Route",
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

        var handler = new CreateProcessRouteStepCommandHandler(context);
        var command = new CreateProcessRouteStepCommand(new CreateProcessRouteStepDto
        {
            ProcessRouteMasterId = route.Id,
            SequenceNo = 10,
            ProcessId = 1,
            IsMandatory = true,
            IsQualityGate = false,
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var step = await context.ProcessRouteStep.FindAsync(result.Data);
        Assert.NotNull(step);
        Assert.Equal(10, step.SequenceNo);
        Assert.Equal(route.Id, step.ProcessRouteMasterId);
    }

    [Fact]
    public async Task CreateProcessRouteStep_WithDuplicateSequenceInSameRoute_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var route = new DomainRouteMaster
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-STEP-DUP",
            RouteName = "Duplicate Step Route",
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

        var handler = new CreateProcessRouteStepCommandHandler(context);
        var command = new CreateProcessRouteStepCommand(new CreateProcessRouteStepDto
        {
            ProcessRouteMasterId = route.Id,
            SequenceNo = 10, // Duplicate sequence 10!
            ProcessId = 2
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task DeleteProcessRouteStep_ShouldSoftDelete_WithoutDeletingRow()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var step = new DomainRouteStep
        {
            ProcessRouteMasterId = 1,
            SequenceNo = 99,
            ProcessId = 1,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = System.DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = System.DateTime.Now
        };
        context.ProcessRouteStep.Add(step);
        await context.SaveChangesAsync();

        var handler = new DeleteProcessRouteStepCommandHandler(context);
        var result = await handler.Handle(new DeleteProcessRouteStepCommand(step.Id, 1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var deleted = await context.ProcessRouteStep.FindAsync(step.Id);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDelete);
    }
}
