using Arna.Aluminium.Extrusion.Application.AccessControl.State.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.State.Validation;

public class StateValidationTests
{
    private readonly CreateStateCommandValidator _validator = new();

    [Fact]
    public void CreateStateValidator_WhenValid_ShouldPassValidation()
    {
        var command = new CreateStateCommand(new CreateStateDto
        {
            BranchId = 1,
            StateCode = "MH",
            StateName = "Maharashtra",
            CountryCode = "IN",
            IsActive = true
        });

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateStateValidator_WhenStateCodeEmpty_ShouldFail()
    {
        var command = new CreateStateCommand(new CreateStateDto
        {
            BranchId = 1,
            StateCode = "",
            StateName = "Maharashtra"
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("StateCode"));
    }

    [Fact]
    public void CreateStateValidator_WhenStateNameEmpty_ShouldFail()
    {
        var command = new CreateStateCommand(new CreateStateDto
        {
            BranchId = 1,
            StateCode = "MH",
            StateName = ""
        });

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("StateName"));
    }
}
