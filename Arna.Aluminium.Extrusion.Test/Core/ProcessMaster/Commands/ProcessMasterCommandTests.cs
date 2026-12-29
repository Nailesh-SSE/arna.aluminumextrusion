using Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ProcessMaster.Commands;

public class ProcessMasterCommandTests
{
    [Fact]
    public async Task CreateProcessMaster_WithQualityGate_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateProcessMasterCommandHandler(context);

        var command = new CreateProcessMasterCommand(new CreateProcessMasterDto
        {
            BranchId = 1,
            ProcessCode = "PROC-AIR-WTR-QCH",
            ProcessName = "Intense Wave Quenching",
            ProcessCategory = "EXTRUSION",
            IsQualityRelevant = true,
            IsWipStage = true,
            IsActive = true,
            CreatedBy = 1
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        var proc = await context.ProcessMaster.FindAsync(result.Data);
        Assert.NotNull(proc);
        Assert.Equal("PROC-AIR-WTR-QCH", proc.ProcessCode);
        Assert.True(proc.IsQualityRelevant);
    }

    [Fact]
    public async Task CreateProcessMaster_WithDuplicateCodeInSameBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateProcessMasterCommandHandler(context);

        var command = new CreateProcessMasterCommand(new CreateProcessMasterDto
        {
            BranchId = 1,
            ProcessCode = "PROC-BLT-HEAT", // Already seeded
            ProcessName = "Duplicate Billet Heat",
            ProcessCategory = "EXTRUSION"
        });

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }
}
