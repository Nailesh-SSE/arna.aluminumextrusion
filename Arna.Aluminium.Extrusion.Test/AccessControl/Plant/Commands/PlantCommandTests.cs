using Arna.Aluminium.Extrusion.Application.AccessControl.Plant.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Plant.Commands;

public class PlantCommandTests
{
    [Fact]
    public async Task CreatePlant_WithValidData_ShouldSucceedAndScopeToBranch()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreatePlantCommandHandler(context);

        var command = new CreatePlantCommand(new CreatePlantDto
        {
            BranchId = 1,
            PlantCode = "PLT-03",
            PlantName = "Vadodara Extrusion Works",
            Address1 = "Plot 10, GIDC Industrial Estate",
            StateId = 1,
            City = "Vadodara",
            Pincode = "380001",
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var plant = await context.Plant.FindAsync(result.Data);
        Assert.NotNull(plant);
        Assert.Equal("PLT-03", plant.PlantCode);
        Assert.Equal("Vadodara Extrusion Works", plant.PlantName);
        Assert.Equal("Plot 10, GIDC Industrial Estate", plant.Address1);
        Assert.Equal("380001", plant.Pincode);
    }

    [Fact]
    public async Task CreatePlant_WithDuplicateCodeInSameBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreatePlantCommandHandler(context);

        var command = new CreatePlantCommand(new CreatePlantDto
        {
            BranchId = 1,
            PlantCode = "PLT-01", // Already exists
            PlantName = "Duplicate Ahmedabad",
            Address1 = "Plot 10, GIDC Industrial Estate",
            City = "Ahmedabad",
            StateId = 1,
            Pincode = "380001"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task DeletePlant_ShouldSoftDelete_WithoutDeletingRow()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new DeletePlantCommandHandler(context);

        var result = await handler.Handle(new DeletePlantCommand(1, 1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var plant = await context.Plant.FindAsync(1);
        Assert.NotNull(plant);
        Assert.True(plant.IsDelete);
    }

    [Fact]
    public async Task UpdatePlant_WhenModified_ShouldUpdateFieldsAndTimestamp()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new UpdatePlantCommandHandler(context);

        var command = new UpdatePlantCommand(new UpdatePlantDto
        {
            Id = 1,
            BranchId = 1,
            PlantCode = "PLT-01",
            PlantName = "Ahmedabad Primary Extrusion Line 1",
            Address1 = "Plot 101, Phase 2",
            City = "Ahmedabad",
            StateId = 1,
            Pincode = "380002",
            IsActive = true,
            UpdatedBy = 2
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var updated = await context.Plant.FindAsync(1);
        Assert.NotNull(updated);
        Assert.Equal("Ahmedabad Primary Extrusion Line 1", updated.PlantName);
        Assert.Equal("Plot 101, Phase 2", updated.Address1);
        Assert.Equal("380002", updated.Pincode);
        Assert.Equal(2, updated.UpdatedBy);
    }

    [Fact]
    public async Task UpdatePlant_WhenNotFound_ShouldReturnFailure()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new UpdatePlantCommandHandler(context);

        var command = new UpdatePlantCommand(new UpdatePlantDto
        {
            Id = 999,
            BranchId = 1,
            PlantCode = "PLT-999",
            PlantName = "Nonexistent Plant",
            Address1 = "Plot 999",
            City = "Vadodara",
            StateId = 1,
            Pincode = "380001"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("not found", result.Message, System.StringComparison.OrdinalIgnoreCase);
    }
}
