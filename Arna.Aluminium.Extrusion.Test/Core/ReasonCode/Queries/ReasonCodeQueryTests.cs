using Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ReasonCode.Queries;

public class ReasonCodeQueryTests
{
    [Fact]
    public async Task GetAllReasonCodesQuery_ShouldReturnActiveReasonCodes()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetAllReasonCodesQueryHandler(context);

        var result = await handler.Handle(new GetAllReasonCodesQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, r => r.ReasonCode == "DIE_LINES" && r.ReasonType == "SCRAP");
    }

    [Fact]
    public async Task GetReasonCodeByIdQuery_WhenFound_ShouldReturnReasonCodeDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new GetReasonCodeByIdQueryHandler(context);

        var result = await handler.Handle(new GetReasonCodeByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("DIE_LINES", result.ReasonCode);
    }
}
