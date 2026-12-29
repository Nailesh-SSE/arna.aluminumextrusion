using Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.FormBusinessRules.Queries;

public class FormBusinessRulesQueryTests
{
    [Fact]
    public async Task GetAllFormBusinessRulesQuery_ShouldReturnRules()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllFormBusinessRulesQueryHandler(context);

        var result = await handler.Handle(new GetAllFormBusinessRulesQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.Count >= 2);
        Assert.Contains(result, r => r.RulesCode == "VIEW");
    }

    [Fact]
    public async Task GetFormBusinessRulesByIdQuery_WhenFound_ShouldReturnDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetFormBusinessRulesByIdQueryHandler(context);

        var result = await handler.Handle(new GetFormBusinessRulesByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("VIEW", result.RulesCode);
    }
}
