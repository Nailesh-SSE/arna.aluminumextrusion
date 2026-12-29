using Arna.Aluminium.Extrusion.Application.Core.FinishMaster.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using TreatmentMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.TreatmentMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.FinishMaster.Queries;

public class FinishMasterQueryTests
{
    [Fact]
    public async Task GetAllFinishesQuery_ShouldReturnFinishesWithStepCounts()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var finish = new Domain.Entities.Core.FinishMaster
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-ANOD-CLR",
            FinishName = "Clear Anodized",
            FinishCategory = "Anodized",
            IsActive = true,
            IsDelete = false
        };
        context.FinishMaster.Add(finish);
        await context.SaveChangesAsync();

        context.FinishTreatmentMapping.AddRange(
            new FinishTreatmentMapping { FinishMasterId = finish.Id, SequenceNo = 1, TreatmentMasterId = 1, IsActive = true, IsDelete = false },
            new FinishTreatmentMapping { FinishMasterId = finish.Id, SequenceNo = 2, TreatmentMasterId = 1, IsActive = true, IsDelete = false }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllFinishesQueryHandler(context);
        var result = await handler.Handle(new GetAllFinishesQuery(1, 1), CancellationToken.None);

        Assert.NotNull(result);
        var dto = result.Find(f => f.FinishCode == "FIN-ANOD-CLR");
        Assert.NotNull(dto);
        Assert.Equal(2, dto.TreatmentStepCount);
        Assert.Equal("Ahmedabad Main Works", dto.PlantName);
    }

    [Fact]
    public async Task GetAllFinishesQuery_ShouldExcludeSoftDeleted()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.FinishMaster.AddRange(
            new Domain.Entities.Core.FinishMaster { BranchId = 1, PlantId = 1, FinishCode = "ACT-FIN", FinishName = "Active", FinishCategory = "Anodized", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.FinishMaster { BranchId = 1, PlantId = 1, FinishCode = "DEL-FIN", FinishName = "Deleted", FinishCategory = "Anodized", IsActive = true, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllFinishesQueryHandler(context);
        var result = await handler.Handle(new GetAllFinishesQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Contains(result, f => f.FinishCode == "ACT-FIN");
        Assert.DoesNotContain(result, f => f.FinishCode == "DEL-FIN");
    }

    [Fact]
    public async Task GetFinishByIdQuery_WhenFound_ShouldReturnStepsOrdered()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var finish = new Domain.Entities.Core.FinishMaster
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-WITH-STEPS",
            FinishName = "Finish With Steps",
            FinishCategory = "Powder Coated",
            IsActive = true,
            IsDelete = false
        };
        context.FinishMaster.Add(finish);
        await context.SaveChangesAsync();

        var trt = new TreatmentMasterEntity
        {
            Id = 10,
            BranchId = 1,
            TreatmentCode = "TRT-CLEAN",
            TreatmentName = "Chemical Cleaning",
            IsActive = true,
            IsDelete = false
        };
        context.TreatmentMaster.Add(trt);

        context.FinishTreatmentMapping.AddRange(
            new FinishTreatmentMapping { FinishMasterId = finish.Id, SequenceNo = 2, TreatmentMasterId = 10, StepDescription = "Second Step", IsActive = true, IsDelete = false },
            new FinishTreatmentMapping { FinishMasterId = finish.Id, SequenceNo = 1, TreatmentMasterId = 10, StepDescription = "First Step", IsActive = true, IsDelete = false }
        );
        await context.SaveChangesAsync();

        var handler = new GetFinishByIdQueryHandler(context);
        var result = await handler.Handle(new GetFinishByIdQuery(finish.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(finish.Id, result.Id);
        Assert.Equal(2, result.TreatmentStepCount);
        Assert.NotNull(result.TreatmentSteps);
        Assert.Equal("First Step", result.TreatmentSteps[0].StepDescription);
        Assert.Equal("Second Step", result.TreatmentSteps[1].StepDescription);
    }

    [Fact]
    public async Task GetFinishByIdQuery_WhenNotFoundOrDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var deletedFinish = new Domain.Entities.Core.FinishMaster
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "DEL-FIN-Q",
            FinishName = "Deleted",
            FinishCategory = "Other",
            IsActive = true,
            IsDelete = true
        };
        context.FinishMaster.Add(deletedFinish);
        await context.SaveChangesAsync();

        var handler = new GetFinishByIdQueryHandler(context);
        var resNotFound = await handler.Handle(new GetFinishByIdQuery(9999), CancellationToken.None);
        var resDeleted = await handler.Handle(new GetFinishByIdQuery(deletedFinish.Id), CancellationToken.None);

        Assert.Null(resNotFound);
        Assert.Null(resDeleted);
    }
}
