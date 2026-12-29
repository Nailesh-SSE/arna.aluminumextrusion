using Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.MaterialIssueTests.Queries;

public class MaterialIssueQueryTests
{
    [Fact]
    public async Task GetAllMaterialIssues_ShouldOnlyReturnActiveAndNonDeleted()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.MaterialIssue.AddRange(
            new MaterialIssue { BranchId = 1, PlantId = 1, IssueNo = "MI-ACT-1", IssuedByUserId = 1, IssueDateTime = DateTime.UtcNow, StatusId = 1, IsActive = true, IsDelete = false },
            new MaterialIssue { BranchId = 1, PlantId = 1, IssueNo = "MI-INACT", IssuedByUserId = 1, IssueDateTime = DateTime.UtcNow, StatusId = 1, IsActive = false, IsDelete = false },
            new MaterialIssue { BranchId = 1, PlantId = 1, IssueNo = "MI-DEL", IssuedByUserId = 1, IssueDateTime = DateTime.UtcNow, StatusId = 1, IsActive = false, IsDelete = true }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllMaterialIssuesQueryHandler(context);
        var result = await handler.Handle(new GetAllMaterialIssuesQuery(1, 1), CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.DoesNotContain(result, x => x.IssueNo == "MI-DEL");
    }

    [Fact]
    public async Task GetAllMaterialIssues_ScopesByBranchAndPlant()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        context.MaterialIssue.AddRange(
            new MaterialIssue { BranchId = 1, PlantId = 1, IssueNo = "MI-C1-P1", IssuedByUserId = 1, IssueDateTime = DateTime.UtcNow, StatusId = 1, IsActive = true, IsDelete = false },
            new MaterialIssue { BranchId = 2, PlantId = 2, IssueNo = "MI-C2-P2", IssuedByUserId = 1, IssueDateTime = DateTime.UtcNow, StatusId = 1, IsActive = true, IsDelete = false }
        );
        await context.SaveChangesAsync();

        var handler = new GetAllMaterialIssuesQueryHandler(context);
        var resultBranch1 = await handler.Handle(new GetAllMaterialIssuesQuery(1, 1), CancellationToken.None);
        var resultBranch2 = await handler.Handle(new GetAllMaterialIssuesQuery(2, 2), CancellationToken.None);

        Assert.Single(resultBranch1);
        Assert.Equal("MI-C1-P1", resultBranch1[0].IssueNo);

        Assert.Single(resultBranch2);
        Assert.Equal("MI-C2-P2", resultBranch2[0].IssueNo);
    }

    [Fact]
    public async Task GetMaterialIssueById_IncludesLineItems()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var issue = new MaterialIssue
        {
            BranchId = 1,
            PlantId = 1,
            IssueNo = "MI-WITH-ITEMS",
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.MaterialIssue.Add(issue);
        await context.SaveChangesAsync();

        var line = new MaterialIssueItem
        {
            MaterialIssueId = issue.Id,
            LineNo = 1,
            ItemId = 1,
            WarehouseId = 1,
            IssuedQuantity = 25,
            IssuedWeightKg = 1000,
            UomId = 1,
            IsActive = true,
            IsDelete = false
        };
        context.MaterialIssueItem.Add(line);
        await context.SaveChangesAsync();

        var handler = new GetMaterialIssueByIdQueryHandler(context);
        var result = await handler.Handle(new GetMaterialIssueByIdQuery(issue.Id), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("MI-WITH-ITEMS", result.IssueNo);
        Assert.Single(result.Items);
        Assert.Equal(25m, result.Items[0].IssuedQuantity);
    }

    [Fact]
    public async Task GetMaterialIssueById_WhenDeletedOrInactive_ShouldReturnNullForDeletedAndAllowInactive()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var inactiveIssue = new MaterialIssue
        {
            BranchId = 1,
            PlantId = 1,
            IssueNo = "MI-INACTIVE-ONLY",
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = 1,
            IsActive = false,
            IsDelete = false
        };
        var deletedIssue = new MaterialIssue
        {
            BranchId = 1,
            PlantId = 1,
            IssueNo = "MI-DELETED-ONLY",
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = 1,
            IsActive = false,
            IsDelete = true
        };
        context.MaterialIssue.AddRange(inactiveIssue, deletedIssue);
        await context.SaveChangesAsync();

        var handler = new GetMaterialIssueByIdQueryHandler(context);
        var resultInactive = await handler.Handle(new GetMaterialIssueByIdQuery(inactiveIssue.Id), CancellationToken.None);
        var resultDeleted = await handler.Handle(new GetMaterialIssueByIdQuery(deletedIssue.Id), CancellationToken.None);

        Assert.NotNull(resultInactive);
        Assert.False(resultInactive!.IsActive);
        Assert.Null(resultDeleted);
    }
}

