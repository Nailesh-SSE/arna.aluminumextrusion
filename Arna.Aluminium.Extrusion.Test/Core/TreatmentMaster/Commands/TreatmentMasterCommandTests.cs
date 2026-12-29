using Arna.Aluminium.Extrusion.Application.Core.TreatmentMaster.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.TreatmentMaster.Commands;

public class TreatmentMasterCommandTests
{
    [Fact]
    public async Task CreateTreatment_WithValidData_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateTreatmentMasterCommandHandler(context);

        var dto = new CreateTreatmentMasterDto
        {
            BranchId = 1,
            TreatmentCode = "TRT-ANOD-CLEAR",
            TreatmentName = "Natural Sulphuric Acid Clear Anodizing",
            Description = "15-micron clear anodized layer with hot water seal.",
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateTreatmentMasterCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.TreatmentMaster.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("TRT-ANOD-CLEAR", saved.TreatmentCode);
        Assert.Equal("Natural Sulphuric Acid Clear Anodizing", saved.TreatmentName);
        Assert.False(saved.IsDelete);
        Assert.True(saved.IsActive);
    }

    [Fact]
    public async Task CreateTreatment_WithNonExistentBranch_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateTreatmentMasterCommandHandler(context);

        var dto = new CreateTreatmentMasterDto
        {
            BranchId = 9999,
            TreatmentCode = "TRT-NO-COMP",
            TreatmentName = "No Comp Treatment"
        };

        var result = await handler.Handle(new CreateTreatmentMasterCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Selected branch does not exist", result.Message);
    }

    [Fact]
    public async Task CreateTreatment_WithDuplicateCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var handler = new CreateTreatmentMasterCommandHandler(context);

        await handler.Handle(new CreateTreatmentMasterCommand(new CreateTreatmentMasterDto
        {
            BranchId = 1,
            TreatmentCode = "TRT-ETCH",
            TreatmentName = "Caustic Etching"
        }), CancellationToken.None);

        var result = await handler.Handle(new CreateTreatmentMasterCommand(new CreateTreatmentMasterDto
        {
            BranchId = 1,
            TreatmentCode = "TRT-ETCH",
            TreatmentName = "Duplicate Etch"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdateTreatment_WithValidData_ShouldSucceed()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateTreatmentMasterCommandHandler(context);

        var createRes = await createHandler.Handle(new CreateTreatmentMasterCommand(new CreateTreatmentMasterDto
        {
            BranchId = 1,
            TreatmentCode = "TRT-SEAL",
            TreatmentName = "Hot Water Seal"
        }), CancellationToken.None);

        var updateHandler = new UpdateTreatmentMasterCommandHandler(context);
        var updateDto = new UpdateTreatmentMasterDto
        {
            Id = createRes.Data,
            BranchId = 1,
            TreatmentCode = "TRT-SEAL",
            TreatmentName = "Nickel Acetate Hot Water Seal",
            Description = "Enhanced corrosion protection sealing",
            IsActive = true,
            UpdatedBy = 1
        };

        var updateRes = await updateHandler.Handle(new UpdateTreatmentMasterCommand(updateDto), CancellationToken.None);

        Assert.True(updateRes.IsSuccess);
        var updated = await context.TreatmentMaster.FindAsync(createRes.Data);
        Assert.NotNull(updated);
        Assert.Equal("Nickel Acetate Hot Water Seal", updated.TreatmentName);
        Assert.Equal("Enhanced corrosion protection sealing", updated.Description);
    }

    [Fact]
    public async Task UpdateTreatment_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var updateHandler = new UpdateTreatmentMasterCommandHandler(context);

        var result = await updateHandler.Handle(new UpdateTreatmentMasterCommand(new UpdateTreatmentMasterDto
        {
            Id = 9999,
            BranchId = 1,
            TreatmentCode = "NONE",
            TreatmentName = "None"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Treatment not found", result.Message);
    }

    [Fact]
    public async Task UpdateTreatment_WithDuplicateCode_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateTreatmentMasterCommandHandler(context);

        await createHandler.Handle(new CreateTreatmentMasterCommand(new CreateTreatmentMasterDto
        {
            BranchId = 1,
            TreatmentCode = "TRT-1",
            TreatmentName = "Treatment 1"
        }), CancellationToken.None);

        var res2 = await createHandler.Handle(new CreateTreatmentMasterCommand(new CreateTreatmentMasterDto
        {
            BranchId = 1,
            TreatmentCode = "TRT-2",
            TreatmentName = "Treatment 2"
        }), CancellationToken.None);

        var updateHandler = new UpdateTreatmentMasterCommandHandler(context);
        var result = await updateHandler.Handle(new UpdateTreatmentMasterCommand(new UpdateTreatmentMasterDto
        {
            Id = res2.Data,
            BranchId = 1,
            TreatmentCode = "TRT-1", // Duplicate!
            TreatmentName = "Treatment 2 Renamed"
        }), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task DeleteTreatment_ReferencedByFinishSteps_ShouldBePrevented()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateTreatmentMasterCommandHandler(context);

        var res = await createHandler.Handle(new CreateTreatmentMasterCommand(new CreateTreatmentMasterDto
        {
            BranchId = 1,
            TreatmentCode = "TRT-POWDER",
            TreatmentName = "Powder Coating Pre-treatment"
        }), CancellationToken.None);

        context.FinishTreatmentMapping.Add(new FinishTreatmentMapping
        {
            FinishMasterId = 1,
            SequenceNo = 1,
            TreatmentMasterId = res.Data,
            IsActive = true,
            IsDelete = false
        });
        await context.SaveChangesAsync();

        var deleteHandler = new DeleteTreatmentMasterCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteTreatmentMasterCommand(res.Data), CancellationToken.None);

        Assert.False(deleteRes.IsSuccess);
        Assert.Contains("referencing it", deleteRes.Message);
    }

    [Fact]
    public async Task DeleteTreatment_WhenUnreferenced_ShouldSoftDeleteSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var createHandler = new CreateTreatmentMasterCommandHandler(context);

        var res = await createHandler.Handle(new CreateTreatmentMasterCommand(new CreateTreatmentMasterDto
        {
            BranchId = 1,
            TreatmentCode = "TRT-DEL",
            TreatmentName = "To Delete"
        }), CancellationToken.None);

        var deleteHandler = new DeleteTreatmentMasterCommandHandler(context);
        var deleteRes = await deleteHandler.Handle(new DeleteTreatmentMasterCommand(res.Data), CancellationToken.None);

        Assert.True(deleteRes.IsSuccess);
        var entity = await context.TreatmentMaster.FindAsync(res.Data);
        Assert.NotNull(entity);
        Assert.True(entity.IsDelete);
    }

    [Fact]
    public async Task DeleteTreatment_WhenNotFound_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var deleteHandler = new DeleteTreatmentMasterCommandHandler(context);

        var result = await deleteHandler.Handle(new DeleteTreatmentMasterCommand(9999), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Treatment not found", result.Message);
    }
}
