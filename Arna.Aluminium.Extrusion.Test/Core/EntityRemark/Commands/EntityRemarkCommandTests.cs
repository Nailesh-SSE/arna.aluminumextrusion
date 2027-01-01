using Arna.Aluminium.Extrusion.Application.Common.Remarks;
using Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.EntityRemark.Commands;

public class EntityRemarkCommandTests
{
    private static async Task<Arna.Aluminium.Extrusion.Domain.Entities.Core.SalesOrder> SeedSalesOrderAsync(Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext ctx, int branchId = 1, int plantId = 1, string orderNo = "SO-TEST-100")
    {
        var customer = new Arna.Aluminium.Extrusion.Domain.Entities.Core.Customer { BranchId = branchId, CustomerCode = $"C-{Guid.NewGuid():N}"[..12], BusinessName = "Test Customer", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        ctx.Customer.Add(customer);
        await ctx.SaveChangesAsync();

        var address = new CustomerDeliveryAddress { BranchId = branchId, CustomerId = customer.Id, Address = "Addr 1", City = "Ahmedabad", IsActive = true, CreatedBy = 1, CreatedOn = DateTime.UtcNow };
        ctx.CustomerDeliveryAddress.Add(address);
        await ctx.SaveChangesAsync();

        var so = new Arna.Aluminium.Extrusion.Domain.Entities.Core.SalesOrder
        {
            BranchId = branchId,
            PlantId = plantId,
            OrderNo = orderNo,
            CustomerId = customer.Id,
            ShipToAddressId = address.Id,
            OrderDate = DateTime.UtcNow,
            StatusId = 1,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow
        };
        ctx.SalesOrder.Add(so);
        await ctx.SaveChangesAsync();
        return so;
    }

    [Fact]
    public async Task CreateEntityRemark_WithValidData_ShouldSucceedAndPopulateReferenceNo()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var so = await SeedSalesOrderAsync(ctx, orderNo: "SO-2027-0100");

        var res = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = RemarkRegistry.Modules.SalesOrder,
            EntityName = RemarkRegistry.Entities.SalesOrder,
            EntityId = so.Id,
            BranchId = 1,
            PlantId = 1,
            UserId = 1,
            RemarkType = RemarkRegistry.Types.Hold,
            RemarkText = "Customer requested urgent dispatch"
        }), CancellationToken.None);

        Assert.True(res.IsSuccess, res.Message);
        Assert.True(res.Data > 0);
        var saved = await ctx.EntityRemark.FindAsync(res.Data);
        Assert.NotNull(saved);
        Assert.Equal("Customer requested urgent dispatch", saved!.RemarkText);
        Assert.Equal("SO-2027-0100", saved.EntityReferenceNo);
        Assert.Equal(RemarkRegistry.Types.Hold, saved.RemarkType);
    }

    [Fact]
    public async Task CreateEntityRemark_WhenRemarkTextEmpty_ShouldFail()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var so = await SeedSalesOrderAsync(ctx);
        var res = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = RemarkRegistry.Modules.SalesOrder,
            EntityName = RemarkRegistry.Entities.SalesOrder,
            EntityId = so.Id,
            BranchId = 1,
            UserId = 1,
            RemarkText = "   "
        }), CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task CreateEntityRemark_WhenEntityInfoInvalid_ShouldFail()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var res = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = "", EntityName = "SalesOrder", EntityId = 0, BranchId = 1, UserId = 1, RemarkText = "Note"
        }), CancellationToken.None);
        Assert.False(res.IsSuccess);

        var resUnknown = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = "UnknownModule", EntityName = "UnknownEntity", EntityId = 1, BranchId = 1, UserId = 1, RemarkText = "Note"
        }), CancellationToken.None);
        Assert.False(resUnknown.IsSuccess);
    }

    [Fact]
    public async Task CreateEntityRemark_WhenTargetDoesNotExist_ShouldFail()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var res = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = RemarkRegistry.Modules.SalesOrder,
            EntityName = RemarkRegistry.Entities.SalesOrder,
            EntityId = 999999,
            BranchId = 1,
            PlantId = 1,
            UserId = 1,
            RemarkText = "Orphan remark"
        }), CancellationToken.None);
        Assert.False(res.IsSuccess);
    }

    [Fact]
    public async Task CreateEntityRemark_WhenUserIdMissingOrTypeInvalid_ShouldFail()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var so = await SeedSalesOrderAsync(ctx);

        var badUser = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = RemarkRegistry.Modules.SalesOrder,
            EntityName = RemarkRegistry.Entities.SalesOrder,
            EntityId = so.Id,
            BranchId = 1,
            PlantId = 1,
            UserId = 0,
            RemarkText = "Should not fall back to admin"
        }), CancellationToken.None);
        Assert.False(badUser.IsSuccess);

        var badType = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = RemarkRegistry.Modules.SalesOrder,
            EntityName = RemarkRegistry.Entities.SalesOrder,
            EntityId = so.Id,
            BranchId = 1,
            PlantId = 1,
            UserId = 1,
            RemarkType = "BOGUS_TYPE",
            RemarkText = "Invalid type"
        }), CancellationToken.None);
        Assert.False(badType.IsSuccess);
    }

    [Fact]
    public async Task CreateEntityRemark_WhenBranchMissingOrInvalid_ShouldFail()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var resZero = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = RemarkRegistry.Modules.SalesOrder, EntityName = RemarkRegistry.Entities.SalesOrder, EntityId = 1, BranchId = 0, UserId = 1, RemarkText = "Note"
        }), CancellationToken.None);
        Assert.False(resZero.IsSuccess);

        var resMissing = await new CreateEntityRemarkCommandHandler(ctx).Handle(new CreateEntityRemarkCommand(new CreateEntityRemarkDto
        {
            ModuleName = RemarkRegistry.Modules.SalesOrder, EntityName = RemarkRegistry.Entities.SalesOrder, EntityId = 1, BranchId = 999999, UserId = 1, RemarkText = "Note"
        }), CancellationToken.None);
        Assert.False(resMissing.IsSuccess);
    }

    [Fact]
    public async Task EntityRemarkLogger_ShouldLogOnChangeAndSkipDuplicate()
    {
        using var ctx = await TestDbContextFactory.CreateAsync();
        var so = await SeedSalesOrderAsync(ctx, orderNo: "SO-LOG-1");

        await EntityRemarkLogger.LogIfChangedCoreAsync(ctx, RemarkRegistry.Modules.SalesOrder, RemarkRegistry.Entities.SalesOrder, so.Id, so.OrderNo, null, "Initial note", 1, 1, 1);
        await EntityRemarkLogger.LogIfChangedCoreAsync(ctx, RemarkRegistry.Modules.SalesOrder, RemarkRegistry.Entities.SalesOrder, so.Id, so.OrderNo, "Initial note", "Initial note", 1, 1, 1);
        await EntityRemarkLogger.LogIfChangedCoreAsync(ctx, RemarkRegistry.Modules.SalesOrder, RemarkRegistry.Entities.SalesOrder, so.Id, so.OrderNo, "Initial note", "Updated note", 1, 1, 1, RemarkRegistry.Types.Correction);

        var logs = ctx.EntityRemark.Where(r => r.EntityName == RemarkRegistry.Entities.SalesOrder && r.EntityId == so.Id).ToList();
        Assert.Equal(2, logs.Count);
        Assert.Contains(logs, l => l.RemarkText == "Initial note" && l.EntityReferenceNo == "SO-LOG-1");
        Assert.Contains(logs, l => l.RemarkText == "Updated note" && l.RemarkType == RemarkRegistry.Types.Correction);
    }
}
