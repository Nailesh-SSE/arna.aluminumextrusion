using Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Test.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using CustomerEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Customer;
using SalesOrderEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.SalesOrder;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;
using UserEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Users;
using TechnicalFeasibilityReviewEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.TechnicalFeasibilityReview;

namespace Arna.Aluminium.Extrusion.Test.Core.TechnicalFeasibilityReview.Queries;

public class TechnicalFeasibilityQueryTests
{
    private async Task<(int ReviewId, int OrderItemId)> SeedTechnicalReviewAsync(
        Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context,
        int branchId = 1,
        int plantId = 1)
    {
        var cust = new CustomerEntity
        {
            BranchId = branchId,
            CustomerCode = "CUST-TR-QRY",
            BusinessName = "Tech Review Client",
            ContactPersonName = "Sanjay",
            CreatedBy = 1
        };
        context.Customer.Add(cust);

        var so = new SalesOrderEntity
        {
            BranchId = branchId,
            PlantId = plantId,
            CustomerId = cust.Id,
            ShipToAddressId = 1,
            OrderNo = "SO-TR-QRY-01",
            OrderDate = DateTime.Today,
            CreatedBy = 1
        };
        context.SalesOrder.Add(so);
        await context.SaveChangesAsync();

        var item = new SalesOrderItem
        {
            SalesOrderId = so.Id,
            LineNo = 1,
            ItemId = 1,
            OrderQuantity = 1200m,
            UomId = 1,
            CreatedBy = 1
        };
        context.SalesOrderItem.Add(item);

        var user = new UserEntity
        {
            BranchId = branchId,
            FirstName = "Anand",
            LastName = "Patel",
            UserName = "anand.patel",
            EmailId = "anand@test.com",
            Password = "pass",
            ContactNo = "1234567890",
            UserType = "Engineer",
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Users.Add(user);

        var status = new StatusMasterEntity
        {
            BranchId = branchId,
            StatusCode = "TR_PASS",
            StatusName = "Approved / Qualified",
            StatusGroup = "TECHNICAL_REVIEW",
            CreatedBy = 1
        };
        context.StatusMaster.Add(status);
        await context.SaveChangesAsync();

        var review = new TechnicalFeasibilityReviewEntity
        {
            BranchId = branchId,
            PlantId = plantId,
            SalesOrderItemId = item.Id,
            ReviewNo = "TR-QRY-2026-001",
            ReviewedByEmployeeId = user.Id,
            ReviewDate = DateTime.Today,
            StatusId = status.Id,
            TechnicalReport = "Tooling & billet alloy confirmed compatible for 1800T press.",
            RequiredAlloyId = 1,
            RequiredTemperId = 1,
            RequiredDieId = 1,
            RequiredProcessRouteId = 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1
        };
        context.TechnicalFeasibilityReview.Add(review);
        await context.SaveChangesAsync();

        return (review.Id, item.Id);
    }

    [Fact]
    public async Task GetAllTechnicalReviewsQuery_ShouldReturnReviewsWithJoinedMetallurgyAndTooling()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (reviewId, _) = await SeedTechnicalReviewAsync(context);

        var handler = new GetAllTechnicalReviewsQueryHandler(context);
        var result = await handler.Handle(new GetAllTechnicalReviewsQuery(1, 1), CancellationToken.None);

        Assert.NotNull(result);
        var dto = result.Find(r => r.Id == reviewId);
        Assert.NotNull(dto);
        Assert.Equal("TR-QRY-2026-001", dto.ReviewNo);
        Assert.Equal("Anand Patel", dto.ReviewedByEmployeeName);
        Assert.Equal("Approved / Qualified", dto.StatusName);
        Assert.Equal("SO-TR-QRY-01", dto.OrderNo);
    }

    [Fact]
    public async Task GetTechnicalReviewByIdQuery_WhenExists_ShouldReturnCompleteDto()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (reviewId, _) = await SeedTechnicalReviewAsync(context);

        var handler = new GetTechnicalReviewByIdQueryHandler(context);
        var result = await handler.Handle(new GetTechnicalReviewByIdQuery(reviewId), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("TR-QRY-2026-001", result.ReviewNo);
        Assert.Equal("TR_PASS", result.StatusCode);
        Assert.Contains("Tooling & billet alloy confirmed", result.TechnicalReport);
    }

    [Fact]
    public async Task GetTechnicalReviewByOrderItemIdQuery_ShouldReturnReviewForLine()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (reviewId, orderItemId) = await SeedTechnicalReviewAsync(context);

        var handler = new GetTechnicalReviewByOrderItemIdQueryHandler(context);
        var result = await handler.Handle(new GetTechnicalReviewByOrderItemIdQuery(orderItemId), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(reviewId, result.Id);
        Assert.Equal(orderItemId, result.SalesOrderItemId);
    }

    [Fact]
    public async Task GetAllTechnicalReviewsQuery_ShouldExcludeSoftDeleted()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (reviewId, _) = await SeedTechnicalReviewAsync(context);

        var review = await context.TechnicalFeasibilityReview.FindAsync(reviewId);
        if (review != null)
        {
            review.IsDelete = true;
            await context.SaveChangesAsync();
        }

        var handler = new GetAllTechnicalReviewsQueryHandler(context);
        var result = await handler.Handle(new GetAllTechnicalReviewsQuery(1), CancellationToken.None);

        Assert.NotNull(result);
        Assert.DoesNotContain(result, r => r.Id == reviewId);
    }
}
