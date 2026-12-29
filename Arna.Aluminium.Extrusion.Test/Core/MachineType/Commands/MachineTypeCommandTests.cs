using Arna.Aluminium.Extrusion.Application.Core.MachineType.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MachineType.Commands;

public class MachineTypeCommandTests
{
    [Fact]
    public async Task CreateMachineType_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateMachineTypeCommandHandler(context);

        var command = new CreateMachineTypeCommand(new CreateMachineTypeDto
        {
            BranchId = 1,
            MachineTypeCode = "MTYPE-AGE-OVN",
            MachineTypeName = "Air Recirculation Ageing Oven",
            Description = "15-Metric Ton batch heat treatment oven",
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var mt = await context.MachineType.FindAsync(result.Data);
        Assert.NotNull(mt);
        Assert.Equal("MTYPE-AGE-OVN", mt.MachineTypeCode);
    }

    [Fact]
    public async Task CreateMachineType_WithDuplicateCodeInSameBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateMachineTypeCommandHandler(context);

        var command = new CreateMachineTypeCommand(new CreateMachineTypeDto
        {
            BranchId = 1,
            MachineTypeCode = "MTYPE-EXTR-PRESS", // Already seeded
            MachineTypeName = "Duplicate Press Class"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }
}
