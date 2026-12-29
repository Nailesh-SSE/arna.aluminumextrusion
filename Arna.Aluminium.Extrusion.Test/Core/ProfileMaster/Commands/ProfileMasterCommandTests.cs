using Arna.Aluminium.Extrusion.Application.Core.ProfileMaster.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ItemMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ItemMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.ProfileMaster.Commands;

public class ProfileMasterCommandTests
{
    private async Task SeedPrerequisitesAsync(Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context, int itemId = 50, int alloyId = 10, int temperId = 5, int branchId = 1)
    {
        var item = new ItemMasterEntity
        {
            Id = itemId,
            BranchId = branchId,
            ItemCode = $"PR-{itemId}",
            ItemName = "Extrusion Profile Item",
            UomId = 1,
            ItemType = "PROFILE",
            IsActive = true,
            IsDelete = false
        };
        context.ItemMaster.Add(item);

        var alloy = new Domain.Entities.Core.Alloy
        {
            Id = alloyId,
            BranchId = branchId,
            AlloyCode = $"AL-{alloyId}",
            AlloyName = "Alloy 6063",
            IsActive = true,
            IsDelete = false
        };
        context.Alloy.Add(alloy);

        var temper = new Domain.Entities.Core.Temper
        {
            Id = temperId,
            BranchId = branchId,
            TemperCode = $"TP-{temperId}",
            TemperName = "T6 Temper",
            IsActive = true,
            IsDelete = false
        };
        context.Temper.Add(temper);
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task CreateProfile_WithDimensionsTolerancesAndPlants_ShouldPersistAtomically()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context, 50, 10, 5, 1);

        var handler = new CreateProfileMasterCommandHandler(context);
        var dto = new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 50,
            ProfileCode = "SEC-6063-GLAZ-01",
            ProfileName = "50mm Architectural Glazing Outer Frame",
            DrawingNumber = "DWG-2026-AR-1049",
            AlloyId = 10,
            TemperId = 5,
            NominalWeightPerMeterKg = 0.845m,
            StandardLengthMm = 6000m,
            IsActive = true,
            CreatedBy = 1,
            Dimensions = new List<CreateProfileDimensionDto>
            {
                new()
                {
                    DimensionCode = "WIDTH",
                    DimensionName = "Outer Width",
                    NominalValue = 50.0m,
                    UomId = 1,
                    InspectionOrder = 1,
                    IsCritical = true,
                    Tolerance = new CreateProfileToleranceDto
                    {
                        LowerTolerance = -0.15m,
                        UpperTolerance = 0.15m,
                        ToleranceStandard = "EN 755-9",
                        IsActive = true
                    }
                },
                new()
                {
                    DimensionCode = "WALL",
                    DimensionName = "Wall Thickness",
                    NominalValue = 1.4m,
                    UomId = 1,
                    InspectionOrder = 2,
                    IsCritical = true,
                    Tolerance = new CreateProfileToleranceDto
                    {
                        LowerTolerance = -0.10m,
                        UpperTolerance = 0.10m,
                        ToleranceStandard = "EN 755-9",
                        IsActive = true
                    }
                }
            },
            PlantMappings = new List<CreateProfilePlantMappingDto>
            {
                new() { PlantId = 1, IsActive = true },
                new() { PlantId = 2, IsActive = true }
            }
        };

        var result = await handler.Handle(new CreateProfileMasterCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var profile = await context.ProfileMaster.FindAsync(result.Data);
        var dimensions = await context.ProfileDimension.Where(d => d.ProfileId == result.Data).ToListAsync();
        var dimIds = dimensions.Select(d => d.Id).ToList();
        var tolerances = await context.ProfileTolerance.Where(t => dimIds.Contains(t.ProfileDimensionId)).ToListAsync();
        var plants = await context.ProfilePlantMapping.Where(pm => pm.ProfileId == result.Data).ToListAsync();

        Assert.NotNull(profile);
        Assert.Equal("SEC-6063-GLAZ-01", profile.ProfileCode);
        Assert.Equal(2, dimensions.Count);
        Assert.Equal(2, tolerances.Count);
        Assert.Equal(2, plants.Count);

        var widthDim = dimensions.First(d => d.DimensionCode == "WIDTH");
        var widthTol = tolerances.First(t => t.ProfileDimensionId == widthDim.Id);
        Assert.Equal(-0.15m, widthTol.LowerTolerance);
        Assert.Equal(0.15m, widthTol.UpperTolerance);
    }

    [Fact]
    public async Task CreateProfile_WithInvalidToleranceSigns_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context, 51, 11, 6, 1);

        var handler = new CreateProfileMasterCommandHandler(context);
        var dto = new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 51,
            ProfileCode = "SEC-INV-TOL",
            ProfileName = "Invalid Tolerance Profile",
            AlloyId = 11,
            Dimensions = new List<CreateProfileDimensionDto>
            {
                new()
                {
                    DimensionCode = "WIDTH",
                    DimensionName = "Width",
                    NominalValue = 20m,
                    InspectionOrder = 1,
                    UomId = 1,
                    Tolerance = new CreateProfileToleranceDto
                    {
                        LowerTolerance = 0.50m // Invalid! Must be <= 0
                    }
                }
            }
        };

        var result = await handler.Handle(new CreateProfileMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("must be less than or equal to 0", result.Message);
    }

    [Fact]
    public async Task CreateProfile_WithItemNotOfProfileType_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var nonProfileItem = new ItemMasterEntity
        {
            Id = 60,
            BranchId = 1,
            ItemCode = "RM-BILLET-ONLY",
            ItemName = "Billet Not Profile",
            UomId = 1,
            ItemType = "RAW_MATERIAL",
            IsActive = true,
            IsDelete = false
        };
        context.ItemMaster.Add(nonProfileItem);

        var alloy = new Domain.Entities.Core.Alloy
        {
            Id = 12,
            BranchId = 1,
            AlloyCode = "6063",
            AlloyName = "Alloy 6063",
            IsActive = true,
            IsDelete = false
        };
        context.Alloy.Add(alloy);
        await context.SaveChangesAsync();

        var handler = new CreateProfileMasterCommandHandler(context);
        var dto = new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 60, // NOT PROFILE item
            ProfileCode = "SEC-WRONG-ITEM",
            ProfileName = "Wrong Item Profile",
            AlloyId = 12
        };

        var result = await handler.Handle(new CreateProfileMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("ItemType = 'PROFILE'", result.Message);
    }

    [Fact]
    public async Task CreateProfile_WithDuplicateCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context, 52, 13, 7, 1);

        var handler = new CreateProfileMasterCommandHandler(context);
        var dto1 = new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 52,
            ProfileCode = "SEC-DUP",
            ProfileName = "Profile 1",
            AlloyId = 13
        };
        var res1 = await handler.Handle(new CreateProfileMasterCommand(dto1), CancellationToken.None);
        Assert.True(res1.IsSuccess);

        var dto2 = new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 52,
            ProfileCode = "SEC-DUP",
            ProfileName = "Duplicate Profile",
            AlloyId = 13
        };
        var res2 = await handler.Handle(new CreateProfileMasterCommand(dto2), CancellationToken.None);

        Assert.False(res2.IsSuccess);
        Assert.Contains("already exists", res2.Message);
    }

    [Fact]
    public async Task UpdateProfile_ShouldReconcileDimensionsAndPlantsCorrectly()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context, 53, 14, 8, 1);

        var createHandler = new CreateProfileMasterCommandHandler(context);
        var createRes = await createHandler.Handle(new CreateProfileMasterCommand(new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 53,
            ProfileCode = "SEC-RECON",
            ProfileName = "Initial Profile",
            AlloyId = 14,
            Dimensions = new List<CreateProfileDimensionDto>
            {
                new() { DimensionCode = "DIM1", DimensionName = "Dim 1", NominalValue = 10m, InspectionOrder = 1 }
            },
            PlantMappings = new List<CreateProfilePlantMappingDto>
            {
                new() { PlantId = 1, IsActive = true }
            }
        }), CancellationToken.None);

        var dims = await context.ProfileDimension.Where(d => d.ProfileId == createRes.Data).ToListAsync();
        Assert.Single(dims);
        var dim1Id = dims[0].Id;

        var updateHandler = new UpdateProfileMasterCommandHandler(context);
        var updateDto = new UpdateProfileMasterDto
        {
            Id = createRes.Data,
            BranchId = 1,
            ItemId = 53,
            ProfileCode = "SEC-RECON",
            ProfileName = "Updated Profile",
            AlloyId = 14,
            IsActive = true,
            UpdatedBy = 1,
            Dimensions = new List<UpdateProfileDimensionDto>
            {
                new() { Id = dim1Id, DimensionCode = "DIM1", DimensionName = "Dim 1 Updated", NominalValue = 12m, InspectionOrder = 1 },
                new() { Id = 0, DimensionCode = "DIM2", DimensionName = "Dim 2 Added", NominalValue = 25m, InspectionOrder = 2 }
            },
            PlantMappings = new List<UpdateProfilePlantMappingDto>
            {
                new() { PlantId = 1, IsActive = true },
                new() { PlantId = 2, IsActive = true }
            }
        };

        var updateRes = await updateHandler.Handle(new UpdateProfileMasterCommand(updateDto), CancellationToken.None);

        Assert.True(updateRes.IsSuccess);
        var updatedDims = await context.ProfileDimension.Where(d => d.ProfileId == createRes.Data && !d.IsDelete).ToListAsync();
        var updatedPlants = await context.ProfilePlantMapping.Where(pm => pm.ProfileId == createRes.Data && !pm.IsDelete).ToListAsync();

        Assert.Equal(2, updatedDims.Count);
        Assert.Equal(2, updatedPlants.Count);
    }

    [Fact]
    public async Task DeleteProfile_WithActiveDie_ShouldBePrevented()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        var profile = new Domain.Entities.Core.ProfileMaster
        {
            Id = 70,
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-WITH-DIE",
            ProfileName = "Profile With Active Tooling",
            AlloyId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.ProfileMaster.Add(profile);

        var die = new Domain.Entities.Core.DieMaster
        {
            Id = 80,
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-ACTIVE-01",
            DieName = "Active Die",
            ProfileId = 70,
            CavityCount = 1,
            StatusId = 5,
            IsActive = true,
            IsDelete = false
        };
        context.DieMaster.Add(die);
        await context.SaveChangesAsync();

        var deleteHandler = new DeleteProfileMasterCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteProfileMasterCommand(70), CancellationToken.None);

        Assert.False(deleteRes.IsSuccess);
        Assert.Contains("extrusion dies are referencing it", deleteRes.Message);
    }

    [Fact]
    public async Task DeleteProfile_WhenUnused_ShouldCascadeSoftDeleteSpecifications()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context, 54, 15, 9, 1);

        var createHandler = new CreateProfileMasterCommandHandler(context);
        var createRes = await createHandler.Handle(new CreateProfileMasterCommand(new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 54,
            ProfileCode = "SEC-CASC-DEL",
            ProfileName = "Profile to Cascade Delete",
            AlloyId = 15,
            Dimensions = new List<CreateProfileDimensionDto>
            {
                new()
                {
                    DimensionCode = "DIM-D",
                    DimensionName = "D",
                    NominalValue = 10m,
                    InspectionOrder = 1,
                    Tolerance = new CreateProfileToleranceDto { LowerTolerance = -0.1m, UpperTolerance = 0.1m }
                }
            },
            PlantMappings = new List<CreateProfilePlantMappingDto>
            {
                new() { PlantId = 1, IsActive = true }
            }
        }), CancellationToken.None);

        var deleteHandler = new DeleteProfileMasterCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteProfileMasterCommand(createRes.Data), CancellationToken.None);

        Assert.True(deleteRes.IsSuccess);

        var profile = await context.ProfileMaster.FindAsync(createRes.Data);
        var dims = await context.ProfileDimension.Where(d => d.ProfileId == createRes.Data).ToListAsync();
        var dimIds = dims.Select(d => d.Id).ToList();
        var tols = await context.ProfileTolerance.Where(t => dimIds.Contains(t.ProfileDimensionId)).ToListAsync();
        var plants = await context.ProfilePlantMapping.Where(pm => pm.ProfileId == createRes.Data).ToListAsync();

        Assert.True(profile!.IsDelete);
        Assert.All(dims, d => Assert.True(d.IsDelete));
        Assert.All(tols, t => Assert.True(t.IsDelete));
        Assert.All(plants, p => Assert.True(p.IsDelete));
    }

    [Fact]
    public async Task CreateProfile_WithStandardLengthZeroOrNegative_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context, 90, 20, 10, 1);

        var handler = new CreateProfileMasterCommandHandler(context);
        var dto = new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 90,
            ProfileCode = "SEC-ZERO-LEN",
            ProfileName = "Zero Length Section",
            AlloyId = 20,
            StandardLengthMm = 0m
        };

        var result = await handler.Handle(new CreateProfileMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Standard length must be greater than zero", result.Message);
    }

    [Fact]
    public async Task CreateProfile_WithNominalWeightNegative_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context, 91, 21, 11, 1);

        var handler = new CreateProfileMasterCommandHandler(context);
        var dto = new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 91,
            ProfileCode = "SEC-NEG-WT",
            ProfileName = "Negative Weight Section",
            AlloyId = 21,
            NominalWeightPerMeterKg = -0.5m
        };

        var result = await handler.Handle(new CreateProfileMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Nominal weight per meter cannot be negative", result.Message);
    }

    [Fact]
    public async Task CreateProfile_WithDuplicateDimensionCodes_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context, 92, 22, 12, 1);

        var handler = new CreateProfileMasterCommandHandler(context);
        var dto = new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 92,
            ProfileCode = "SEC-DUP-DIM",
            ProfileName = "Duplicate Dim Profile",
            AlloyId = 22,
            Dimensions = new List<CreateProfileDimensionDto>
            {
                new() { DimensionCode = "WIDTH", DimensionName = "Width 1", NominalValue = 20m, InspectionOrder = 1 },
                new() { DimensionCode = "WIDTH", DimensionName = "Width 2", NominalValue = 20m, InspectionOrder = 2 }
            }
        };

        var result = await handler.Handle(new CreateProfileMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Duplicate dimension code", result.Message);
    }

    [Fact]
    public async Task CreateProfile_WithDuplicatePlantMappings_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context, 93, 23, 13, 1);

        var handler = new CreateProfileMasterCommandHandler(context);
        var dto = new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 93,
            ProfileCode = "SEC-DUP-PLT",
            ProfileName = "Duplicate Plant Profile",
            AlloyId = 23,
            PlantMappings = new List<CreateProfilePlantMappingDto>
            {
                new() { PlantId = 1, IsActive = true },
                new() { PlantId = 1, IsActive = true }
            }
        };

        var result = await handler.Handle(new CreateProfileMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Duplicate plant mappings", result.Message);
    }

    [Fact]
    public async Task CreateProfile_WithPlantBelongingToDifferentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context, 94, 24, 14, 1);

        context.Plant.Add(new Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant
        {
            Id = 99,
            BranchId = 2,
            PlantCode = "PLT-C2-PROF",
            PlantName = "Branch 2 Plant",
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var handler = new CreateProfileMasterCommandHandler(context);
        var dto = new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 94,
            ProfileCode = "SEC-CROSS-PLT",
            ProfileName = "Cross Plant Profile",
            AlloyId = 24,
            PlantMappings = new List<CreateProfilePlantMappingDto>
            {
                new() { PlantId = 99, IsActive = true }
            }
        };

        var result = await handler.Handle(new CreateProfileMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("do not belong to the selected branch", result.Message);
    }

    [Fact]
    public async Task UpdateProfile_WithDuplicateCodeOfAnotherProfile_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context, 95, 25, 15, 1);

        var createHandler = new CreateProfileMasterCommandHandler(context);
        var res1 = await createHandler.Handle(new CreateProfileMasterCommand(new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 95,
            ProfileCode = "SEC-FIRST",
            ProfileName = "First Profile",
            AlloyId = 25
        }), CancellationToken.None);

        var res2 = await createHandler.Handle(new CreateProfileMasterCommand(new CreateProfileMasterDto
        {
            BranchId = 1,
            ItemId = 95,
            ProfileCode = "SEC-SECOND",
            ProfileName = "Second Profile",
            AlloyId = 25
        }), CancellationToken.None);

        var updateHandler = new UpdateProfileMasterCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateProfileMasterCommand(new UpdateProfileMasterDto
        {
            Id = res2.Data,
            BranchId = 1,
            ItemId = 95,
            ProfileCode = "SEC-FIRST", // Duplicate!
            ProfileName = "Second Renamed",
            AlloyId = 25
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdateProfile_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var updateHandler = new UpdateProfileMasterCommandHandler(context);

        var result = await updateHandler.Handle(new UpdateProfileMasterCommand(new UpdateProfileMasterDto
        {
            Id = 9999,
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "NONE",
            ProfileName = "None",
            AlloyId = 1
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Profile not found", result.Message);
    }
}
