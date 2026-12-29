using Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Configuration.Commands;

public class ConfigurationCommandTests
{
    [Fact]
    public async Task CreateConfiguration_WithValidKey_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateConfigurationCommandHandler(context);

        var command = new CreateConfigurationCommand
        {
            Dto = new CreateConfigurationDto
            {
                BranchId = 1,
                Configkey = "QC_AUTO_HOLD",
                ConfigName = "Auto Hold On QC Failure",
                ConfigValue = "true",
                Description = "Automatically hold batch if tensile test fails",
                IsActive = true,
                CreatedBy = 1
            }
        };

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var config = await context.Configuration.FindAsync(result.Data);
        Assert.NotNull(config);
        Assert.Equal("QC_AUTO_HOLD", config.Configkey);
        Assert.Equal("true", config.ConfigValue);
    }

    [Fact]
    public async Task CreateConfiguration_WithDuplicateKeyInSameBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateConfigurationCommandHandler(context);

        var command = new CreateConfigurationCommand
        {
            Dto = new CreateConfigurationDto
            {
                BranchId = 1,
                Configkey = "PAGE_SIZE", // Already seeded
                ConfigName = "Duplicate Page Size",
                ConfigValue = "20"
            }
        };

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }
}
