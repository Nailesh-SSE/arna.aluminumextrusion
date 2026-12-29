using Arna.Aluminium.Extrusion.Application.Core.FinishMaster.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using TreatmentMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.TreatmentMaster;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;

namespace Arna.Aluminium.Extrusion.Test.Core.FinishMaster.Commands;

public class FinishMasterCommandTests
{
    private async Task SeedTreatmentAsync(Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context, int id = 1, int branchId = 1)
    {
        var treatment = new TreatmentMasterEntity
        {
            Id = id,
            BranchId = branchId,
            TreatmentCode = $"TRT-{id}",
            TreatmentName = $"Surface Treatment {id}",
            IsActive = true,
            IsDelete = false
        };
        context.TreatmentMaster.Add(treatment);
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task CreateFinish_WithMultipleSteps_ShouldPersistAtomically()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedTreatmentAsync(context, 1, 1);

        var handler = new CreateFinishMasterCommandHandler(context);
        var dto = new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-ANOD-15M",
            FinishName = "Silver Anodized 15 Micron",
            FinishCategory = "Anodized",
            Description = "Architectural grade anodizing",
            IsActive = true,
            CreatedBy = 1,
            TreatmentSteps = new List<CreateFinishTreatmentMappingDto>
            {
                new() { SequenceNo = 1, TreatmentMasterId = 1, StepDescription = "Alkaline Degreasing", IsActive = true },
                new() { SequenceNo = 2, TreatmentMasterId = 1, StepDescription = "Sulphuric Anodizing", IsActive = true }
            }
        };

        var result = await handler.Handle(new CreateFinishMasterCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.FinishMaster.FindAsync(result.Data);
        var steps = await context.FinishTreatmentMapping.Where(s => s.FinishMasterId == result.Data).ToListAsync();

        Assert.NotNull(saved);
        Assert.Equal("FIN-ANOD-15M", saved.FinishCode);
        Assert.Equal(2, steps.Count);
        Assert.Contains(steps, s => s.SequenceNo == 1 && s.StepDescription == "Alkaline Degreasing");
        Assert.Contains(steps, s => s.SequenceNo == 2 && s.StepDescription == "Sulphuric Anodizing");
    }

    [Fact]
    public async Task CreateFinish_WithoutSteps_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateFinishMasterCommandHandler(context);

        var dto = new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-MILL",
            FinishName = "Mill Finish",
            FinishCategory = "Mill Finish",
            IsActive = true
        };

        var result = await handler.Handle(new CreateFinishMasterCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var saved = await context.FinishMaster.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("FIN-MILL", saved.FinishCode);
    }

    [Fact]
    public async Task CreateFinish_WithPlantInDifferentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();

        context.Plant.Add(new PlantEntity
        {
            Id = 88,
            BranchId = 2,
            PlantCode = "PLT-C2",
            PlantName = "Branch 2 Plant",
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var handler = new CreateFinishMasterCommandHandler(context);
        var dto = new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 88,
            FinishCode = "FIN-CROSS-PLT",
            FinishName = "Cross Plant Finish",
            FinishCategory = "Other"
        };

        var result = await handler.Handle(new CreateFinishMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Selected plant does not belong to the selected branch", result.Message);
    }

    [Fact]
    public async Task CreateFinish_WithDuplicateCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateFinishMasterCommandHandler(context);

        await handler.Handle(new CreateFinishMasterCommand(new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-DUP",
            FinishName = "Finish 1",
            FinishCategory = "Powder Coated"
        }), CancellationToken.None);

        var result = await handler.Handle(new CreateFinishMasterCommand(new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-DUP",
            FinishName = "Duplicate Finish",
            FinishCategory = "Powder Coated"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task CreateFinish_WithDuplicateSequenceNumbers_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedTreatmentAsync(context, 1, 1);

        var handler = new CreateFinishMasterCommandHandler(context);
        var dto = new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-DUP-SEQ",
            FinishName = "Duplicate Sequence Finish",
            FinishCategory = "Powder Coated",
            TreatmentSteps = new List<CreateFinishTreatmentMappingDto>
            {
                new() { SequenceNo = 1, TreatmentMasterId = 1 },
                new() { SequenceNo = 1, TreatmentMasterId = 1 }
            }
        };

        var result = await handler.Handle(new CreateFinishMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Duplicate treatment sequence number", result.Message);
    }

    [Fact]
    public async Task CreateFinish_WithInvalidTreatment_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateFinishMasterCommandHandler(context);

        var dto = new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-INV-TRT",
            FinishName = "Invalid Treatment Finish",
            FinishCategory = "Anodized",
            TreatmentSteps = new List<CreateFinishTreatmentMappingDto>
            {
                new() { SequenceNo = 1, TreatmentMasterId = 9999 } // Invalid treatment
            }
        };

        var result = await handler.Handle(new CreateFinishMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("surface treatments do not exist", result.Message);
    }

    [Fact]
    public async Task UpdateFinish_ShouldReconcileStepsCorrectly()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedTreatmentAsync(context, 1, 1);

        var createHandler = new CreateFinishMasterCommandHandler(context);
        var createRes = await createHandler.Handle(new CreateFinishMasterCommand(new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-RECON",
            FinishName = "Initial Finish",
            FinishCategory = "Mill Finish",
            TreatmentSteps = new List<CreateFinishTreatmentMappingDto>
            {
                new() { SequenceNo = 1, TreatmentMasterId = 1, StepDescription = "Step 1" }
            }
        }), CancellationToken.None);

        var initialSteps = await context.FinishTreatmentMapping.Where(s => s.FinishMasterId == createRes.Data).ToListAsync();
        Assert.Single(initialSteps);
        var step1Id = initialSteps[0].Id;

        var updateHandler = new UpdateFinishMasterCommandHandler(context);
        var updateDto = new UpdateFinishMasterDto
        {
            Id = createRes.Data,
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-RECON",
            FinishName = "Updated Finish Name",
            FinishCategory = "Mill Finish",
            IsActive = true,
            UpdatedBy = 1,
            TreatmentSteps = new List<UpdateFinishTreatmentMappingDto>
            {
                new() { Id = step1Id, SequenceNo = 1, TreatmentMasterId = 1, StepDescription = "Step 1 Updated" },
                new() { Id = 0, SequenceNo = 2, TreatmentMasterId = 1, StepDescription = "Step 2 Added" }
            }
        };

        var updateRes = await updateHandler.Handle(new UpdateFinishMasterCommand(updateDto), CancellationToken.None);

        Assert.True(updateRes.IsSuccess);
        var updatedSteps = await context.FinishTreatmentMapping.Where(s => s.FinishMasterId == createRes.Data && !s.IsDelete).ToListAsync();
        Assert.Equal(2, updatedSteps.Count);
        Assert.Equal("Step 1 Updated", updatedSteps.First(s => s.Id == step1Id).StepDescription);
    }

    [Fact]
    public async Task UpdateFinish_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var updateHandler = new UpdateFinishMasterCommandHandler(context);

        var result = await updateHandler.Handle(new UpdateFinishMasterCommand(new UpdateFinishMasterDto
        {
            Id = 9999,
            BranchId = 1,
            PlantId = 1,
            FinishCode = "NONE",
            FinishName = "None",
            FinishCategory = "Other"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Finish not found", result.Message);
    }

    [Fact]
    public async Task DeleteFinish_ShouldCascadeSoftDeleteSteps()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedTreatmentAsync(context, 1, 1);

        var createHandler = new CreateFinishMasterCommandHandler(context);
        var createRes = await createHandler.Handle(new CreateFinishMasterCommand(new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-DEL-TEST",
            FinishName = "Finish to delete",
            FinishCategory = "Other",
            TreatmentSteps = new List<CreateFinishTreatmentMappingDto>
            {
                new() { SequenceNo = 1, TreatmentMasterId = 1 }
            }
        }), CancellationToken.None);

        var deleteHandler = new DeleteFinishMasterCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteFinishMasterCommand(createRes.Data), CancellationToken.None);

        Assert.True(deleteRes.IsSuccess);

        var finish = await context.FinishMaster.FindAsync(createRes.Data);
        var steps = await context.FinishTreatmentMapping.Where(s => s.FinishMasterId == createRes.Data).ToListAsync();

        Assert.True(finish!.IsDelete);
        Assert.All(steps, s => Assert.True(s.IsDelete));
    }

    [Fact]
    public async Task DeleteFinish_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var deleteHandler = new DeleteFinishMasterCommandHandler(context);

        var result = await deleteHandler.Handle(new DeleteFinishMasterCommand(9999), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Finish not found", result.Message);
    }

    [Fact]
    public async Task CreateFinish_WithSequenceZeroOrNegative_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedTreatmentAsync(context, 10, 1);

        var handler = new CreateFinishMasterCommandHandler(context);
        var dto = new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-ZERO-SEQ",
            FinishName = "Zero Seq Finish",
            FinishCategory = "Anodized",
            TreatmentSteps = new List<CreateFinishTreatmentMappingDto>
            {
                new() { SequenceNo = 0, TreatmentMasterId = 10 }
            }
        };

        var result = await handler.Handle(new CreateFinishMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("must be greater than zero", result.Message);
    }

    [Fact]
    public async Task UpdateFinish_WithDuplicateCodeOfAnotherFinish_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateFinishMasterCommandHandler(context);

        var res1 = await createHandler.Handle(new CreateFinishMasterCommand(new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-CODE-1",
            FinishName = "Finish 1",
            FinishCategory = "Anodized"
        }), CancellationToken.None);

        var res2 = await createHandler.Handle(new CreateFinishMasterCommand(new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-CODE-2",
            FinishName = "Finish 2",
            FinishCategory = "Anodized"
        }), CancellationToken.None);

        var updateHandler = new UpdateFinishMasterCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateFinishMasterCommand(new UpdateFinishMasterDto
        {
            Id = res2.Data,
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-CODE-1", // Duplicate of finish 1
            FinishName = "Finish 2 Renamed",
            FinishCategory = "Anodized"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdateFinish_WithPlantInDifferentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateFinishMasterCommandHandler(context);

        var res = await createHandler.Handle(new CreateFinishMasterCommand(new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-ORIG",
            FinishName = "Original Finish",
            FinishCategory = "Anodized"
        }), CancellationToken.None);

        context.Plant.Add(new PlantEntity
        {
            Id = 95,
            BranchId = 2,
            PlantCode = "PLT-C2-FIN",
            PlantName = "Branch 2 Plant",
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var updateHandler = new UpdateFinishMasterCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateFinishMasterCommand(new UpdateFinishMasterDto
        {
            Id = res.Data,
            BranchId = 1,
            PlantId = 95, // Belongs to branch 2
            FinishCode = "FIN-ORIG",
            FinishName = "Original Finish",
            FinishCategory = "Anodized"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Selected plant does not belong to the selected branch", result.Message);
    }

    [Fact]
    public async Task UpdateFinish_WithDuplicateSequenceNumbers_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedTreatmentAsync(context, 11, 1);

        var createHandler = new CreateFinishMasterCommandHandler(context);
        var res = await createHandler.Handle(new CreateFinishMasterCommand(new CreateFinishMasterDto
        {
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-SEQ-TEST",
            FinishName = "Sequence Test Finish",
            FinishCategory = "Anodized"
        }), CancellationToken.None);

        var updateHandler = new UpdateFinishMasterCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateFinishMasterCommand(new UpdateFinishMasterDto
        {
            Id = res.Data,
            BranchId = 1,
            PlantId = 1,
            FinishCode = "FIN-SEQ-TEST",
            FinishName = "Sequence Test Finish",
            FinishCategory = "Anodized",
            TreatmentSteps = new List<UpdateFinishTreatmentMappingDto>
            {
                new() { SequenceNo = 1, TreatmentMasterId = 11 },
                new() { SequenceNo = 1, TreatmentMasterId = 11 }
            }
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Duplicate treatment sequence number", result.Message);
    }
}
