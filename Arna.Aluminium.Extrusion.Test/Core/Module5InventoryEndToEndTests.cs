using Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Commands;
using Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Queries;
using Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Queries;
using Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialRequest.Queries;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Queries;
using Arna.Aluminium.Extrusion.Application.Core.StockBalance.Commands;
using Arna.Aluminium.Extrusion.Application.Core.StockBalance.Queries;
using Arna.Aluminium.Extrusion.Application.Core.Supplier.Commands;
using Arna.Aluminium.Extrusion.Application.Core.Supplier.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using AlloyEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Alloy;
using UomEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Uom;
using ItemMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ItemMaster;
using WarehouseEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Warehouse;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;
using ProcessRouteMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProcessRouteMaster;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class Module5InventoryEndToEndTests
{
    private async Task<(int BranchId, int PlantId, int ItemId, int AlloyId, int UomId, int WarehouseId, int StatusId)> SeedPrerequisitesAsync(
        Arna.Aluminium.Extrusion.Infrastructure.DB_Connection.ApplicationDbContext context)
    {
        var branch = await context.Branch.FirstAsync(c => !c.IsDelete);
        var plant = await context.Plant.FirstAsync(p => p.BranchId == branch.Id && !p.IsDelete);

        var alloy = new AlloyEntity
        {
            BranchId = branch.Id,
            AlloyCode = "AA6063",
            AlloyName = "Alloy 6063",
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Alloy.Add(alloy);

        var uom = new UomEntity
        {
            UomCode = "PCS",
            UomName = "Pieces",
            UomCategory = "COUNT",
            ConversionFactorToBase = 1m,
            IsBaseUnit = true,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Uom.Add(uom);

        var item = new ItemMasterEntity
        {
            BranchId = branch.Id,
            ItemCode = "BILLET-6063-7IN",
            ItemName = "7 Inch 6063 Raw Aluminium Billet",
            UomId = 1,
            ItemType = "RAW_MATERIAL",
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.ItemMaster.Add(item);

        var warehouse = new WarehouseEntity
        {
            BranchId = branch.Id,
            PlantId = plant.Id,
            WarehouseCode = "RM-WH",
            WarehouseName = "Raw Material Billet Yard",
            WarehouseType = "RAW_MATERIAL",
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.Warehouse.Add(warehouse);

        var status = new StatusMasterEntity
        {
            BranchId = branch.Id,
            StatusGroup = "GOODS_RECEIPT",
            StatusCode = "POSTED",
            StatusName = "Posted to Stock",
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.StatusMaster.Add(status);

        var issuedStatus = new StatusMasterEntity
        {
            BranchId = branch.Id,
            StatusGroup = "MATERIAL_ISSUE",
            StatusCode = "ISSUED",
            StatusName = "Issued to Press",
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.StatusMaster.Add(issuedStatus);

        var mrSubmittedStatus = new StatusMasterEntity
        {
            BranchId = branch.Id,
            StatusGroup = "MATERIAL_REQUEST",
            StatusCode = "SUBMITTED",
            StatusName = "Submitted",
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.StatusMaster.Add(mrSubmittedStatus);

        var mrApprovedStatus = new StatusMasterEntity
        {
            BranchId = branch.Id,
            StatusGroup = "MATERIAL_REQUEST",
            StatusCode = "APPROVED",
            StatusName = "Approved",
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.StatusMaster.Add(mrApprovedStatus);

        var route = new ProcessRouteMasterEntity
        {
            BranchId = branch.Id,
            RouteCode = "EXT-STD",
            RouteName = "Standard Extrusion Route",
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = 1,
            UpdatedOn = DateTime.Now
        };
        context.ProcessRouteMaster.Add(route);

        await context.SaveChangesAsync();

        item.UomId = uom.Id;
        await context.SaveChangesAsync();

        return (branch.Id, plant.Id, item.Id, alloy.Id, uom.Id, warehouse.Id, status.Id);
    }

    [Fact]
    public async Task Complete_Module5_Flow_CreateInward_PostStock_IssueMaterial_VerifyBalances()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var (branchId, plantId, itemId, alloyId, uomId, warehouseId, statusId) = await SeedPrerequisitesAsync(context);

        // 1. Create Supplier
        var createSupplierHandler = new CreateSupplierCommandHandler(context);
        var supplierResult = await createSupplierHandler.Handle(new CreateSupplierCommand(new CreateSupplierDto
        {
            BranchId = branchId,
            SupplierCode = "SUP-VEDANTA",
            SupplierName = "Vedanta Aluminium Ltd",
            IsActive = true
        }), CancellationToken.None);

        Assert.True(supplierResult.IsSuccess);
        int supplierId = supplierResult.Data;
        Assert.True(supplierId > 0);

        // 2. Create Goods Receipt (Inward Billets)
        var createGrnHandler = new CreateGoodsReceiptCommandHandler(context);
        var grnResult = await createGrnHandler.Handle(new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = branchId,
            PlantId = plantId,
            GoodsReceiptNo = "GRN-2026-001",
            SupplierId = supplierId,
            ReceiptDateTime = DateTime.UtcNow,
            PackingSlipNo = "INV-88991",
            VehicleNumber = "GJ-01-XX-9999",
            StatusId = statusId,
            ReceivedByUserId = 1,
            Items = new List<CreateGoodsReceiptItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = itemId,
                    AlloyId = alloyId,
                    HeatNumber = "HEAT-6063-B99",
                    DiameterMm = 178m,
                    LengthMm = 600m,
                    ReceivedQuantity = 50m, // 50 billets
                    ReceivedWeightKg = 2000m, // 2,000 kg
                    UomId = uomId,
                    WarehouseId = warehouseId
                }
            }
        }), CancellationToken.None);

        Assert.True(grnResult.IsSuccess);
        int grnId = grnResult.Data;

        // 3. Post Goods Receipt to Stock
        var postGrnHandler = new PostGoodsReceiptCommandHandler(context);
        var postResult = await postGrnHandler.Handle(new PostGoodsReceiptCommand(grnId, 1), CancellationToken.None);
        Assert.True(postResult.IsSuccess);

        // Verify RawMaterialLot was generated
        var lot = await context.RawMaterialLot.FirstOrDefaultAsync(l => l.GoodsReceiptItemId > 0 && !l.IsDelete);
        Assert.NotNull(lot);
        Assert.Equal("HEAT-6063-B99", lot.HeatNumber);
        Assert.Equal(50m, lot.CurrentPieces);
        Assert.Equal(2000m, lot.CurrentWeightKg);

        // Verify StockBalance was created
        var stock = await context.StockBalance.FirstOrDefaultAsync(s => s.ItemId == itemId && s.WarehouseId == warehouseId && !s.IsDelete);
        Assert.NotNull(stock);
        Assert.Equal(50m, stock.Quantity);
        Assert.Equal(2000m, stock.WeightKg);
        Assert.Equal(50m, stock.Quantity - stock.ReservedQuantity); // 50 available

        // 4. Create Production Order
        var route = await context.ProcessRouteMaster.FirstAsync();
        var createPoHandler = new CreateProductionOrderCommandHandler(context);
        var poResult = await createPoHandler.Handle(new CreateProductionOrderCommand(new CreateProductionOrderDto
        {
            BranchId = branchId,
            PlantId = plantId,
            ProductionOrderNo = "PO-2026-001",
            OrderType = "INTERNAL",
            StatusId = statusId,
            Items = new List<CreateProductionOrderItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = itemId,
                    AlloyId = alloyId,
                    PlannedQuantity = 100m,
                    UomId = uomId,
                    ProcessRouteId = route.Id
                }
            }
        }), CancellationToken.None);

        Assert.True(poResult.IsSuccess);
        int poId = poResult.Data;

        // 5. Create Material Request against Production Order
        var createMrHandler = new CreateMaterialRequestCommandHandler(context);
        var mrResult = await createMrHandler.Handle(new CreateMaterialRequestCommand(new CreateMaterialRequestDto
        {
            BranchId = branchId,
            PlantId = plantId,
            RequestNo = "MR-2026-001",
            ProductionOrderId = poId,
            RequestedByUserId = 1,
            RequestDate = DateTime.UtcNow,
            StatusId = statusId,
            Items = new List<CreateMaterialRequestItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = itemId,
                    AlloyId = alloyId,
                    RequestedQuantity = 10m, // 10 billets
                    RequestedWeight = 400m,
                    UomId = uomId,
                    Priority = 1
                }
            }
        }), CancellationToken.None);

        Assert.True(mrResult.IsSuccess);
        int mrId = mrResult.Data;

        // Approve the Material Request before creating issue (only APPROVED requests can be fulfilled)
        var mr = await context.MaterialRequest.FindAsync(mrId);
        var mrApprovedStatus = await context.StatusMaster.FirstAsync(s => s.StatusGroup == "MATERIAL_REQUEST" && s.StatusCode == "APPROVED");
        mr!.StatusId = mrApprovedStatus.Id;
        await context.SaveChangesAsync();

        // 6. Create Material Issue and Post it to Shop Floor Press
        var createIssueHandler = new CreateMaterialIssueCommandHandler(context);
        var issueResult = await createIssueHandler.Handle(new CreateMaterialIssueCommand(new CreateMaterialIssueDto
        {
            BranchId = branchId,
            PlantId = plantId,
            IssueNo = "MI-2026-001",
            MaterialRequestId = mrId,
            ProductionOrderId = poId,
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = statusId,
            Items = new List<CreateMaterialIssueItemDto>
            {
                new()
                {
                    LineNo = 1,
                    ItemId = itemId,
                    RawMaterialLotId = lot.Id,
                    WarehouseId = warehouseId,
                    IssuedQuantity = 10m,
                    IssuedWeightKg = 400m,
                    UomId = uomId
                }
            }
        }), CancellationToken.None);

        Assert.True(issueResult.IsSuccess);
        int issueId = issueResult.Data;

        // Post Material Issue (Deducts Stock)
        var postIssueHandler = new PostMaterialIssueCommandHandler(context);
        var postIssueResult = await postIssueHandler.Handle(new PostMaterialIssueCommand(issueId, 1), CancellationToken.None);
        Assert.True(postIssueResult.IsSuccess);

        // 7. Verify Inventory Balances After Deduction
        var updatedStock = await context.StockBalance.FirstAsync(s => s.Id == stock.Id);
        Assert.Equal(40m, updatedStock.Quantity); // 50 - 10 = 40
        Assert.Equal(1600m, updatedStock.WeightKg); // 2000 - 400 = 1600

        var updatedLot = await context.RawMaterialLot.FirstAsync(l => l.Id == lot.Id);
        Assert.Equal(40m, updatedLot.CurrentPieces);
        Assert.Equal(1600m, updatedLot.CurrentWeightKg);

        // 8. Test Business Rule: Deleting supplier with active Goods Receipt is BLOCKED
        var deleteSupplierHandler = new DeleteSupplierCommandHandler(context);
        var blockedDelResult = await deleteSupplierHandler.Handle(new DeleteSupplierCommand(supplierId, 1), CancellationToken.None);
        Assert.False(blockedDelResult.IsSuccess);
        Assert.Contains("Cannot delete supplier because goods receipt records exist", blockedDelResult.Message);

        // Create independent supplier without receipts to verify Soft-Delete standard (IsDelete=true && IsActive=false)
        var tempSupplierResult = await createSupplierHandler.Handle(new CreateSupplierCommand(new CreateSupplierDto
        {
            BranchId = branchId,
            SupplierCode = "SUP-TEMP-DELETE",
            SupplierName = "Temporary Supplier To Delete",
            IsActive = true
        }), CancellationToken.None);
        Assert.True(tempSupplierResult.IsSuccess);
        int tempSupId = tempSupplierResult.Data;

        var delSupResult = await deleteSupplierHandler.Handle(new DeleteSupplierCommand(tempSupId, 1), CancellationToken.None);
        Assert.True(delSupResult.IsSuccess);

        var deletedSupplier = await context.Supplier.FirstAsync(s => s.Id == tempSupId);
        Assert.True(deletedSupplier.IsDelete);
        Assert.False(deletedSupplier.IsActive); // RULE 1 STRICTLY VERIFIED

        // 9. Test Query Filtering: Queries must not return deleted / inactive records
        var queryHandler = new GetAllSuppliersQueryHandler(context);
        var activeSuppliers = await queryHandler.Handle(new GetAllSuppliersQuery(branchId), CancellationToken.None);
        Assert.DoesNotContain(activeSuppliers, s => s.Id == tempSupId); // RULE 2 STRICTLY VERIFIED

        // 10. Attempt deleting posted issue should be BLOCKED
        var deleteIssueHandler = new DeleteMaterialIssueCommandHandler(context);
        var delIssueResult = await deleteIssueHandler.Handle(new DeleteMaterialIssueCommand(issueId, 1), CancellationToken.None);
        Assert.False(delIssueResult.IsSuccess);
        Assert.Contains("Cannot delete", delIssueResult.Message);
    }
}
