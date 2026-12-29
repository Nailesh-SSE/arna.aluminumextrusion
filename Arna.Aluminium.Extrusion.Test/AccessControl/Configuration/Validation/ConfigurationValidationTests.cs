using Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Configuration.Validation;

public class ConfigurationValidationTests
{
    private readonly UpdateConfigurationCommandValidator _validator = new();

    [Fact]
    public void UpdateConfigurationValidator_WhenValid_ShouldPassValidation()
    {
        var command = new UpdateConfigurationCommand
        {
            Dto = new UpdateConfigurationDto
            {
                Id = 1,
                Configkey = "EXTRUSION_PREHEAT_TEMP_MAX",
                ConfigName = "Maximum Billet Preheating Temp (Celsius)",
                ConfigValue = "520",
                BranchId = 1
            }
        };

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void UpdateConfigurationValidator_WhenIdZero_ShouldFail()
    {
        var command = new UpdateConfigurationCommand
        {
            Dto = new UpdateConfigurationDto
            {
                Id = 0,
                Configkey = "KEY",
                ConfigName = "Name",
                ConfigValue = "Val"
            }
        };

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Id"));
    }

    [Fact]
    public void UpdateConfigurationValidator_WhenConfigKeyEmpty_ShouldFail()
    {
        var command = new UpdateConfigurationCommand
        {
            Dto = new UpdateConfigurationDto
            {
                Id = 1,
                Configkey = "",
                ConfigName = "Name",
                ConfigValue = "Val"
            }
        };

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Configkey"));
    }
}
