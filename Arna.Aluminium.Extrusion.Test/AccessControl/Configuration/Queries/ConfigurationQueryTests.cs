using Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Configuration.Queries;

public class ConfigurationQueryTests
{
    [Fact]
    public async Task GetAllConfigurationQuery_ShouldReturnConfigurations()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllConfigurationQueryHandler(context);

        var result = await handler.Handle(new GetAllConfigurationQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, c => c.Configkey == "PAGE_SIZE" && c.ConfigValue == "10");
    }
}
