using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ProcessRouteMaster.Commands;

public class ProcessRouteMasterCommandTests
{
    [Fact]
    public async Task CreateRoute_WithValidHeaderAndSteps_ShouldSucceedAtomically()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateProcessRouteMasterCommandHandler(context);

        var command = new CreateProcessRouteMasterCommand(new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-6063-T6",
            RouteName = "Architectural 6063-T6 Standard Extrusion",
            VersionNo = 1,
            EffectiveFrom = DateTime.UtcNow.Date,
            StatusId = 5,
            IsActive = true,
            Steps = new List<CreateProcessRouteStepDto>
            {
                new CreateProcessRouteStepDto
                {
                    SequenceNo = 10,
                    ProcessId = 1,
                    MachineTypeId = 1,
                    IsMandatory = true,
                    IsQualityGate = false
                },
                new CreateProcessRouteStepDto
                {
                    SequenceNo = 20,
                    ProcessId = 2,
                    MachineId = 1,
                    IsMandatory = true,
                    IsQualityGate = true
                }
            }
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var savedRoute = await context.ProcessRouteMaster.FindAsync(result.Data);
        var savedSteps = await context.ProcessRouteStep.Where(s => s.ProcessRouteMasterId == result.Data).ToListAsync();

        Assert.NotNull(savedRoute);
        Assert.Equal("RT-6063-T6", savedRoute.RouteCode);
        Assert.Equal(2, savedSteps.Count);
    }

    [Fact]
    public async Task CreateRoute_WithoutSteps_ShouldFailValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateProcessRouteMasterCommandHandler(context);

        var command = new CreateProcessRouteMasterCommand(new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-NO-STEPS",
            RouteName = "Invalid Zero Step Route",
            VersionNo = 1,
            EffectiveFrom = DateTime.UtcNow.Date,
            StatusId = 5,
            Steps = new List<CreateProcessRouteStepDto>() // Empty!
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("at least one operation step", result.Message);
    }

    [Fact]
    public async Task CreateRoute_WithDuplicateSequenceNumbers_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateProcessRouteMasterCommandHandler(context);

        var command = new CreateProcessRouteMasterCommand(new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-DUP-SEQ",
            RouteName = "Duplicate Sequence Route",
            VersionNo = 1,
            EffectiveFrom = DateTime.UtcNow.Date,
            StatusId = 5,
            Steps = new List<CreateProcessRouteStepDto>
            {
                new CreateProcessRouteStepDto { SequenceNo = 10, ProcessId = 1 },
                new CreateProcessRouteStepDto { SequenceNo = 10, ProcessId = 2 } // Duplicate 10!
            }
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Duplicate step sequence number", result.Message);
    }

    [Fact]
    public async Task CreateRoute_CompleteExtrusionLifecycle_With6OperationSteps_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateProcessRouteMasterCommandHandler(context);

        // Models full aluminium extrusion process:
        // 1. Billet Pre-Heating (480C)
        // 2. Extrusion Pressing (1800T press)
        // 3. Water Quenching
        // 4. Profile Stretching (1% elongation)
        // 5. Precision Saw Cutting (6M length)
        // 6. Artificial Ageing (T6 temper, 185C for 6 hours)
        var command = new CreateProcessRouteMasterCommand(new CreateProcessRouteMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-6063-T6-FULL",
            RouteName = "Architectural 6063-T6 Full Lifecycle Route",
            VersionNo = 1,
            EffectiveFrom = DateTime.UtcNow.Date,
            StatusId = 5,
            IsActive = true,
            Steps = new List<CreateProcessRouteStepDto>
            {
                new CreateProcessRouteStepDto { SequenceNo = 10, ProcessId = 1, IsMandatory = true, MachineTypeId = 1 },
                new CreateProcessRouteStepDto { SequenceNo = 20, ProcessId = 2, IsMandatory = true, MachineId = 1, IsQualityGate = true },
                new CreateProcessRouteStepDto { SequenceNo = 30, ProcessId = 1, IsMandatory = true },
                new CreateProcessRouteStepDto { SequenceNo = 40, ProcessId = 2, IsMandatory = true },
                new CreateProcessRouteStepDto { SequenceNo = 50, ProcessId = 1, IsMandatory = true },
                new CreateProcessRouteStepDto { SequenceNo = 60, ProcessId = 2, IsMandatory = true, IsQualityGate = true }
            }
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var steps = await context.ProcessRouteStep.Where(s => s.ProcessRouteMasterId == result.Data).ToListAsync();
        Assert.Equal(6, steps.Count);
        Assert.Equal(2, steps.Count(s => s.IsQualityGate));
    }
}

