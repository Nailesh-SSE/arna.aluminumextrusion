using Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.Forms.Queries;

public class FormsQueryTests
{
    [Fact]
    public async Task GetAllFormsQuery_ShouldReturnAllRegisteredForms()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllFormQueryHandler(context);

        var result = await handler.Handle(new GetAllFormQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.Count >= 1);
        Assert.Contains(result, f => f.FormCode == "ROUTE" && f.FormUrl == "/processroute");
    }

    [Fact]
    public async Task GetFormByIdQuery_WhenFound_ShouldReturnFormDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetFormByIdQueryHandler(context);

        var result = await handler.Handle(new GetFormByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("ROUTE", result.FormCode);
        Assert.True(result.ShowInMenu);
    }
}
