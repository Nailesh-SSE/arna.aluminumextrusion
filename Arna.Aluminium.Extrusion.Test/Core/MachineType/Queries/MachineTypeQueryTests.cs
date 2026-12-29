using Arna.Aluminium.Extrusion.Application.Core.MachineType.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MachineType.Queries;

public class MachineTypeQueryTests
{
    [Fact]
    public async Task GetAllMachineTypesQuery_ShouldReturnActiveMachineTypes()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllMachineTypesQueryHandler(context);

        var result = await handler.Handle(new GetAllMachineTypesQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, m => m.MachineTypeCode == "MTYPE-EXTR-PRESS");
    }

    [Fact]
    public async Task GetMachineTypeByIdQuery_WhenFound_ShouldReturnMachineTypeDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetMachineTypeByIdQueryHandler(context);

        var result = await handler.Handle(new GetMachineTypeByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("MTYPE-EXTR-PRESS", result.MachineTypeCode);
    }
}
