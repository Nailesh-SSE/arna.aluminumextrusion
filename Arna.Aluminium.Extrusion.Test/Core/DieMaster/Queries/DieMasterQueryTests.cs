using Arna.Aluminium.Extrusion.Application.Core.DieMaster.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.DieMaster.Queries;

public class DieMasterQueryTests
{
    [Fact]
    public async Task GetAllDieMastersQuery_ShouldReturnDiesWithJoinedData()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var profile = new ProfileMasterEntity
        {
            Id = 20,
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-20",
            ProfileName = "Window Frame",
            AlloyId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.ProfileMaster.Add(profile);

        var die = new Domain.Entities.Core.DieMaster
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-Q-01",
            DieName = "Extrusion Die Q1",
            ProfileId = 20,
            DieType = "Hollow",
            CavityCount = 2,
            StatusId = 5,
            LocationId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.DieMaster.Add(die);
        await context.SaveChangesAsync();

        var handler = new GetAllDieMastersQueryHandler(context);
        var result = await handler.Handle(new GetAllDieMastersQuery(1, 1), CancellationToken.None);

        Assert.NotNull(result);
        var dto = result.Find(d => d.DieCode == "DIE-Q-01");
        Assert.NotNull(dto);
        Assert.Equal("SEC-20", dto.ProfileCode);
        Assert.Equal("Window Frame", dto.ProfileName);
        Assert.Equal("Ahmedabad Main Works", dto.PlantName);
        Assert.Equal("Active / Approved", dto.StatusName);
    }

    [Fact]
    public async Task GetAllDieMastersQuery_ShouldExcludeSoftDeleted()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.DieMaster.AddRange(
            new Domain.Entities.Core.DieMaster { BranchId = 1, PlantId = 1, DieCode = "ACT-DIE", DieName = "Active", ProfileId = 1, StatusId = 5, CavityCount = 1, IsActive = true, IsDelete = false },
            new Domain.Entities.Core.DieMaster { BranchId = 1, PlantId = 1, DieCode = "DEL-DIE", DieName = "Deleted", ProfileId = 1, StatusId = 5, CavityCount = 1, IsActive = true, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllDieMastersQueryHandler(context);
        var result = await handler.Handle(new GetAllDieMastersQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Contains(result, d => d.DieCode == "ACT-DIE");
        Assert.DoesNotContain(result, d => d.DieCode == "DEL-DIE");
    }

    [Fact]
    public async Task GetDieMasterByIdQuery_WhenFound_ShouldReturnDieMasterDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var profile = new ProfileMasterEntity
        {
            Id = 21,
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-21",
            ProfileName = "Curtain Wall Section",
            AlloyId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.ProfileMaster.Add(profile);

        var die = new Domain.Entities.Core.DieMaster
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-BY-ID",
            DieName = "Single Die",
            ProfileId = 21,
            DieType = "Solid",
            CavityCount = 1,
            StatusId = 5,
            IsActive = true,
            IsDelete = false
        };
        context.DieMaster.Add(die);
        await context.SaveChangesAsync();

        var handler = new GetDieMasterByIdQueryHandler(context);
        var result = await handler.Handle(new GetDieMasterByIdQuery(die.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(die.Id, result.Id);
        Assert.Equal("DIE-BY-ID", result.DieCode);
        Assert.Equal("SEC-21", result.ProfileCode);
    }

    [Fact]
    public async Task GetDieMasterByIdQuery_WhenNotFoundOrDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var deletedDie = new Domain.Entities.Core.DieMaster
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DEL-BY-ID",
            DieName = "Deleted",
            ProfileId = 1,
            StatusId = 5,
            CavityCount = 1,
            IsActive = true,
            IsDelete = true
        };
        context.DieMaster.Add(deletedDie);
        await context.SaveChangesAsync();

        var handler = new GetDieMasterByIdQueryHandler(context);
        var resNotFound = await handler.Handle(new GetDieMasterByIdQuery(9999), CancellationToken.None);
        var resDeleted = await handler.Handle(new GetDieMasterByIdQuery(deletedDie.Id), CancellationToken.None);

        Assert.Null(resNotFound);
        Assert.Null(resDeleted);
    }

    [Fact]
    public async Task GetDieMasterByIdQuery_WhenBranchIdMismatched_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var die = new Domain.Entities.Core.DieMaster
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-COMP1",
            DieName = "Branch 1 Die",
            ProfileId = 1,
            StatusId = 5,
            CavityCount = 2,
            IsActive = true,
            IsDelete = false
        };
        context.DieMaster.Add(die);
        await context.SaveChangesAsync();

        var handler = new GetDieMasterByIdQueryHandler(context);
        var resMatch = await handler.Handle(new GetDieMasterByIdQuery(die.Id, 1), CancellationToken.None);
        var resMismatch = await handler.Handle(new GetDieMasterByIdQuery(die.Id, 2), CancellationToken.None);

        Assert.NotNull(resMatch);
        Assert.Null(resMismatch);
    }
}
