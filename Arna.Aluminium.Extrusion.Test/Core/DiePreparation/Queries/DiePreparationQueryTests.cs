using Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.DiePreparation.Queries;

public class DiePreparationQueryTests
{
    private async Task SeedDataAsync(Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var die = new Domain.Entities.Core.DieMaster
        {
            Id = 80,
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-Q-80",
            DieName = "Solid Die Q80",
            ProfileId = 1,
            CavityCount = 1,
            StatusId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.DieMaster.Add(die);

        var prep1 = new Domain.Entities.Core.DiePreparation
        {
            Id = 1,
            BranchId = 1,
            PlantId = 1,
            DieId = 80,
            PreparationNo = "PREP-Q-01",
            PreparedByUserId = 1,
            WorkDescription = "Wire EDM machining",
            StartDate = DateTime.UtcNow,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };

        var prep2 = new Domain.Entities.Core.DiePreparation
        {
            Id = 2,
            BranchId = 1,
            PlantId = 2,
            DieId = 80,
            PreparationNo = "PREP-Q-02",
            PreparedByUserId = 1,
            WorkDescription = "Bearing hand-polishing",
            StartDate = DateTime.UtcNow,
            PreparationType = "REPAIR",
            StatusId = 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };

        context.DiePreparation.AddRange(prep1, prep2);
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetAllDiePreparationsQuery_ShouldFilterByPlant()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedDataAsync(context);

        var handler = new GetAllDiePreparationsQueryHandler(context);
        var result = await handler.Handle(new GetAllDiePreparationsQuery(1, 1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("PREP-Q-01", result[0].PreparationNo);
        Assert.Equal("DIE-Q-80", result[0].DieCode);
    }

    [Fact]
    public async Task GetDiePreparationByIdQuery_ShouldReturnDetailedDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedDataAsync(context);

        var handler = new GetDiePreparationByIdQueryHandler(context);
        var result = await handler.Handle(new GetDiePreparationByIdQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("PREP-Q-01", result.PreparationNo);
        Assert.Equal("DIE-Q-80", result.DieCode);
        Assert.Equal("NEW_MANUFACTURE", result.PreparationType);
    }
}
