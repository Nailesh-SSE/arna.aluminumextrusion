using Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Forms.Commands;

public class FormsCommandTests
{
    [Fact]
    public async Task CreateForm_WithValidData_ShouldCreateFormAndStandardRules()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateFormCommandHandler(context);

        var command = new CreateFormCommand(new CreateFormsDto
        {
            FormCode = "BILLET_RECEIPT",
            FormName = "Raw Billet Inbound Receipt",
            FormUrl = "/billet-receipt",
            ShowInMenu = true,
            DisplayIndex = 10,
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var form = await context.Forms.FindAsync(result.Data);
        Assert.NotNull(form);
        Assert.Equal("BILLET_RECEIPT", form.FormCode);

        // Verify standard business rules were generated
        var rules = await context.FormBusinessRules.Where(r => r.FormId == form.Id).ToListAsync();
        Assert.True(rules.Count >= 5);
        Assert.Contains(rules, r => r.RulesCode == "VIEW");
        Assert.Contains(rules, r => r.RulesCode == "ADD");
    }

    [Fact]
    public async Task CreateForm_WithDuplicateCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateFormCommandHandler(context);

        var command = new CreateFormCommand(new CreateFormsDto
        {
            FormCode = "ROUTE", // Already exists
            FormName = "Duplicate Route Form",
            FormUrl = "/duplicate-route"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }
}
