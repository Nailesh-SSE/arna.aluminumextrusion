using Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.FormBusinessRules.Commands;

public class FormBusinessRulesCommandTests
{
    [Fact]
    public async Task CreateFormBusinessRules_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateFormBusinessRulesCommandHandler(context);

        var command = new CreateFormBusinessRulesCommand
        {
            Dto = new CreateFormBusinessRulesDto
            {
                FormId = 1,
                Rules = "APPROVE Route Version",
                RulesCode = "APPROVE",
                RulesValue = true,
                IsActive = true,
                CreatedBy = 1
            }
        };

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var rule = await context.FormBusinessRules.FindAsync(result.Data);
        Assert.NotNull(rule);
        Assert.Equal("APPROVE", rule.RulesCode);
        Assert.Equal(1, rule.FormId);
    }
}
