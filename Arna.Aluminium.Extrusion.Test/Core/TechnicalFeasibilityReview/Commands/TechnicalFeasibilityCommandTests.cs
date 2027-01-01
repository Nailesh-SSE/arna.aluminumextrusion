using Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using CustomerEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Customer;
using SalesOrderEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.SalesOrder;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;
using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;
using DieMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieMaster;
using BillOfMaterialEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.BillOfMaterial;
using DieBluePrintsEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieBluePrints;
using TechReviewEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.TechnicalFeasibilityReview;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Arna.Aluminium.Extrusion.Test.Core.TechnicalFeasibilityReview.Commands;

public class TechnicalFeasibilityCommandTests
{
    private async Task<(int OrderItemId, int PassStatusId, int CondStatusId, int EmpId)> SeedPrerequisitesAsync(
        Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var cust = new CustomerEntity
        {
            BranchId = 1,
            BusinessName = "Feasibility Test Customer",
            ContactPersonName = "Contact",
            CustomerCode = "CUST-TF-01",
            CreatedBy = 1
        };
        context.Customer.Add(cust);

        var so = new SalesOrderEntity
        {
            BranchId = 1,
            PlantId = 1,
            CustomerId = cust.Id,
            ShipToAddressId = 1,
            OrderNo = "SO-FEAS-01",
            OrderDate = DateTime.Today,
            StatusId = 1,
            CreatedBy = 1
        };
        context.SalesOrder.Add(so);
        await context.SaveChangesAsync();

        var item = new SalesOrderItem
        {
            SalesOrderId = so.Id,
            LineNo = 1,
            ItemId = 1,
            OrderQuantity = 1000m,
            UomId = 1,
            StatusId = 1,
            CreatedBy = 1
        };
        context.SalesOrderItem.Add(item);

        var passStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusCode = "TR_PASS",
            StatusName = "Approved / Pass",
            StatusGroup = "TECHNICAL_REVIEW",
            IsActive = true,
            CreatedBy = 1
        };
        var condStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusCode = "TR_CONDITIONAL",
            StatusName = "Conditional Pass",
            StatusGroup = "TECHNICAL_REVIEW",
            IsActive = true,
            CreatedBy = 1
        };
        var dieActiveStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusCode = "ACTIVE",
            StatusName = "Active",
            StatusGroup = "DIE",
            IsActive = true,
            CreatedBy = 1
        };
        var bomApprovedStatus = new StatusMasterEntity
        {
            BranchId = 1,
            StatusCode = "APPROVED",
            StatusName = "Approved",
            StatusGroup = "BOM_STATUS",
            IsActive = true,
            CreatedBy = 1
        };
        context.StatusMaster.AddRange(passStatus, condStatus, dieActiveStatus, bomApprovedStatus,
            new StatusMasterEntity { BranchId = 1, StatusGroup = "PRODUCTION_ORDER", StatusCode = "PENDING", StatusName = "Pending", IsActive = true });
        await context.SaveChangesAsync();

        var profile = new ProfileMasterEntity
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "PR-TEST-01",
            ProfileName = "Test Profile 01",
            AlloyId = 1,
            IsActive = true,
            CreatedBy = 1
        };
        context.ProfileMaster.Add(profile);
        await context.SaveChangesAsync();

        item.ProfileId = profile.Id;
        context.SalesOrderItem.Update(item);

        var die = new DieMasterEntity
        {
            BranchId = 1,
            PlantId = 1,
            ProfileId = profile.Id,
            DieCode = "DIE-TEST-01",
            DieName = "Test Extrusion Die",
            StatusId = dieActiveStatus.Id,
            IsActive = true,
            CreatedBy = 1
        };
        context.DieMaster.Add(die);

        var bom = new BillOfMaterialEntity
        {
            BranchId = 1,
            PlantId = 1,
            ProfileId = profile.Id,
            BOMCode = "BOM-TEST-01",
            BOMName = "Test BOM Recipe",
            StatusId = bomApprovedStatus.Id,
            IsActive = true,
            CreatedBy = 1
        };
        context.BillOfMaterial.Add(bom);

        var reviewer = new Users
        {
            BranchId = 1,
            UserName = "suresh_tr",
            FirstName = "Suresh",
            LastName = "Mehta",
            EmailId = "suresh_tr@arnaextrusion.com",
            Password = "pass",
            UserTypeId = 1,
            UserType = "User",
            IsGlobal = false,
            IsLoginAllowed = true,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.Users.Add(reviewer);
        await context.SaveChangesAsync();

        return (item.Id, passStatus.Id, condStatus.Id, reviewer.Id);
    }

    [Fact]
    public async Task CreateTechnicalReview_WhenPassing_WithAllRequiredTooling_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (orderItemId, passStatusId, _, empId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateTechnicalFeasibilityReviewCommandHandler(context);
        var dto = new CreateTechnicalFeasibilityReviewDto
        {
            BranchId = 1,
            PlantId = 1,
            SalesOrderItemId = orderItemId,
            ReviewNo = "TR-2026-PASS-01",
            ReviewedByEmployeeId = empId,
            ReviewDate = DateTime.Today,
            StatusId = passStatusId,
            ConfirmedProfileId = 1,
            RequiredAlloyId = 1,
            RequiredTemperId = 1,
            RequiredDieId = 1,
            RequiredBOMId = 1,
            RequiredProcessRouteId = 1,
            TechnicalReport = "Standard 6063-T6 section qualified for production on Press 1."
        };

        var result = await handler.Handle(new CreateTechnicalFeasibilityReviewCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.TechnicalFeasibilityReview.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("TR-2026-PASS-01", saved.ReviewNo);
        Assert.Equal(passStatusId, saved.StatusId);
    }

    [Theory]
    [InlineData("review")]
    [InlineData("die")]
    [InlineData("bom")]
    [InlineData("production status")]
    public async Task InactiveApprovalDependency_BlocksSignOffAndProduction(string inactive)
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (item, pass, _, employee) = await SeedPrerequisitesAsync(context);
        if (inactive == "die") (await context.DieMaster.FindAsync(1))!.IsActive = false;
        if (inactive == "bom") (await context.BillOfMaterial.FindAsync(1))!.IsActive = false;
        if (inactive == "production status")
            foreach (var status in context.StatusMaster.Where(x => x.StatusGroup == "PRODUCTION_ORDER")) status.IsActive = false;
        await context.SaveChangesAsync();
        var dto = new CreateTechnicalFeasibilityReviewDto
        {
            BranchId = 1, PlantId = 1, SalesOrderItemId = item, ReviewNo = "TR-NEG",
            ReviewedByEmployeeId = employee, ReviewDate = DateTime.Today, StatusId = pass,
            ConfirmedProfileId = 1, RequiredAlloyId = 1, RequiredTemperId = 1, RequiredDieId = 1,
            RequiredBOMId = 1, RequiredProcessRouteId = 1, IsActive = inactive != "review"
        };
        var result = await new CreateTechnicalFeasibilityReviewCommandHandler(context)
            .Handle(new CreateTechnicalFeasibilityReviewCommand(dto), default);
        Assert.False(result.IsSuccess);
        Assert.Empty(context.ProductionOrder);
        Assert.Empty(context.TechnicalFeasibilityReview);
    }
    [Fact]
    public async Task CreateTechnicalReview_WhenPassingWithoutQualifiedDie_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (orderItemId, passStatusId, _, empId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateTechnicalFeasibilityReviewCommandHandler(context);
        var dto = new CreateTechnicalFeasibilityReviewDto
        {
            BranchId = 1,
            PlantId = 1,
            SalesOrderItemId = orderItemId,
            ReviewNo = "TR-2026-FAIL-DIE",
            ReviewedByEmployeeId = empId,
            ReviewDate = DateTime.Today,
            StatusId = passStatusId,
            RequiredAlloyId = 1,
            RequiredTemperId = 1,
            RequiredDieId = null, // Missing die!
            NewCustomDieRequired = false,
            RequiredProcessRouteId = 1
        };

        var result = await handler.Handle(new CreateTechnicalFeasibilityReviewCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("qualified die must be selected", result.Message);
    }

    [Fact]
    public async Task CreateTechnicalReview_WhenConditional_RequiresReportOrRemarks()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (orderItemId, _, condStatusId, empId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateTechnicalFeasibilityReviewCommandHandler(context);
        var dto = new CreateTechnicalFeasibilityReviewDto
        {
            BranchId = 1,
            PlantId = 1,
            SalesOrderItemId = orderItemId,
            ReviewNo = "TR-2026-COND-BLANK",
            ReviewedByEmployeeId = empId,
            ReviewDate = DateTime.Today,
            StatusId = condStatusId,
            Remarks = "",
            TechnicalReport = "" // Blank conditions!
        };

        var result = await handler.Handle(new CreateTechnicalFeasibilityReviewCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Conditions or follow-up actions must be clearly documented", result.Message);
    }

    [Fact]
    public async Task CreateTechnicalReview_WhenCustomProfile_WithoutCatalogProfileAndWithoutDie_ShouldFailPassApproval()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (orderItemId, passStatusId, _, empId) = await SeedPrerequisitesAsync(context);

        var handler = new CreateTechnicalFeasibilityReviewCommandHandler(context);
        var dto = new CreateTechnicalFeasibilityReviewDto
        {
            BranchId = 1,
            PlantId = 1,
            SalesOrderItemId = orderItemId,
            ReviewNo = "TR-2026-CUSTOM-PASS",
            ReviewedByEmployeeId = empId,
            ReviewDate = DateTime.Today,
            StatusId = passStatusId,
            ConfirmedProfileId = null, // No catalog profile! (Custom / Not Assigned)
            NewCustomProfileRequired = true,
            RequiredDieId = null, // No existing die
            NewCustomDieRequired = true,
            RequiredAlloyId = 1,
            RequiredTemperId = 1,
            RequiredProcessRouteId = 1,
            ReportDocumentPath = "DWG-ARCH-01.pdf",
            TechnicalReport = "Custom facade section feasible on 1800T press."
        };

        var result = await handler.Handle(new CreateTechnicalFeasibilityReviewCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Cannot give final PASS approval", result.Message);
    }

    [Fact]
    public async Task CreateTechnicalReview_WhenDieDoesNotMatchConfirmedProfile_ShouldFailPassApproval()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (orderItemId, passStatusId, _, empId) = await SeedPrerequisitesAsync(context);

        // Create a different profile
        var differentProfile = new ProfileMasterEntity
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "PR-OTHER-99",
            ProfileName = "Other Profile 99",
            IsActive = true,
            CreatedBy = 1
        };
        context.ProfileMaster.Add(differentProfile);
        await context.SaveChangesAsync();

        var handler = new CreateTechnicalFeasibilityReviewCommandHandler(context);
        var dto = new CreateTechnicalFeasibilityReviewDto
        {
            BranchId = 1,
            PlantId = 1,
            SalesOrderItemId = orderItemId,
            ReviewNo = "TR-2026-MISMATCH-DIE",
            ReviewedByEmployeeId = empId,
            ReviewDate = DateTime.Today,
            StatusId = passStatusId,
            ConfirmedProfileId = differentProfile.Id, // Mismatched! Die 1 has ProfileId = 1
            RequiredAlloyId = 1,
            RequiredTemperId = 1,
            RequiredDieId = 1,
            RequiredBOMId = 1,
            RequiredProcessRouteId = 1,
            TechnicalReport = "Trying to pass with wrong profile die."
        };

        var result = await handler.Handle(new CreateTechnicalFeasibilityReviewCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("does not match the confirmed profile section", result.Message);
    }

    private static async Task<(int PendingTfrStatusId, int ActiveDieStatusId, int TrialDieStatusId, int ApprovedBomStatusId)> SeedToolingWorkflowStatusesAsync(
        Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var pendingStatus = new StatusMasterEntity { BranchId = 1, StatusCode = "PENDING", StatusName = "Pending Evaluation", StatusGroup = "TECHNICAL_REVIEW", IsActive = true, CreatedBy = 1 };
        var activeDieStatus = new StatusMasterEntity { BranchId = 1, StatusCode = "ACTIVE", StatusName = "Active", StatusGroup = "DIE", IsActive = true, CreatedBy = 1 };
        var trialDieStatus = new StatusMasterEntity { BranchId = 1, StatusCode = "TRIAL", StatusName = "Trial / Testing", StatusGroup = "DIE", IsActive = true, CreatedBy = 1 };
        var bpStatus = new StatusMasterEntity { BranchId = 1, StatusCode = "IN_DESIGN", StatusName = "In Design", StatusGroup = "DIE_DEVELOPMENT", IsActive = true, CreatedBy = 1 };
        var approvedBomStatus = new StatusMasterEntity { BranchId = 1, StatusCode = "APPROVED", StatusName = "Approved", StatusGroup = "BOM_STATUS", IsActive = true, CreatedBy = 1 };
        context.StatusMaster.AddRange(pendingStatus, activeDieStatus, trialDieStatus, bpStatus, approvedBomStatus);
        await context.SaveChangesAsync();
        return (pendingStatus.Id, activeDieStatus.Id, trialDieStatus.Id, approvedBomStatus.Id);
    }

    [Fact]
    public async Task CreateTechnicalReview_WithNewCustomDieAndConfirmedProfile_ShouldCommissionTrialDieWithoutAutoSelectingRequiredDieId()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (orderItemId, _, _, empId) = await SeedPrerequisitesAsync(context);
        var (pendingStatusId, _, trialDieStatusId, _) = await SeedToolingWorkflowStatusesAsync(context);

        var profile = new ProfileMasterEntity
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "PR-NEW-01",
            ProfileName = "Custom Section 01",
            AlloyId = 1,
            IsCustomProfile = true,
            IsActive = true,
            CreatedBy = 1
        };
        context.ProfileMaster.Add(profile);
        await context.SaveChangesAsync();

        var handler = new CreateTechnicalFeasibilityReviewCommandHandler(context);
        var dto = new CreateTechnicalFeasibilityReviewDto
        {
            BranchId = 1,
            PlantId = 1,
            SalesOrderItemId = orderItemId,
            ReviewNo = "TR-2026-NEWDIE-01",
            ReviewedByEmployeeId = empId,
            ReviewDate = DateTime.Today,
            StatusId = pendingStatusId,
            ConfirmedProfileId = profile.Id,
            NewCustomProfileRequired = false,
            NewCustomDieRequired = true,
            RequiredDieId = null,
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateTechnicalFeasibilityReviewCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);

        var savedReview = await context.TechnicalFeasibilityReview.FindAsync(result.Data);
        Assert.NotNull(savedReview);
        Assert.Null(savedReview.RequiredDieId);

        var createdDies = await context.DieMaster
            .Where(d => d.ProfileId == profile.Id && !d.IsDelete)
            .ToListAsync();
        Assert.Single(createdDies);
        Assert.Equal("DIE-PR-NEW-01-A", createdDies.First().DieCode);
        Assert.Equal(trialDieStatusId, createdDies.First().StatusId);

        var blueprint = await context.DieBluePrints
            .FirstOrDefaultAsync(b => b.TechnicalFeasibilityReviewId == savedReview.Id && !b.IsDelete);
        Assert.NotNull(blueprint);
        Assert.Equal(createdDies.First().Id, blueprint.DieId);
    }

    [Fact]
    public async Task CreateTechnicalReview_WhenMultipleNewDiesCommissionedForSameProfile_ShouldKeepRequiredDieIdUnselectedAndGenerateUniqueDieCode()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (orderItemId, _, _, empId) = await SeedPrerequisitesAsync(context);
        var (pendingStatusId, activeDieStatusId, _, _) = await SeedToolingWorkflowStatusesAsync(context);

        var profile = new ProfileMasterEntity
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "PR-MULTI-01",
            ProfileName = "Multi Die Section",
            AlloyId = 1,
            IsActive = true,
            CreatedBy = 1
        };
        context.ProfileMaster.Add(profile);
        await context.SaveChangesAsync();

        var existingDieA = new DieMasterEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-PR-MULTI-01-A",
            DieName = "Single Cavity Die",
            ProfileId = profile.Id,
            CavityCount = 1,
            StatusId = activeDieStatusId,
            IsActive = true,
            CreatedBy = 1
        };
        context.DieMaster.Add(existingDieA);
        await context.SaveChangesAsync();

        var handler = new CreateTechnicalFeasibilityReviewCommandHandler(context);
        var dto = new CreateTechnicalFeasibilityReviewDto
        {
            BranchId = 1,
            PlantId = 1,
            SalesOrderItemId = orderItemId,
            ReviewNo = "TR-2026-MULTI-DIE",
            ReviewedByEmployeeId = empId,
            ReviewDate = DateTime.Today,
            StatusId = pendingStatusId,
            ConfirmedProfileId = profile.Id,
            NewCustomDieRequired = true,
            RequiredDieId = null,
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateTechnicalFeasibilityReviewCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);

        var savedReview = await context.TechnicalFeasibilityReview.FindAsync(result.Data);
        Assert.NotNull(savedReview);
        Assert.Null(savedReview.RequiredDieId);

        var dies = await context.DieMaster
            .Where(d => d.ProfileId == profile.Id && !d.IsDelete)
            .OrderBy(d => d.DieCode)
            .ToListAsync();
        Assert.Equal(2, dies.Count);
        Assert.Equal("DIE-PR-MULTI-01-A", dies[0].DieCode);
        Assert.Equal("DIE-PR-MULTI-01-B", dies[1].DieCode);
    }

    [Fact]
    public async Task UpdateTechnicalReview_WithMultipleActiveDies_ShouldPreserveManualDieSelectionAndApproveReview()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (orderItemId, passStatusId, _, empId) = await SeedPrerequisitesAsync(context);
        var (pendingStatusId, activeDieStatusId, _, approvedBomStatusId) = await SeedToolingWorkflowStatusesAsync(context);

        var profile = new ProfileMasterEntity
        {
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "PR-MANUAL-01",
            ProfileName = "Manual Choice Section",
            AlloyId = 1,
            IsActive = true,
            CreatedBy = 1
        };
        context.ProfileMaster.Add(profile);
        await context.SaveChangesAsync();

        var dieA = new DieMasterEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-MAN-A",
            DieName = "1 Cavity Die A",
            ProfileId = profile.Id,
            CavityCount = 1,
            StatusId = activeDieStatusId,
            IsActive = true,
            CreatedBy = 1
        };
        var dieB = new DieMasterEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-MAN-B",
            DieName = "2 Cavity Die B",
            ProfileId = profile.Id,
            CavityCount = 2,
            StatusId = activeDieStatusId,
            IsActive = true,
            CreatedBy = 1
        };
        context.DieMaster.AddRange(dieA, dieB);

        var bom = new BillOfMaterialEntity
        {
            BranchId = 1,
            PlantId = 1,
            BOMCode = "BOM-MAN-01",
            BOMName = "Manual Test BOM",
            ParentItemId = 1,
            ProfileId = profile.Id,
            StatusId = approvedBomStatusId,
            IsActive = true,
            CreatedBy = 1
        };
        context.BillOfMaterial.Add(bom);
        await context.SaveChangesAsync();

        var review = new TechReviewEntity
        {
            BranchId = 1,
            PlantId = 1,
            SalesOrderItemId = orderItemId,
            ReviewNo = "TR-MAN-2026",
            ReviewedByEmployeeId = empId,
            ReviewDate = DateTime.Today,
            StatusId = pendingStatusId,
            RequiredDieId = null,
            NewCustomDieRequired = true,
            IsActive = true,
            CreatedBy = 1
        };
        context.TechnicalFeasibilityReview.Add(review);
        await context.SaveChangesAsync();

        var existingBp = new DieBluePrintsEntity
        {
            DevelopmentNo = "DEV-MAN-01",
            BranchId = 1,
            PlantId = 1,
            TechnicalFeasibilityReviewId = review.Id,
            ProfileId = profile.Id,
            DieId = dieA.Id,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = empId,
            StatusId = 1,
            IsActive = true,
            CreatedBy = 1
        };
        context.DieBluePrints.Add(existingBp);
        await context.SaveChangesAsync();

        var handler = new UpdateTechnicalFeasibilityReviewCommandHandler(context);
        var updateDto = new UpdateTechnicalFeasibilityReviewDto
        {
            Id = review.Id,
            BranchId = 1,
            PlantId = 1,
            SalesOrderItemId = orderItemId,
            ReviewNo = review.ReviewNo,
            ReviewedByEmployeeId = empId,
            ReviewDate = DateTime.Today,
            StatusId = passStatusId,
            ConfirmedProfileId = profile.Id,
            NewCustomDieRequired = true,
            RequiredAlloyId = 1,
            RequiredTemperId = 1,
            RequiredDieId = dieB.Id,
            RequiredBOMId = bom.Id,
            IsActive = true,
            UpdatedBy = 1
        };

        var result = await handler.Handle(new UpdateTechnicalFeasibilityReviewCommand(updateDto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var updatedReview = await context.TechnicalFeasibilityReview.FindAsync(review.Id);
        Assert.NotNull(updatedReview);
        Assert.Equal(dieB.Id, updatedReview.RequiredDieId);
        Assert.Equal(passStatusId, updatedReview.StatusId);
    }
}
