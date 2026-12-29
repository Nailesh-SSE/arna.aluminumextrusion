using Arna.Aluminium.Extrusion.Application.Core.MachineProcessMapping.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MachineProcessMapping.Commands;

public class MachineProcessMappingCommandTests
{
    [Fact]
    public async Task CreateMachineProcessMapping_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateMachineProcessMappingCommandHandler(context);

        var command = new CreateMachineProcessMappingCommand(new CreateMachineProcessMappingDto
        {
            BranchId = 1,
            MachineId = 1,
            ProcessId = 1, // Billet Pre-Heating
            IsDefaultProcess = false,
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var mapping = await context.MachineProcessMapping.FindAsync(result.Data);
        Assert.NotNull(mapping);
        Assert.Equal(1, mapping.MachineId);
        Assert.Equal(1, mapping.ProcessId);
    }

    [Fact]
    public async Task CreateMachineProcessMapping_WithDuplicatePair_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateMachineProcessMappingCommandHandler(context);

        var command = new CreateMachineProcessMappingCommand(new CreateMachineProcessMappingDto
        {
            BranchId = 1,
            MachineId = 1,
            ProcessId = 2, // Machine 1 + Process 2 already seeded
            IsDefaultProcess = true
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task DeleteMachineProcessMapping_ShouldSoftDelete_WithoutDeletingRow()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new DeleteMachineProcessMappingCommandHandler(context);

        var result = await handler.Handle(new DeleteMachineProcessMappingCommand(1, 1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var mapping = await context.MachineProcessMapping.FindAsync(1);
        Assert.NotNull(mapping);
        Assert.True(mapping.IsDelete);
    }
}
