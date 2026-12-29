using Arna.Aluminium.Extrusion.Application.Core.Uom.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Uom.Queries;

public class UomQueryTests
{
    [Fact]
    public async Task GetAllUomsQuery_ShouldReturnActiveUoms()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllUomsQueryHandler(context);

        var result = await handler.Handle(new GetAllUomsQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, u => u.UomCode == "KG");
    }

    [Fact]
    public async Task GetUomByIdQuery_WhenFound_ShouldReturnUomDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetUomByIdQueryHandler(context);

        var result = await handler.Handle(new GetUomByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("KG", result.UomCode);
    }
}
