using Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.TreatmentMaster.Queries;

public class TreatmentMasterQueryTests
{
    [Fact]
    public async Task GetAllTreatmentsQuery_ShouldReturnActiveTreatments()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.TreatmentMaster.AddRange(
            new Domain.Entities.Core.TreatmentMaster { BranchId = 1, TreatmentCode = "TRT-ANOD", TreatmentName = "Anodizing", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.TreatmentMaster { BranchId = 1, TreatmentCode = "DEL-TRT", TreatmentName = "Deleted", IsActive = true, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllTreatmentsQueryHandler(context);
        var result = await handler.Handle(new GetAllTreatmentsQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Contains(result, t => t.TreatmentCode == "TRT-ANOD");
        Assert.DoesNotContain(result, t => t.TreatmentCode == "DEL-TRT");
    }

    [Fact]
    public async Task GetAllTreatmentsQuery_ShouldFilterByBranch()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.TreatmentMaster.AddRange(
            new Domain.Entities.Core.TreatmentMaster { BranchId = 1, TreatmentCode = "TR1", TreatmentName = "TR 1", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.TreatmentMaster { BranchId = 2, TreatmentCode = "TR2", TreatmentName = "TR 2", IsActive = true, IsDelete = false }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllTreatmentsQueryHandler(context);
        var result = await handler.Handle(new GetAllTreatmentsQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.All(result, t => Assert.Equal(1, t.BranchId));
    }

    [Fact]
    public async Task GetTreatmentByIdQuery_WhenFound_ShouldReturnTreatmentDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var entity = new Domain.Entities.Core.TreatmentMaster
        {
            BranchId = 1,
            TreatmentCode = "TRT-ID",
            TreatmentName = "Direct Query Treatment",
            Description = "Anodize bath process",
            IsActive = true,
            IsDelete = false
        };
        context.TreatmentMaster.Add(entity);
        await context.SaveChangesAsync();

        var handler = new GetTreatmentByIdQueryHandler(context);
        var result = await handler.Handle(new GetTreatmentByIdQuery(entity.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(entity.Id, result.Id);
        Assert.Equal("TRT-ID", result.TreatmentCode);
        Assert.Equal("Direct Query Treatment", result.TreatmentName);
    }

    [Fact]
    public async Task GetTreatmentByIdQuery_WhenNotFoundOrDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var deleted = new Domain.Entities.Core.TreatmentMaster
        {
            BranchId = 1,
            TreatmentCode = "TRT-DEL-Q",
            TreatmentName = "Deleted",
            IsActive = true,
            IsDelete = true
        };
        context.TreatmentMaster.Add(deleted);
        await context.SaveChangesAsync();

        var handler = new GetTreatmentByIdQueryHandler(context);
        var resNotFound = await handler.Handle(new GetTreatmentByIdQuery(9999), CancellationToken.None);
        var resDeleted = await handler.Handle(new GetTreatmentByIdQuery(deleted.Id), CancellationToken.None);

        Assert.Null(resNotFound);
        Assert.Null(resDeleted);
    }
}
