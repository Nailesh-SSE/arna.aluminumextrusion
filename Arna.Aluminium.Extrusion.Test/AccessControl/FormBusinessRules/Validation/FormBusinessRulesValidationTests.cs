using Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.FormBusinessRules.Validation;

public class FormBusinessRulesValidationTests
{
    [Fact]
    public async Task CreateFormBusinessRulesValidator_WhenValid_ShouldPassValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateFormBusinessRulesCommandValidator(context);

        var command = new CreateFormBusinessRulesCommand
        {
            Dto = new CreateFormBusinessRulesDto
            {
                FormId = 1,
                Rules = "Can Approve Die Correction Report",
                RulesCode = "CAN_APPROVE_DIE_CORR",
                RulesValue = true,
                IsActive = true
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task CreateFormBusinessRulesValidator_WhenFormIdZero_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateFormBusinessRulesCommandValidator(context);

        var command = new CreateFormBusinessRulesCommand
        {
            Dto = new CreateFormBusinessRulesDto
            {
                FormId = 0,
                Rules = "Can Test",
                RulesCode = "CAN_TEST"
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("FormId"));
    }

    [Fact]
    public async Task CreateFormBusinessRulesValidator_WhenRulesCodeEmpty_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateFormBusinessRulesCommandValidator(context);

        var command = new CreateFormBusinessRulesCommand
        {
            Dto = new CreateFormBusinessRulesDto
            {
                FormId = 1,
                Rules = "Can Test",
                RulesCode = ""
            }
        };

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("RulesCode"));
    }
}
