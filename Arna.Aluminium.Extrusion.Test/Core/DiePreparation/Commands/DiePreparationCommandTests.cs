using Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;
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
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.DiePreparation.Commands;

public class DiePreparationCommandTests
{
    private async Task SeedPrerequisitesAsync(Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var die = new DieMasterEntity
        {
            Id = 70,
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-PREP-70",
            DieName = "Solid Profile Die 70",
            ProfileId = 1,
            CavityCount = 1,
            StatusId = 5,
            IsActive = true,
            IsDelete = false
        };
        context.DieMaster.Add(die);

        var status1 = new StatusMasterEntity
        {
            Id = 103,
            BranchId = 1,
            StatusGroup = "DIE_PREPARATION",
            StatusCode = "PENDING",
            StatusName = "Pending",
            IsActive = true,
            IsDelete = false
        };
        var status2 = new StatusMasterEntity
        {
            Id = 104,
            BranchId = 1,
            StatusGroup = "DIE_PREPARATION",
            StatusCode = "IN_PROGRESS",
            StatusName = "In Progress",
            IsActive = true,
            IsDelete = false
        };
        var status3 = new StatusMasterEntity
        {
            Id = 105,
            BranchId = 1,
            StatusGroup = "DIE_PREPARATION",
            StatusCode = "TRIAL_READY",
            StatusName = "Trial Ready",
            IsActive = true,
            IsDelete = false
        };
        var statusTrialPending = new StatusMasterEntity
        {
            Id = 106,
            BranchId = 1,
            StatusGroup = "DIE_TRIAL",
            StatusCode = "PENDING",
            StatusName = "Pending Trial",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.AddRange(status1, status2, status3, statusTrialPending);

        var bp = new Arna.Aluminium.Extrusion.Domain.Entities.Core.DieBluePrints
        {
            Id = 10,
            DevelopmentNo = "DEV-2026-TEST",
            BranchId = 1,
            PlantId = 1,
            ProfileId = 1,
            DieId = 70,
            TechnicalFeasibilityReviewId = 55,
            DevelopmentType = "NEW_DEVELOPMENT",
            RequestedByUserId = 1,
            StatusId = 104,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DieBluePrints.Add(bp);

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task CreateDiePreparation_WithValidData_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context);

        var handler = new CreateDiePreparationCommandHandler(context);
        var dto = new CreateDiePreparationDto
        {
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            PreparationNo = "PREP-2026-0001",
            PreparedByUserId = 1,
            WorkDescription = "Wire EDM machining and hand polishing of bearing surfaces.",
            StartDate = DateTime.UtcNow,
            PreparationType = "NEW_MANUFACTURE",
            ProofReference = "PROOF-DWG-001",
            StatusId = 103,
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateDiePreparationCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.DiePreparation.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("PREP-2026-0001", saved.PreparationNo);
        Assert.Equal(70, saved.DieId);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateDiePreparation_WithDuplicatePreparationNo_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context);

        var existing = new DiePreparationEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            PreparationNo = "PREP-DUP-01",
            PreparedByUserId = 1,
            WorkDescription = "Initial nitriding treatment",
            StartDate = DateTime.UtcNow,
            PreparationType = "REPAIR",
            StatusId = 103,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DiePreparation.Add(existing);
        await context.SaveChangesAsync();

        var handler = new CreateDiePreparationCommandHandler(context);
        var dto = new CreateDiePreparationDto
        {
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            PreparationNo = "PREP-DUP-01",
            PreparedByUserId = 1,
            WorkDescription = "Duplicate test description",
            StartDate = DateTime.UtcNow,
            PreparationType = "REPAIR",
            StatusId = 103
        };

        var result = await handler.Handle(new CreateDiePreparationCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdateDiePreparation_WithValidData_ShouldUpdateSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context);

        var entity = new DiePreparationEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            PreparationNo = "PREP-UP-01",
            PreparedByUserId = 1,
            WorkDescription = "Initial milling",
            StartDate = DateTime.UtcNow,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = 103,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DiePreparation.Add(entity);
        await context.SaveChangesAsync();

        var handler = new UpdateDiePreparationCommandHandler(context);
        var updateDto = new UpdateDiePreparationDto
        {
            Id = entity.Id,
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            PreparationNo = "PREP-UP-01",
            PreparedByUserId = 1,
            WorkDescription = "Completed polishing and dimensional inspection",
            StartDate = entity.StartDate,
            EndDate = DateTime.UtcNow,
            PreparationType = "MODIFICATION",
            StatusId = 104
        };

        var result = await handler.Handle(new UpdateDiePreparationCommand(updateDto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var updated = await context.DiePreparation.FindAsync(entity.Id);
        Assert.NotNull(updated);
        Assert.Equal("Completed polishing and dimensional inspection", updated.WorkDescription);
        Assert.NotNull(updated.EndDate);
    }

    [Fact]
    public async Task DeleteDiePreparation_ShouldSoftDelete()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context);

        var entity = new DiePreparationEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            PreparationNo = "PREP-DEL-01",
            PreparedByUserId = 1,
            WorkDescription = "To be deleted",
            StartDate = DateTime.UtcNow,
            PreparationType = "CLEANING",
            StatusId = 103,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DiePreparation.Add(entity);
        await context.SaveChangesAsync();

        var handler = new DeleteDiePreparationCommandHandler(context);
        var result = await handler.Handle(new DeleteDiePreparationCommand(entity.Id, 1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var deleted = await context.DiePreparation.FindAsync(entity.Id);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDelete);
    }

    [Fact]
    public async Task UpdateDiePreparation_WhenStatusBecomesTrialReady_ShouldAutoCreateDieTrialQueue()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context);

        var entity = new DiePreparationEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            PreparationNo = "PREP-TRL-01",
            PreparedByUserId = 1,
            WorkDescription = "Toolroom heating in progress",
            StartDate = DateTime.UtcNow,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = 104, // IN_PROGRESS
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DiePreparation.Add(entity);
        await context.SaveChangesAsync();

        var handler = new UpdateDiePreparationCommandHandler(context);
        var updateDto = new UpdateDiePreparationDto
        {
            Id = entity.Id,
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            PreparationNo = "PREP-TRL-01",
            PreparedByUserId = 1,
            WorkDescription = "Toolroom heating completed, ready for press test run",
            StartDate = entity.StartDate,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = 105, // TRIAL_READY
            HasReadyForTrial = true
        };

        var result = await handler.Handle(new UpdateDiePreparationCommand(updateDto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var trials = await context.DieTrial.Where(t => t.DiePreparationId == entity.Id && !t.IsDelete).ToListAsync();
        Assert.Single(trials);
        var trial = trials.First();
        Assert.StartsWith("TRL-", trial.TrialNo);
        Assert.Equal(70, trial.DieId);
        Assert.Equal(55, trial.TechnicalFeasibilityReviewId);
        Assert.Equal(106, trial.ResultStatusId); // PENDING
        Assert.False(trial.CorrectionRequired);
    }

    [Fact]
    public async Task CreateDiePreparation_WhenInitialStatusIsTrialReady_ShouldAutoCreateDieTrialQueue()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context);

        var handler = new CreateDiePreparationCommandHandler(context);
        var dto = new CreateDiePreparationDto
        {
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            PreparationNo = "PREP-DIRECT-TRL-01",
            PreparedByUserId = 1,
            WorkDescription = "Rapid preparation directly trial ready",
            StartDate = DateTime.UtcNow,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = 105, // TRIAL_READY
            HasReadyForTrial = true,
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateDiePreparationCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var trials = await context.DieTrial.Where(t => t.DiePreparationId == result.Data && !t.IsDelete).ToListAsync();
        Assert.Single(trials);
        var trial = trials.First();
        Assert.StartsWith("TRL-", trial.TrialNo);
        Assert.Equal(70, trial.DieId);
        Assert.Equal(55, trial.TechnicalFeasibilityReviewId);
    }

    [Fact]
    public async Task UpdateDiePreparation_WhenTrialAlreadyExists_ShouldNotDuplicateDieTrial()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context);

        var entity = new DiePreparationEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            PreparationNo = "PREP-NODUP-01",
            PreparedByUserId = 1,
            WorkDescription = "Ready for trial",
            StartDate = DateTime.UtcNow,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = 105, // TRIAL_READY
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DiePreparation.Add(entity);

        var existingTrial = new Arna.Aluminium.Extrusion.Domain.Entities.Core.DieTrial
        {
            TrialNo = "TRL-2026-EXISTING",
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            DiePreparationId = entity.Id,
            TechnicalFeasibilityReviewId = 55,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = 106,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DieTrial.Add(existingTrial);
        await context.SaveChangesAsync();

        var handler = new UpdateDiePreparationCommandHandler(context);
        var updateDto = new UpdateDiePreparationDto
        {
            Id = entity.Id,
            BranchId = 1,
            PlantId = 1,
            DieId = 70,
            PreparationNo = "PREP-NODUP-01",
            PreparedByUserId = 1,
            WorkDescription = "Updated description while still TRIAL_READY",
            StartDate = entity.StartDate,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = 105,
            HasReadyForTrial = true
        };

        var result = await handler.Handle(new UpdateDiePreparationCommand(updateDto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var trials = await context.DieTrial.Where(t => t.DiePreparationId == entity.Id && !t.IsDelete).ToListAsync();
        Assert.Single(trials); // Still exactly 1 trial
        Assert.Equal("TRL-2026-EXISTING", trials.First().TrialNo);
        Assert.Equal(106, trials.Single().ResultStatusId);
        Assert.Null(trials.Single().Remarks);
    }
}
