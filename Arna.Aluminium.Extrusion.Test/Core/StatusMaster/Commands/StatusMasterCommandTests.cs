using Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.StatusMaster.Commands;

public class StatusMasterCommandTests
{
    [Fact]
    public async Task CreateStatusMaster_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateStatusMasterCommandHandler(context);

        var command = new CreateStatusMasterCommand(new CreateStatusMasterDto
        {
            BranchId = 1,
            StatusGroup = "MACHINE",
            StatusCode = "MAINTENANCE",
            StatusName = "Under Maintenance",
            Description = "Machine undergoing scheduled die maintenance",
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var status = await context.StatusMaster.FindAsync(result.Data);
        Assert.NotNull(status);
        Assert.Equal("MAINTENANCE", status.StatusCode);
        Assert.Equal("MACHINE", status.StatusGroup);
    }

    [Fact]
    public async Task CreateStatusMaster_WithDuplicateCodeInSameGroup_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateStatusMasterCommandHandler(context);

        var command = new CreateStatusMasterCommand(new CreateStatusMasterDto
        {
            BranchId = 1,
            StatusGroup = "ROUTE",
            StatusCode = "ACTIVE", // Already seeded in ROUTE group
            StatusName = "Duplicate Active"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdateStatusMaster_WhenModified_ShouldUpdateFields()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new UpdateStatusMasterCommandHandler(context);

        var command = new UpdateStatusMasterCommand(new UpdateStatusMasterDto
        {
            Id = 6, // Seeded DRAFT
            BranchId = 1,
            StatusGroup = "ROUTE",
            StatusCode = "DRAFT",
            StatusName = "Draft / Engineering In-Design",
            UpdatedBy = 2
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var updated = await context.StatusMaster.FindAsync(6);
        Assert.NotNull(updated);
        Assert.Equal("Draft / Engineering In-Design", updated.StatusName);
    }

    [Fact]
    public async Task DeleteStatusMaster_WhenAssociatedWithRoute_ShouldBlockDeletion()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        // Create a route that references StatusId = 5
        var route = new Domain.Entities.Core.ProcessRouteMaster
        {
            BranchId = 1,
            PlantId = 1,
            RouteCode = "RT-GUARD-TEST",
            RouteName = "Guard Test Route",
            VersionNo = 1,
            EffectiveFrom = System.DateTime.UtcNow.Date,
            StatusId = 5,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = System.DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = System.DateTime.Now
        };
        context.ProcessRouteMaster.Add(route);
        await context.SaveChangesAsync();

        var handler = new DeleteStatusMasterCommandHandler(context);
        var result = await handler.Handle(new DeleteStatusMasterCommand(5, 1), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Cannot delete Status as machines are associated", result.Message);
    }
}
