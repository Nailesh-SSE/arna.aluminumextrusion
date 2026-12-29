using Arna.Aluminium.Extrusion.Application.Core.ProfileMaster.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.ProfileMaster.Queries;

public class ProfileMasterQueryTests
{
    [Fact]
    public async Task GetAllProfilesQuery_ShouldReturnProfilesWithJoinedDimensionsAndPlants()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var profile = new Domain.Entities.Core.ProfileMaster
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-Q-01",
            ProfileName = "Profile Q1",
            AlloyId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.ProfileMaster.Add(profile);
        await context.SaveChangesAsync();

        var dim = new ProfileDimension
        {
            ProfileId = profile.Id,
            DimensionCode = "DIM-Q",
            DimensionName = "Dimension Q",
            NominalValue = 15m,
            InspectionOrder = 1,
            IsActive = true,
            IsDelete = false
        };
        context.ProfileDimension.Add(dim);

        context.ProfilePlantMapping.Add(new ProfilePlantMapping
        {
            ProfileId = profile.Id,
            PlantId = 1,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var handler = new GetAllProfilesQueryHandler(context);
        var result = await handler.Handle(new GetAllProfilesQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        var dto = result.Find(p => p.ProfileCode == "SEC-Q-01");
        Assert.NotNull(dto);
        Assert.Single(dto.Dimensions);
        Assert.Single(dto.PlantMappings);
        Assert.Equal("Ahmedabad Main Works", dto.PlantMappings[0].PlantName);
    }

    [Fact]
    public async Task GetAllProfilesQuery_ShouldExcludeSoftDeleted()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.ProfileMaster.AddRange(
            new Domain.Entities.Core.ProfileMaster { BranchId = 1, ItemId = 1, ProfileCode = "ACT-SEC", ProfileName = "Active", AlloyId = 1, IsActive = true, IsDelete = false },
            new Domain.Entities.Core.ProfileMaster { BranchId = 1, ItemId = 1, ProfileCode = "DEL-SEC", ProfileName = "Deleted", AlloyId = 1, IsActive = true, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllProfilesQueryHandler(context);
        var result = await handler.Handle(new GetAllProfilesQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Contains(result, p => p.ProfileCode == "ACT-SEC");
        Assert.DoesNotContain(result, p => p.ProfileCode == "DEL-SEC");
    }

    [Fact]
    public async Task GetProfileByIdQuery_WhenFound_ShouldReturnProfileWithTolerances()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var profile = new Domain.Entities.Core.ProfileMaster
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-BY-ID",
            ProfileName = "Profile By ID",
            AlloyId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.ProfileMaster.Add(profile);
        await context.SaveChangesAsync();

        var dim = new ProfileDimension
        {
            ProfileId = profile.Id,
            DimensionCode = "FLANGE",
            DimensionName = "Flange Width",
            NominalValue = 30m,
            InspectionOrder = 1,
            IsActive = true,
            IsDelete = false
        };
        context.ProfileDimension.Add(dim);
        await context.SaveChangesAsync();

        var tol = new ProfileTolerance
        {
            ProfileDimensionId = dim.Id,
            LowerTolerance = -0.2m,
            UpperTolerance = 0.2m,
            ToleranceStandard = "EN 755",
            IsActive = true,
            IsDelete = false
        };
        context.ProfileTolerance.Add(tol);
        await context.SaveChangesAsync();

        var handler = new GetProfileByIdQueryHandler(context);
        var result = await handler.Handle(new GetProfileByIdQuery(profile.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(profile.Id, result.Id);
        Assert.Single(result.Dimensions);
        Assert.NotNull(result.Dimensions[0].Tolerance);
        Assert.Equal(-0.2m, result.Dimensions[0].Tolerance!.LowerTolerance);
    }

    [Fact]
    public async Task GetProfileByIdQuery_WhenNotFoundOrDeleted_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var deletedProfile = new Domain.Entities.Core.ProfileMaster
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "DEL-SEC-Q",
            ProfileName = "Deleted",
            AlloyId = 1,
            IsActive = true,
            IsDelete = true
        };
        context.ProfileMaster.Add(deletedProfile);
        await context.SaveChangesAsync();

        var handler = new GetProfileByIdQueryHandler(context);
        var resNotFound = await handler.Handle(new GetProfileByIdQuery(9999), CancellationToken.None);
        var resDeleted = await handler.Handle(new GetProfileByIdQuery(deletedProfile.Id), CancellationToken.None);

        Assert.Null(resNotFound);
        Assert.Null(resDeleted);
    }

    [Fact]
    public async Task GetProfileByIdQuery_WhenBranchIdMismatched_ShouldReturnNull()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var profile = new Domain.Entities.Core.ProfileMaster
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-COMP1",
            ProfileName = "Branch 1 Profile",
            AlloyId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.ProfileMaster.Add(profile);
        await context.SaveChangesAsync();

        var handler = new GetProfileByIdQueryHandler(context);
        var resMatch = await handler.Handle(new GetProfileByIdQuery(profile.Id, 1), CancellationToken.None);
        var resMismatch = await handler.Handle(new GetProfileByIdQuery(profile.Id, 2), CancellationToken.None);

        Assert.NotNull(resMatch);
        Assert.Null(resMismatch);
    }
}
