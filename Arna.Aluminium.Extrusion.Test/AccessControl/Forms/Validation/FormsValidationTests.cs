using Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Forms.Validation;

public class FormsValidationTests
{
    [Fact]
    public async Task CreateFormValidator_WhenValid_ShouldPassValidation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateFormCommandValidator(context);

        var command = new CreateFormCommand(new CreateFormsDto
        {
            FormCode = "FRM-BLT-FURNACE",
            FormName = "Billet Preheating Furnace Log",
            FormUrl = "/production/billet-log",
            MenuIconClass = "fa-fire",
            DisplayIndex = 5,
            IsActive = true
        });

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task CreateFormValidator_WhenFormNameEmpty_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateFormCommandValidator(context);

        var command = new CreateFormCommand(new CreateFormsDto
        {
            FormCode = "FRM-TEST",
            FormName = "",
            FormUrl = "/production/billet-log",
            MenuIconClass = "fa-fire"
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("FormName"));
    }

    [Fact]
    public async Task CreateFormValidator_WhenDuplicateFormName_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var validator = new CreateFormCommandValidator(context);

        var command = new CreateFormCommand(new CreateFormsDto
        {
            FormCode = "FRM-DUP",
            FormName = "Process Route Builder", // Already seeded in TestDbContextFactory
            FormUrl = "/core/unique-route-url",
            MenuIconClass = "fa-route"
        });

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("already exists"));
    }
}
