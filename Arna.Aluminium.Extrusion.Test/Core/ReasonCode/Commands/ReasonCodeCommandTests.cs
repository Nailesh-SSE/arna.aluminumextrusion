using Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ReasonCode.Commands;

public class ReasonCodeCommandTests
{
    [Fact]
    public async Task CreateReasonCode_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateReasonCodeCommandHandler(context);

        var command = new CreateReasonCodeCommand(new CreateReasonCodeDto
        {
            BranchId = 1,
            PlantId = 1,
            ReasonType = "SCRAP",
            ReasonCode = "BLISTER_DEFECT",
            ReasonName = "Air Pocket Blister Defect",
            Description = "Trapped air in billet container during upset",
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var reason = await context.ReasonCode.FindAsync(result.Data);
        Assert.NotNull(reason);
        Assert.Equal("BLISTER_DEFECT", reason.Code);
        Assert.Equal("SCRAP", reason.ReasonType);
    }

    [Fact]
    public async Task CreateReasonCode_WithDuplicateCodeInSameBranchAndType_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateReasonCodeCommandHandler(context);

        var command = new CreateReasonCodeCommand(new CreateReasonCodeDto
        {
            BranchId = 1,
            PlantId = 1,
            ReasonType = "SCRAP",
            ReasonCode = "DIE_LINES", // Already exists
            ReasonName = "Duplicate Die Lines"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdateReasonCode_WhenModified_ShouldUpdateFields()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new UpdateReasonCodeCommandHandler(context);

        var command = new UpdateReasonCodeCommand(new UpdateReasonCodeDto
        {
            Id = 1,
            BranchId = 1,
            PlantId = 1,
            ReasonType = "SCRAP",
            ReasonCode = "DIE_LINES",
            ReasonName = "Severe Die Lines and Surface Scratches",
            UpdatedBy = 2
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var updated = await context.ReasonCode.FindAsync(1);
        Assert.NotNull(updated);
        Assert.Equal("Severe Die Lines and Surface Scratches", updated.ReasonName);
    }

    [Fact]
    public async Task DeleteReasonCode_ShouldSoftDelete_WithoutDeletingRow()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new DeleteReasonCodeCommandHandler(context);

        var result = await handler.Handle(new DeleteReasonCodeCommand(1, 1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var reason = await context.ReasonCode.FindAsync(1);
        Assert.NotNull(reason);
        Assert.True(reason.IsDelete);
    }
}
