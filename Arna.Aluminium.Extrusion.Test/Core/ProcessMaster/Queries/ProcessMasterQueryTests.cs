using Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ProcessMaster.Queries;

public class ProcessMasterQueryTests
{
    [Fact]
    public async Task GetAllProcessMastersQuery_ShouldReturnActiveProcesses()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllProcessMastersQueryHandler(context);

        var result = await handler.Handle(new GetAllProcessMastersQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, p => p.ProcessCode == "PROC-EXTR-PRESS");
    }

    [Fact]
    public async Task GetProcessMasterByIdQuery_WhenFound_ShouldReturnProcessDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetProcessMasterByIdQueryHandler(context);

        var result = await handler.Handle(new GetProcessMasterByIdQuery(2), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(2, result.Id);
        Assert.Equal("PROC-EXTR-PRESS", result.ProcessCode);
        Assert.True(result.IsQualityRelevant);
    }
}
