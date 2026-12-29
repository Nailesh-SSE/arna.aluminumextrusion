using Arna.Aluminium.Extrusion.Application.Core.Machine.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Machine.Queries;

public class MachineQueryTests
{
    [Fact]
    public async Task GetAllMachinesQuery_ShouldReturnActiveMachines()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllMachinesQueryHandler(context);

        var result = await handler.Handle(new GetAllMachinesQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, m => m.MachineCode == "EXTR-PRS-1800T");
    }

    [Fact]
    public async Task GetMachineByIdQuery_WhenFound_ShouldReturnMachineDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetMachineByIdQueryHandler(context);

        var result = await handler.Handle(new GetMachineByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("EXTR-PRS-1800T", result.MachineCode);
    }
}
