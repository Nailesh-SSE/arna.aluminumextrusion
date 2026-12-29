using Arna.Aluminium.Extrusion.Application.AccessControl.State.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.AccessControl.State.Commands;

public class StateCommandTests
{
    [Fact]
    public async Task CreateState_WithValidData_ShouldSucceedAndScopeToBranch()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateStateCommandHandler(context);

        var command = new CreateStateCommand
        {
            Dto = new CreateStateDto
            {
                BranchId = 1,
                CountryCode = "IN",
                StateCode = "27",
                StateName = "Maharashtra",
                IsActive = true,
                CreatedBy = 1
            }
        };

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var state = await context.State.FindAsync(result.Data);
        Assert.NotNull(state);
        Assert.Equal("27", state.StateCode);
        Assert.Equal("Maharashtra", state.StateName);
    }

    [Fact]
    public async Task CreateState_WithDuplicateCodeInSameBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateStateCommandHandler(context);

        var command = new CreateStateCommand
        {
            Dto = new CreateStateDto
            {
                BranchId = 1,
                CountryCode = "IN",
                StateCode = "24", // Already seeded for Gujarat
                StateName = "Duplicate Gujarat",
                IsActive = true
            }
        };

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }
}
