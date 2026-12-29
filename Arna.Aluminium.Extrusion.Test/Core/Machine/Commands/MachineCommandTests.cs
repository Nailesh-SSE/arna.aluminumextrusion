using Arna.Aluminium.Extrusion.Application.Core.Machine.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Machine.Commands;

public class MachineCommandTests
{
    [Fact]
    public async Task CreateMachine_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateMachineCommandHandler(context);

        var command = new CreateMachineCommand(new CreateMachineDto
        {
            BranchId = 1,
            PlantId = 1,
            MachineTypeId = 1,
            MachineCode = "EXTR-PRS-2500T",
            MachineName = "2500-Ton Heavy Structural Press",
            StatusId = 5,
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var machine = await context.Machine.FindAsync(result.Data);
        Assert.NotNull(machine);
        Assert.Equal("EXTR-PRS-2500T", machine.MachineCode);
        Assert.Equal(1, machine.PlantId);
    }

    [Fact]
    public async Task CreateMachine_WithDuplicateCodeInSamePlant_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateMachineCommandHandler(context);

        var command = new CreateMachineCommand(new CreateMachineDto
        {
            BranchId = 1,
            PlantId = 1,
            MachineTypeId = 1,
            MachineCode = "EXTR-PRS-1800T", // Already seeded in plant 1
            MachineName = "Duplicate Press"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }
}
