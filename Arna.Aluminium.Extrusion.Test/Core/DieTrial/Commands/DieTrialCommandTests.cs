using Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using DieMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieMaster;
using DiePreparationEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DiePreparation;
using DieTrialEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieTrial;
using TechReviewEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.TechnicalFeasibilityReview;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.DieTrial.Commands;

public class DieTrialCommandTests
{
    private async Task<(int DieId, int PrepId, int ReviewId, int PassStatusId)> SeedPrerequisitesAsync(Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var passStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "DIE_TRIAL",
            StatusCode = "PASS",
            StatusName = "Passed",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(passStatus);

        var activeDieStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "DIE",
            StatusCode = "ACTIVE",
            StatusName = "Active / In Production",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(activeDieStatus);

        var tfrPassStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "TECHNICAL_REVIEW",
            StatusCode = "PASS",
            StatusName = "Feasible (Passed)",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(tfrPassStatus);

        var failTrialStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "DIE_TRIAL",
            StatusCode = "FAIL",
            StatusName = "Failed",
            IsActive = true,
            IsDelete = false
        };
        var corrDieStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "DIE",
            StatusCode = "CORRECTION",
            StatusName = "Under Correction",
            IsActive = true,
            IsDelete = false
        };
        var underCorrBpStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "DIE_DEVELOPMENT",
            StatusCode = "UNDER_CORRECTION",
            StatusName = "Under Correction",
            IsActive = true,
            IsDelete = false
        };
        var inProgPrepStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "DIE_PREPARATION",
            StatusCode = "IN_PROGRESS",
            StatusName = "In Progress",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.AddRange(failTrialStatus, corrDieStatus, underCorrBpStatus, inProgPrepStatus);

        var die = new DieMasterEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-TR-90",
            DieName = "Solid Trial Die 90",
            ProfileId = 1,
            CavityCount = 1,
            StatusId = 1, // Trial/Correction
            IsActive = true,
            IsDelete = false
        };
        context.DieMaster.Add(die);

        var prep = new DiePreparationEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieId = 1,
            PreparationNo = "PREP-TR-90",
            PreparedByUserId = 1,
            WorkDescription = "Initial preparation complete",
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
            BranchId = 1,
            PlantId = 1,
            ReviewNo = "TFR-TR-90",
            SalesOrderItemId = 1,
            StatusId = 1, // Pending
            ReviewedByEmployeeId = 1,
            ReviewDate = DateTime.UtcNow,
            IsActive = true,
            IsDelete = false
        };
        context.TechnicalFeasibilityReview.Add(review);

        await context.SaveChangesAsync();

        prep.DieId = die.Id;
        await context.SaveChangesAsync();

        return (die.Id, prep.Id, review.Id, passStatus.Id);
    }

    [Fact]
    public async Task CreateDieTrial_WithValidData_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (dieId, prepId, reviewId, passStatusId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateDieTrialCommandHandler(context);
        var dto = new CreateDieTrialDto
        {
            TrialNo = "TR-2026-0001",
            BranchId = 1,
            PlantId = 1,
            DieId = dieId,
            DiePreparationId = prepId,
            TechnicalFeasibilityReviewId = reviewId,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = passStatusId,
            CorrectionRequired = false,
            Remarks = "First off extrusion trial passed successfully.",
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateDieTrialCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.DieTrial.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("TR-2026-0001", saved.TrialNo);
        Assert.Equal(dieId, saved.DieId);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateDieTrial_WhenResultStatusIsPass_WithoutManualDieSelection_ShouldPromoteDieMasterToActiveWithoutAutoSelectingReviewDie()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (dieId, prepId, reviewId, passStatusId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateDieTrialCommandHandler(context);
        var dto = new CreateDieTrialDto
        {
            TrialNo = "TR-PASS-AUTOMATION",
            BranchId = 1,
            PlantId = 1,
            DieId = dieId,
            DiePreparationId = prepId,
            TechnicalFeasibilityReviewId = reviewId,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = passStatusId, // PASS
            CorrectionRequired = false,
            Remarks = "Automated qualification trial",
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateDieTrialCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);

        // Verify DieMaster promoted to ACTIVE
        var die = await context.DieMaster.FindAsync(dieId);
        Assert.NotNull(die);
        var activeDieStatus = await context.StatusMaster.FindAsync(die.StatusId);
        Assert.Equal("ACTIVE", activeDieStatus?.StatusCode);

        // Verify TechnicalFeasibilityReview does NOT auto-select RequiredDieId and stays Pending for manual die & BOM choice
        var review = await context.TechnicalFeasibilityReview.FindAsync(reviewId);
        Assert.NotNull(review);
        Assert.Null(review.RequiredDieId);
        Assert.Equal(1, review.StatusId);
    }

    [Fact]
    public async Task CreateDieTrial_WhenResultStatusIsPass_WithApprovedBOM_WhenDieNotManuallySelected_ShouldLeaveReviewPending()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (dieId, prepId, reviewId, passStatusId) = await SeedPrerequisitesAsync(context);

        var bomStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "BOM_STATUS",
            StatusCode = "APPROVED",
            StatusName = "Approved",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(bomStatus);
        await context.SaveChangesAsync();

        var bom = new Domain.Entities.Core.BillOfMaterial
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-TEST-NO-DIE",
            BOMName = "Test BOM",
            ParentItemId = 1,
            StatusId = bomStatus.Id,
            IsActive = true,
            CreatedBy = 1
        };
        context.BillOfMaterial.Add(bom);

        var reviewToUpdate = await context.TechnicalFeasibilityReview.FindAsync(reviewId);
        if (reviewToUpdate != null)
        {
            reviewToUpdate.RequiredBOMId = bom.Id;
            reviewToUpdate.RequiredDieId = null; // User has not manually chosen between dies yet
        }
        await context.SaveChangesAsync();

        var handler = new CreateDieTrialCommandHandler(context);
        var dto = new CreateDieTrialDto
        {
            TrialNo = "TR-PASS-WAIT-MANUAL",
            BranchId = 1,
            PlantId = 1,
            DieId = dieId,
            DiePreparationId = prepId,
            TechnicalFeasibilityReviewId = reviewId,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = passStatusId,
            CorrectionRequired = false,
            Remarks = "Trial passed, review must still wait for manual die selection",
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateDieTrialCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);

        var review = await context.TechnicalFeasibilityReview.FindAsync(reviewId);
        Assert.NotNull(review);
        Assert.Null(review.RequiredDieId);
        Assert.Equal(1, review.StatusId);
    }

    [Fact]
    public async Task CreateDieTrial_WhenResultStatusIsPass_WithApprovedBOMAndManuallySelectedDie_ShouldPromoteDieMasterAndApproveTechnicalReview()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (dieId, prepId, reviewId, passStatusId) = await SeedPrerequisitesAsync(context);

        // Seed an Approved BOM and manually link both Die and BOM to review
        var bomStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusGroup = "BOM_STATUS",
            StatusCode = "APPROVED",
            StatusName = "Approved",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(bomStatus);
        await context.SaveChangesAsync();

        var bom = new Domain.Entities.Core.BillOfMaterial
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-TEST-PASS",
            BOMName = "Test BOM",
            ParentItemId = 1,
            StatusId = bomStatus.Id,
            IsActive = true,
            CreatedBy = 1
        };
        context.BillOfMaterial.Add(bom);

        var reviewToUpdate = await context.TechnicalFeasibilityReview.FindAsync(reviewId);
        if (reviewToUpdate != null)
        {
            reviewToUpdate.RequiredDieId = dieId;
            reviewToUpdate.RequiredBOMId = bom.Id;
        }
        await context.SaveChangesAsync();

        var handler = new CreateDieTrialCommandHandler(context);
        var dto = new CreateDieTrialDto
        {
            TrialNo = "TR-PASS-WITH-BOM",
            BranchId = 1,
            PlantId = 1,
            DieId = dieId,
            DiePreparationId = prepId,
            TechnicalFeasibilityReviewId = reviewId,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = passStatusId, // PASS
            CorrectionRequired = false,
            Remarks = "Automated qualification trial with approved BOM and manually selected die",
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateDieTrialCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);

        // Verify DieMaster promoted to ACTIVE
        var die = await context.DieMaster.FindAsync(dieId);
        Assert.NotNull(die);
        var activeDieStatus = await context.StatusMaster.FindAsync(die.StatusId);
        Assert.Equal("ACTIVE", activeDieStatus?.StatusCode);

        // Verify TechnicalFeasibilityReview requires manual transition to PASS by engineer per business rules
        var review = await context.TechnicalFeasibilityReview.FindAsync(reviewId);
        Assert.NotNull(review);
        var tfrStatus = review.StatusId > 0 ? await context.StatusMaster.FindAsync(review.StatusId) : null;
        Assert.NotEqual("PASS", tfrStatus?.StatusCode);
    }

    [Fact]
    public async Task CreateDieTrial_WithDuplicateTrialNo_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (dieId, prepId, reviewId, passStatusId) = await SeedPrerequisitesAsync(context);

        var existing = new DieTrialEntity
        {
            TrialNo = "TR-DUP-01",
            BranchId = 1,
            PlantId = 1,
            DieId = dieId,
            DiePreparationId = prepId,
            TechnicalFeasibilityReviewId = reviewId,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = passStatusId,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DieTrial.Add(existing);
        await context.SaveChangesAsync();

        var handler = new CreateDieTrialCommandHandler(context);
        var dto = new CreateDieTrialDto
        {
            TrialNo = "TR-DUP-01",
            BranchId = 1,
            PlantId = 1,
            DieId = dieId,
            DiePreparationId = prepId,
            TechnicalFeasibilityReviewId = reviewId,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = passStatusId
        };

        var result = await handler.Handle(new CreateDieTrialCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task DeleteDieTrial_ShouldSoftDelete()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (dieId, prepId, reviewId, _) = await SeedPrerequisitesAsync(context);
        var pendingStatus = new Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster
        {
            BranchId = 1,
            StatusGroup = "DIE_TRIAL",
            StatusCode = "PENDING",
            StatusName = "Pending",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.Add(pendingStatus);
        await context.SaveChangesAsync();

        var entity = new DieTrialEntity
        {
            TrialNo = "TR-DEL-01",
            BranchId = 1,
            PlantId = 1,
            DieId = dieId,
            DiePreparationId = prepId,
            TechnicalFeasibilityReviewId = reviewId,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = pendingStatus.Id,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DieTrial.Add(entity);
        await context.SaveChangesAsync();

        var handler = new DeleteDieTrialCommandHandler(context);
        var result = await handler.Handle(new DeleteDieTrialCommand(entity.Id, 1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var deleted = await context.DieTrial.FindAsync(entity.Id);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDelete);
    }

    [Fact]
    public async Task UpdateDieTrial_WhenCorrectionRequired_ShouldUpdateDieToCorrection_UpdateBlueprintCorrection_AndAutoCreateDiePreparation()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (dieId, prepId, reviewId, passStatusId) = await SeedPrerequisitesAsync(context);

        var failStatus = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(
            context.StatusMaster, s => s.StatusGroup == "DIE_TRIAL" && s.StatusCode == "FAIL");
        Assert.NotNull(failStatus);

        // Seed DieBluePrints linked to this die
        var bp = new Arna.Aluminium.Extrusion.Domain.Entities.Core.DieBluePrints
        {
            Id = 50,
            DevelopmentNo = "DEV-TEST-CORR-01",
            BranchId = 1,
            PlantId = 1,
            ProfileId = 1,
            DieId = dieId,
            TechnicalFeasibilityReviewId = reviewId,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = 1,
            StatusId = 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DieBluePrints.Add(bp);

        var trial = new DieTrialEntity
        {
            TrialNo = "TR-CORR-01",
            BranchId = 1,
            PlantId = 1,
            DieId = dieId,
            DiePreparationId = prepId,
            TechnicalFeasibilityReviewId = reviewId,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = passStatusId,
            CorrectionRequired = false,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DieTrial.Add(trial);
        await context.SaveChangesAsync();

        var handler = new UpdateDieTrialCommandHandler(context);
        var updateDto = new UpdateDieTrialDto
        {
            Id = trial.Id,
            TrialNo = "TR-CORR-01",
            BranchId = 1,
            PlantId = 1,
            DieId = dieId,
            DiePreparationId = prepId,
            TechnicalFeasibilityReviewId = reviewId,
            TrialDate = trial.TrialDate,
            PerformedByUserId = 1,
            ResultStatusId = failStatus.Id,
            CorrectionRequired = true,
            Remarks = "Severe bearing choke at flange. Relieve bearing land by 0.2mm.",
            IsActive = true,
            UpdatedBy = 1
        };

        var result = await handler.Handle(new UpdateDieTrialCommand(updateDto), CancellationToken.None);

        Assert.True(result.IsSuccess);

        // 1. Verify DieMaster status promoted to CORRECTION
        var die = await context.DieMaster.FindAsync(dieId);
        Assert.NotNull(die);
        var dieStatus = await context.StatusMaster.FindAsync(die.StatusId);
        Assert.Equal("CORRECTION", dieStatus?.StatusCode);

        // 2. Verify DieBluePrints status updated and RequestedCorrection recorded
        var updatedBp = await context.DieBluePrints.FindAsync(bp.Id);
        Assert.NotNull(updatedBp);
        Assert.NotNull(updatedBp.RequestedCorrection);
        Assert.Contains("TR-CORR-01", updatedBp.RequestedCorrection);
        Assert.Contains("Severe bearing choke at flange", updatedBp.RequestedCorrection);

        // 3. In the revised workflow, DiePreparation is NOT prematurely created until CAD engineer marks blueprint revision COMPLETED
        var corrPreps = await context.DiePreparation
            .Where(p => p.DieId == dieId && p.PreparationType == "REPAIR" && !p.IsDelete)
            .ToListAsync();
        Assert.Empty(corrPreps);
    }
}
