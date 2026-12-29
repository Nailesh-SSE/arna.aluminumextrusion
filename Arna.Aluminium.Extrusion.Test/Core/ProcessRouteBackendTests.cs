using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class ProcessRouteBackendTests
{
    [Fact]
    public async Task CreateRoute_WithValidHeaderAndSteps_ShouldSucceedAtomically()
    {
        // Arrange
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateProcessRouteMasterCommandHandler(context);

        var dto = new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-6063-T6",
            RouteName = "Standard 6063 Architectural Route",
            VersionNo = 1,
            StatusId = 5,
            EffectiveFrom = DateTime.UtcNow.Date,
            IsActive = true,
            Steps = new List<CreateProcessRouteStepDto>
            {
                new() { SequenceNo = 10, ProcessId = 1, IsMandatory = true },
                new() { SequenceNo = 20, ProcessId = 2, MachineId = 1, IsMandatory = true, IsQualityGate = true }
            }
        };

        // Act
        var result = await handler.Handle(new CreateProcessRouteMasterCommand(dto), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var savedRoute = await context.ProcessRouteMaster.FindAsync(result.Data);
        Assert.NotNull(savedRoute);
        Assert.Equal("RT-6063-T6", savedRoute.RouteCode);
        Assert.False(savedRoute.IsDelete);

        var savedSteps = await context.ProcessRouteStep
            .Where(s => s.ProcessRouteMasterId == result.Data && !s.IsDelete)
            .OrderBy(s => s.SequenceNo)
            .ToListAsync();

        Assert.Equal(2, savedSteps.Count);
        Assert.Equal(10, savedSteps[0].SequenceNo);
        Assert.Equal(20, savedSteps[1].SequenceNo);
        Assert.True(savedSteps[1].IsQualityGate);
    }

    [Fact]
    public async Task CreateRoute_WithoutSteps_ShouldFailValidation()
    {
        // Arrange
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateProcessRouteMasterCommandHandler(context);

        var dto = new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-EMPTY",
            RouteName = "Empty Route",
            VersionNo = 1,
            StatusId = 5,
            EffectiveFrom = DateTime.UtcNow.Date,
            Steps = new List<CreateProcessRouteStepDto>() // Zero steps!
        };

        // Act
        var result = await handler.Handle(new CreateProcessRouteMasterCommand(dto), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("at least one operation step", result.Message, StringComparison.OrdinalIgnoreCase);

        var exists = await context.ProcessRouteMaster.AnyAsync(r => r.RouteCode == "RT-EMPTY");
        Assert.False(exists);
    }

    [Fact]
    public async Task CreateRoute_WithDuplicateSequenceNumbers_ShouldFail()
    {
        // Arrange
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateProcessRouteMasterCommandHandler(context);

        var dto = new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-DUP-SEQ",
            RouteName = "Duplicate Sequence Route",
            VersionNo = 1,
            StatusId = 5,
            EffectiveFrom = DateTime.UtcNow.Date,
            Steps = new List<CreateProcessRouteStepDto>
            {
                new() { SequenceNo = 10, ProcessId = 1 },
                new() { SequenceNo = 10, ProcessId = 2 } // Duplicate sequence 10!
            }
        };

        // Act
        var result = await handler.Handle(new CreateProcessRouteMasterCommand(dto), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Duplicate step sequence number", result.Message);
    }

    [Fact]
    public async Task CreateRoute_WithDuplicateCodeAndVersionInSamePlant_ShouldFail()
    {
        // Arrange
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateProcessRouteMasterCommandHandler(context);

        var dto1 = new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-UNIQUE",
            RouteName = "First Route",
            VersionNo = 1,
            StatusId = 5,
            EffectiveFrom = DateTime.UtcNow.Date,
            Steps = new List<CreateProcessRouteStepDto>
            {
                new() { SequenceNo = 10, ProcessId = 1 }
            }
        };

        await handler.Handle(new CreateProcessRouteMasterCommand(dto1), CancellationToken.None);

        var dto2 = new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-UNIQUE", // Same RouteCode and Version in Plant 1!
            RouteName = "Duplicate Route Attempt",
            VersionNo = 1,
            StatusId = 5,
            EffectiveFrom = DateTime.UtcNow.Date,
            Steps = new List<CreateProcessRouteStepDto>
            {
                new() { SequenceNo = 10, ProcessId = 2 }
            }
        };

        // Act
        var result = await handler.Handle(new CreateProcessRouteMasterCommand(dto2), CancellationToken.None);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("already exists for the selected plant", result.Message);
    }

    [Fact]
    public async Task UpdateRoute_AddStepAndModifyHeader_ShouldUpdateAtomically()
    {
        // Arrange
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateProcessRouteMasterCommandHandler(context);
        var updateHandler = new UpdateProcessRouteMasterCommandHandler(context);

        var createDto = new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-UPDATE-TEST",
            RouteName = "Original Route Name",
            VersionNo = 1,
            StatusId = 5,
            EffectiveFrom = DateTime.UtcNow.Date,
            Steps = new List<CreateProcessRouteStepDto>
            {
                new() { SequenceNo = 10, ProcessId = 1 }
            }
        };

        var createRes = await createHandler.Handle(new CreateProcessRouteMasterCommand(createDto), CancellationToken.None);
        int routeId = createRes.Data;

        var existingStep = await context.ProcessRouteStep.FirstAsync(s => s.ProcessRouteMasterId == routeId);

        var updateDto = new UpdateProcessRouteMasterDto
        {
            Id = routeId,
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-UPDATE-TEST",
            RouteName = "Updated Route Name With 2 Steps",
            VersionNo = 1,
            StatusId = 5,
            EffectiveFrom = DateTime.UtcNow.Date,
            Steps = new List<UpdateProcessRouteStepDto>
            {
                // Existing step modified
                new() { Id = existingStep.Id, SequenceNo = 10, ProcessId = 1, IsMandatory = true },
                // New step added (Id = 0)
                new() { Id = 0, SequenceNo = 20, ProcessId = 2, IsMandatory = true, IsQualityGate = true }
            }
        };

        // Act
        var updateRes = await updateHandler.Handle(new UpdateProcessRouteMasterCommand(updateDto), CancellationToken.None);

        // Assert
        Assert.True(updateRes.IsSuccess);

        var updatedRoute = await context.ProcessRouteMaster.FindAsync(routeId);
        Assert.Equal("Updated Route Name With 2 Steps", updatedRoute!.RouteName);

        var steps = await context.ProcessRouteStep
            .Where(s => s.ProcessRouteMasterId == routeId && !s.IsDelete)
            .OrderBy(s => s.SequenceNo)
            .ToListAsync();

        Assert.Equal(2, steps.Count);
        Assert.Equal(10, steps[0].SequenceNo);
        Assert.Equal(20, steps[1].SequenceNo);
    }

    [Fact]
    public async Task DeleteRoute_ShouldSoftDeleteHeaderAndAllChildSteps()
    {
        // Arrange
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateProcessRouteMasterCommandHandler(context);
        var deleteHandler = new DeleteProcessRouteMasterCommandHandler(context);

        var createDto = new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-TO-DELETE",
            RouteName = "Route to Delete",
            VersionNo = 1,
            StatusId = 5,
            EffectiveFrom = DateTime.UtcNow.Date,
            Steps = new List<CreateProcessRouteStepDto>
            {
                new() { SequenceNo = 10, ProcessId = 1 },
                new() { SequenceNo = 20, ProcessId = 2 }
            }
        };

        var createRes = await createHandler.Handle(new CreateProcessRouteMasterCommand(createDto), CancellationToken.None);
        int routeId = createRes.Data;

        // Act
        var deleteRes = await deleteHandler.Handle(new DeleteProcessRouteMasterCommand(routeId, 1), CancellationToken.None);

        // Assert
        Assert.True(deleteRes.IsSuccess);

        var route = await context.ProcessRouteMaster.FindAsync(routeId);
        Assert.True(route!.IsDelete);

        var activeSteps = await context.ProcessRouteStep
            .Where(s => s.ProcessRouteMasterId == routeId && !s.IsDelete)
            .ToListAsync();

        Assert.Empty(activeSteps);

        var allSteps = await context.ProcessRouteStep
            .Where(s => s.ProcessRouteMasterId == routeId)
            .ToListAsync();

        Assert.Equal(2, allSteps.Count);
        Assert.All(allSteps, s => Assert.True(s.IsDelete));
    }

    [Fact]
    public async Task GetRouteByIdQuery_ShouldReturnHeaderWithOrderedStepsAndMetadata()
    {
        // Arrange
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateProcessRouteMasterCommandHandler(context);
        var queryHandler = new GetProcessRouteMasterByIdQueryHandler(context);

        var createDto = new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-QUERY-TEST",
            RouteName = "Query Route Test",
            VersionNo = 1,
            StatusId = 5,
            EffectiveFrom = DateTime.UtcNow.Date,
            Steps = new List<CreateProcessRouteStepDto>
            {
                new() { SequenceNo = 20, ProcessId = 2 },
                new() { SequenceNo = 10, ProcessId = 1 }
            }
        };

        var createRes = await createHandler.Handle(new CreateProcessRouteMasterCommand(createDto), CancellationToken.None);
        int routeId = createRes.Data;

        // Act
        var result = await queryHandler.Handle(new GetProcessRouteMasterByIdQuery(routeId), CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(routeId, result.Id);
        Assert.Equal("RT-QUERY-TEST", result.RouteCode);
        Assert.Equal(2, result.StepCount);
        Assert.Equal(2, result.Steps.Count);

        // Steps must be ordered by SequenceNo
        Assert.Equal(10, result.Steps[0].SequenceNo);
        Assert.Equal("PROC-BLT-HEAT", result.Steps[0].ProcessCode);
        Assert.Equal(20, result.Steps[1].SequenceNo);
        Assert.Equal("PROC-EXTR-PRESS", result.Steps[1].ProcessCode);
    }
}
