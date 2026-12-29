using Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Queries;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;
using TechReviewEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.TechnicalFeasibilityReview;
using DieBluePrintsEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieBluePrints;

namespace Arna.Aluminium.Extrusion.Test.Core.DieBluePrints.Queries;

public class DieBluePrintsQueryTests
{
    private async Task SeedDataAsync(Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var profile = new ProfileMasterEntity
        {
            Id = 60,
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-Q-60",
            ProfileName = "Sliding Track Section",
            AlloyId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.ProfileMaster.Add(profile);

        var techReview = new TechReviewEntity
        {
            Id = 60,
            BranchId = 1,
            PlantId = 1,
            ReviewNo = "TFR-Q-60",
            SalesOrderItemId = 1,
            StatusId = 1,
            ReviewedByEmployeeId = 1,
            ReviewDate = DateTime.UtcNow,
            IsActive = true,
            IsDelete = false
        };
        context.TechnicalFeasibilityReview.Add(techReview);

        var blueprint1 = new DieBluePrintsEntity
        {
            Id = 1,
            DevelopmentNo = "DEV-PLT-1",
            BranchId = 1,
            PlantId = 1,
            TechnicalFeasibilityReviewId = 60,
            ProfileId = 60,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = 1,
            StatusId = 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };

        var blueprint2 = new DieBluePrintsEntity
        {
            Id = 2,
            DevelopmentNo = "DEV-PLT-2",
            BranchId = 1,
            PlantId = 2,
            TechnicalFeasibilityReviewId = 60,
            ProfileId = 60,
            DevelopmentType = "REPLACEMENT",
            RequestedByUserId = 1,
            StatusId = 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };

        context.DieBluePrints.AddRange(blueprint1, blueprint2);
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetAllDieBluePrintsQuery_ShouldFilterByPlant()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedDataAsync(context);

        var handler = new GetAllDieBluePrintsQueryHandler(context);
        var result = await handler.Handle(new GetAllDieBluePrintsQuery(1, 1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("DEV-PLT-1", result[0].DevelopmentNo);
        Assert.Equal("SEC-Q-60", result[0].ProfileCode);
    }

    [Fact]
    public async Task GetAllDieBluePrintsQuery_ShouldFilterByAllowedPlantIds()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedDataAsync(context);

        var handler = new GetAllDieBluePrintsQueryHandler(context);
        var result = await handler.Handle(new GetAllDieBluePrintsQuery(1, 0, new List<int> { 2 }), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("DEV-PLT-2", result[0].DevelopmentNo);
    }

    [Fact]
    public async Task GetDieBluePrintsByIdQuery_ShouldReturnDetailedDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedDataAsync(context);

        var handler = new GetDieBluePrintsByIdQueryHandler(context);
        var result = await handler.Handle(new GetDieBluePrintsByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("DEV-PLT-1", result.DevelopmentNo);
        Assert.Equal("SEC-Q-60", result.ProfileCode);
        Assert.Equal("TFR-Q-60", result.ReviewNo);
    }
}
