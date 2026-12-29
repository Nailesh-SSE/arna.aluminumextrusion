using Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;
using TechReviewEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.TechnicalFeasibilityReview;
using DieBluePrintsEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieBluePrints;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;

namespace Arna.Aluminium.Extrusion.Test.Core.DieBluePrints.Commands;

public class DieBluePrintsCommandTests
{
    private async Task SeedPrerequisitesAsync(Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var profile = new ProfileMasterEntity
        {
            Id = 50,
            BranchId = 1,
            ItemId = 1,
            ProfileCode = "SEC-TEST-50",
            ProfileName = "Window Frame Section",
            AlloyId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.ProfileMaster.Add(profile);

        var techReview = new TechReviewEntity
        {
            Id = 50,
            BranchId = 1,
            PlantId = 1,
            ReviewNo = "TFR-2026-TEST",
            SalesOrderItemId = 1,
            StatusId = 5,
            ReviewedByEmployeeId = 1,
            ReviewDate = DateTime.UtcNow,
            IsActive = true,
            IsDelete = false
        };
        context.TechnicalFeasibilityReview.Add(techReview);

        var status1 = new StatusMasterEntity
        {
            Id = 101,
            BranchId = 1,
            StatusGroup = "DIE_DEVELOPMENT",
            StatusCode = "DRAFT",
            StatusName = "Draft",
            IsActive = true,
            IsDelete = false
        };
        var status2 = new StatusMasterEntity
        {
            Id = 102,
            BranchId = 1,
            StatusGroup = "DIE_DEVELOPMENT",
            StatusCode = "IN_DESIGN",
            StatusName = "In Design",
            IsActive = true,
            IsDelete = false
        };
        context.StatusMaster.AddRange(status1, status2);

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task CreateDieBluePrints_WithValidData_ShouldPersistSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context);

        var handler = new CreateDieBluePrintsCommandHandler(context);
        var dto = new CreateDieBluePrintsDto
        {
            DevelopmentNo = "DEV-2026-0001",
            BranchId = 1,
            PlantId = 1,
            TechnicalFeasibilityReviewId = 50,
            ProfileId = 50,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = 1,
            StatusId = 101,
            RequiredDate = DateTime.UtcNow.AddDays(30),
            Remarks = "New custom blueprint for window frame",
            IsActive = true,
            CreatedBy = 1
        };

        var result = await handler.Handle(new CreateDieBluePrintsCommand(dto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Data > 0);

        var saved = await context.DieBluePrints.FindAsync(result.Data);
        Assert.NotNull(saved);
        Assert.Equal("DEV-2026-0001", saved.DevelopmentNo);
        Assert.Equal(50, saved.ProfileId);
        Assert.False(saved.IsDelete);
    }

    [Fact]
    public async Task CreateDieBluePrints_WithDuplicateDevelopmentNo_ShouldFail()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context);

        var existing = new DieBluePrintsEntity
        {
            DevelopmentNo = "DEV-DUP-01",
            BranchId = 1,
            PlantId = 1,
            TechnicalFeasibilityReviewId = 50,
            ProfileId = 50,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = 1,
            StatusId = 101,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DieBluePrints.Add(existing);
        await context.SaveChangesAsync();

        var handler = new CreateDieBluePrintsCommandHandler(context);
        var dto = new CreateDieBluePrintsDto
        {
            DevelopmentNo = "DEV-DUP-01",
            BranchId = 1,
            PlantId = 1,
            TechnicalFeasibilityReviewId = 50,
            ProfileId = 50,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = 1,
            StatusId = 101
        };

        var result = await handler.Handle(new CreateDieBluePrintsCommand(dto), CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("already exists", result.Message);
    }

    [Fact]
    public async Task UpdateDieBluePrints_WithValidData_ShouldUpdateSuccessfully()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context);

        var entity = new DieBluePrintsEntity
        {
            DevelopmentNo = "DEV-UP-01",
            BranchId = 1,
            PlantId = 1,
            TechnicalFeasibilityReviewId = 50,
            ProfileId = 50,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = 1,
            StatusId = 101,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DieBluePrints.Add(entity);
        await context.SaveChangesAsync();

        var handler = new UpdateDieBluePrintsCommandHandler(context);
        var updateDto = new UpdateDieBluePrintsDto
        {
            Id = entity.Id,
            DevelopmentNo = "DEV-UP-01-MOD",
            BranchId = 1,
            PlantId = 1,
            TechnicalFeasibilityReviewId = 50,
            ProfileId = 50,
            DevelopmentType = "MODIFICATION",
            RequestedByUserId = 1,
            StatusId = 102,
            Remarks = "Updated notes"
        };

        var result = await handler.Handle(new UpdateDieBluePrintsCommand(updateDto), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var updated = await context.DieBluePrints.FindAsync(entity.Id);
        Assert.NotNull(updated);
        Assert.Equal("DEV-UP-01-MOD", updated.DevelopmentNo);
        Assert.Equal("MODIFICATION", updated.DevelopmentType);
        Assert.Equal("Updated notes", updated.Remarks);
    }

    [Fact]
    public async Task DeleteDieBluePrints_WithValidId_ShouldSoftDelete()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        await SeedPrerequisitesAsync(context);

        var entity = new DieBluePrintsEntity
        {
            DevelopmentNo = "DEV-DEL-01",
            BranchId = 1,
            PlantId = 1,
            TechnicalFeasibilityReviewId = 50,
            ProfileId = 50,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = 1,
            StatusId = 101,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        context.DieBluePrints.Add(entity);
        await context.SaveChangesAsync();

        var handler = new DeleteDieBluePrintsCommandHandler(context);
        var result = await handler.Handle(new DeleteDieBluePrintsCommand(entity.Id, 1), CancellationToken.None);

        Assert.True(result.IsSuccess);
        var deleted = await context.DieBluePrints.FindAsync(entity.Id);
        Assert.NotNull(deleted);
        Assert.True(deleted.IsDelete);
    }
}
