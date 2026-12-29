using Arna.Aluminium.Extrusion.Application.Core.Uom.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Uom.Commands;

public class UomCommandTests
{
    [Fact]
    public async Task CreateUom_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateUomCommandHandler(context);

        var command = new CreateUomCommand(new CreateUomDto
        {
            BranchId = 1,
            UomCode = "MTR",
            UomName = "Meter",
            UomCategory = "LENGTH",
            IsBaseUnit = true,
            ConversionFactorToBase = 1m,
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var uom = await context.Uom.FindAsync(result.Data);
        Assert.NotNull(uom);
        Assert.Equal("MTR", uom.UomCode);
        Assert.True(uom.IsBaseUnit);
    }

    [Fact]
    public async Task CreateUom_WithDuplicateCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateUomCommandHandler(context);

        var command = new CreateUomCommand(new CreateUomDto
        {
            BranchId = 1,
            UomCode = "KG", // Already seeded
            UomName = "Duplicate Kilogram",
            UomCategory = "WEIGHT"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdateUom_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new UpdateUomCommandHandler(context);

        var updateCommand = new UpdateUomCommand(new UpdateUomDto
        {
            Id = 1, // KG
            BranchId = 1,
            UomCode = "KG",
            UomName = "Kilogram (Updated)",
            UomCategory = "WEIGHT",
            IsBaseUnit = true,
            ConversionFactorToBase = 1m,
            IsActive = true,
            UpdatedBy = 1
        });

        var result = await handler.Handle(updateCommand, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var uom = await context.Uom.FindAsync(1);
        Assert.NotNull(uom);
        Assert.Equal("Kilogram (Updated)", uom.UomName);
    }

    [Fact]
    public async Task DeleteUom_WhenBaseUnitHasDerivedUnits_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        // Add derived unit in WEIGHT
        context.Uom.Add(new Domain.Entities.Core.Uom
        {
            Id = 2,
            BranchId = 1,
            UomCode = "MT",
            UomName = "Metric Ton",
            UomCategory = "WEIGHT",
            IsBaseUnit = false,
            ConversionFactorToBase = 1000m,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var handler = new DeleteUomCommandHandler(context);
        var result = await handler.Handle(new DeleteUomCommand(1), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("base unit", result.Message);
    }

    [Fact]
    public async Task DeleteUom_WhenStandaloneUnit_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        // Add standalone derived unit
        context.Uom.Add(new Domain.Entities.Core.Uom
        {
            Id = 10,
            BranchId = 1,
            UomCode = "STANDALONE",
            UomName = "Standalone Unit",
            UomCategory = "WEIGHT",
            IsBaseUnit = false,
            ConversionFactorToBase = 5m,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var handler = new DeleteUomCommandHandler(context);
        var result = await handler.Handle(new DeleteUomCommand(10), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var deleted = await context.Uom.FindAsync(10);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDelete);
    }
}
