using Arna.Aluminium.Extrusion.Application.Core.MachineProcessMapping.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MachineProcessMapping.Queries;

public class MachineProcessMappingQueryTests
{
    [Fact]
    public async Task GetAllMachineProcessMappingsQuery_ShouldReturnMappings()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllMachineProcessMappingsQueryHandler(context);

        var result = await handler.Handle(new GetAllMachineProcessMappingsQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, m => m.MachineId == 1 && m.ProcessId == 2);
    }

    [Fact]
    public async Task GetMachineProcessMappingsByMachineQuery_ShouldFilterByTargetMachine()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetMachineProcessMappingsByMachineQueryHandler(context);

        var result = await handler.Handle(new GetMachineProcessMappingsByMachineQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.All(result, m => Assert.Equal(1, m.MachineId));
    }
}
