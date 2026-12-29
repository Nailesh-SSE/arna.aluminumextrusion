using Arna.Aluminium.Extrusion.Application.Core.DieTrial.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using DieMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieMaster;
using DiePreparationEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DiePreparation;
using DieTrialEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieTrial;
using TechReviewEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.TechnicalFeasibilityReview;

namespace Arna.Aluminium.Extrusion.Test.Core.DieTrial.Queries;

public class DieTrialQueryTests
{
    private async Task SeedDataAsync(Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var die = new DieMasterEntity
        {
            Id = 95,
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-TR-Q95",
            DieName = "Solid Die Q95",
            ProfileId = 1,
            CavityCount = 1,
            StatusId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.DieMaster.Add(die);

        var prep = new DiePreparationEntity
        {
            Id = 95,
            BranchId = 1,
            PlantId = 1,
            DieId = 95,
            PreparationNo = "PREP-TR-Q95",
            PreparedByUserId = 1,
            WorkDescription = "Initial prep",
            StartDate = DateTime.UtcNow,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DiePreparation.Add(prep);

        var review = new TechReviewEntity
        {
            Id = 95,
            BranchId = 1,
            PlantId = 1,
            ReviewNo = "TFR-TR-Q95",
            SalesOrderItemId = 1,
            StatusId = 1,
            ReviewedByEmployeeId = 1,
            ReviewDate = DateTime.UtcNow,
            IsActive = true,
            IsDelete = false
        };
        context.TechnicalFeasibilityReview.Add(review);

        var trial1 = new DieTrialEntity
        {
            Id = 1,
            TrialNo = "TR-PLT-1",
            BranchId = 1,
            PlantId = 1,
            DieId = 95,
            DiePreparationId = 95,
            TechnicalFeasibilityReviewId = 95,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = 1,
            CorrectionRequired = false,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };

        var trial2 = new DieTrialEntity
        {
            Id = 2,
            TrialNo = "TR-PLT-2",
            BranchId = 1,
            PlantId = 2,
            DieId = 95,
            DiePreparationId = 95,
            TechnicalFeasibilityReviewId = 95,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = 1,
            CorrectionRequired = true,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };

        context.DieTrial.AddRange(trial1, trial2);
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetAllDieTrialsQuery_ShouldFilterByPlant()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedDataAsync(context);

        var handler = new GetAllDieTrialsQueryHandler(context);
        var result = await handler.Handle(new GetAllDieTrialsQuery(1, 1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("TR-PLT-1", result[0].TrialNo);
        Assert.Equal("DIE-TR-Q95", result[0].DieCode);
        Assert.Equal("PREP-TR-Q95", result[0].PreparationNo);
    }

    [Fact]
    public async Task GetDieTrialByIdQuery_ShouldReturnDetailedDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedDataAsync(context);

        var handler = new GetDieTrialByIdQueryHandler(context);
        var result = await handler.Handle(new GetDieTrialByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("TR-PLT-1", result.TrialNo);
        Assert.Equal("DIE-TR-Q95", result.DieCode);
        Assert.Equal("TFR-TR-Q95", result.ReviewNo);
    }
}
