using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Queries;
using Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Queries;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Queries;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Constants;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Microsoft.EntityFrameworkCore;
using Xunit;
using BranchEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Branch;
using PlantEntity = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Plant;
using StockBalanceEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StockBalance;
using RawMaterialLotEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.RawMaterialLot;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class Modules8To13EndToEndTests
{
    private static ApplicationDbContext CreateDb()
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"M08_M13_{Guid.NewGuid():N}")
            .Options;
        var ctx = new ApplicationDbContext(opts);

        ctx.Company.AddRange(
            new Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Company { Id = 10, CompanyCode = "HO1", CompanyName = "HO 1", IsActive = true, IsDelete = false },
            new Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Company { Id = 20, CompanyCode = "HO2", CompanyName = "HO 2", IsActive = true, IsDelete = false });
        ctx.Branch.Add(new BranchEntity { Id = 1, CompanyId = 10, Name = "Co 1", IsActive = true, IsDelete = false });
        ctx.Plant.Add(new PlantEntity { Id = 1, BranchId = 1, PlantCode = "P1", PlantName = "Plant 1", IsActive = true, IsDelete = false });
        ctx.Branch.Add(new BranchEntity { Id = 2, CompanyId = 20, Name = "Co 2", IsActive = true, IsDelete = false });
        ctx.Plant.Add(new PlantEntity { Id = 2, BranchId = 2, PlantCode = "P2", PlantName = "Plant 2", IsActive = true, IsDelete = false });
        ctx.StatusMaster.AddRange(
            new Domain.Entities.Core.StatusMaster { Id = 1, BranchId = 1, StatusGroup = StatusConstants.Groups.Bundle, StatusCode = StatusConstants.Codes.Sealed, StatusName = "Sealed", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.StatusMaster { Id = 2, BranchId = 1, StatusGroup = StatusConstants.Groups.Bundle, StatusCode = StatusConstants.Codes.Verified, StatusName = "Verified", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.StatusMaster { Id = 3, BranchId = 1, StatusGroup = StatusConstants.Groups.Bundle, StatusCode = StatusConstants.Codes.Hold, StatusName = "Hold", IsActive = true, IsDelete = false },
            new Domain.Entities.Core.StatusMaster { Id = 4, BranchId = 1, StatusGroup = StatusConstants.Groups.FinishedGoodsReceipt, StatusCode = StatusConstants.Codes.Completed, StatusName = "Completed", IsActive = true, IsDelete = false });
        ctx.SaveChanges();
        return ctx;
    }

    [Fact]
    public async Task M12_CreateBundle_Rejects_Mismatched_GrossWeight()
    {
        await using var ctx = CreateDb();
        var item = new PackingOrderItem
        {
            Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, PackingOrderId = 1, LineNo = 1,
            ProductionBatchId = 1, ItemId = 1, PackingTypeId = 1, RequiredQuantity = 10,
            QualityReleaseId = 1, SourceWIPBatchId = 1, UomId = 1, StatusId = 1, IsActive = true, IsDelete = false
        };
        ctx.PackingOrderItem.Add(item);
        await ctx.SaveChangesAsync();

        var handler = new CreateBundleCommandHandler(ctx);
        var res = await handler.Handle(new CreateBundleCommand(
            new CreateBundleDto { PackingOrderItemId = 1, Quantity = 5, NetWeight = 100, TareWeight = 5, GrossWeight = 110 },
            BranchId: 1, PlantId: 1, UserId: 1), CancellationToken.None);

        Assert.False(res.IsSuccess);
        Assert.Contains("Gross weight", res.Message);
    }

    [Fact]
    public async Task M12_CreateBundle_And_Verify_And_Block_Unverified_Or_Duplicate_FgReceipt()
    {
        await using var ctx = CreateDb();
        ctx.PackingOrderItem.Add(new PackingOrderItem
        {
            Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, PackingOrderId = 1, LineNo = 1,
            ProductionBatchId = 1, ItemId = 1, PackingTypeId = 1, RequiredQuantity = 10,
            QualityReleaseId = 1, SourceWIPBatchId = 1, UomId = 1, StatusId = 1, IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var createBundle = new CreateBundleCommandHandler(ctx);
        var bRes = await createBundle.Handle(new CreateBundleCommand(
            new CreateBundleDto { PackingOrderItemId = 1, Quantity = 5, NetWeight = 100, TareWeight = 5, GrossWeight = 105 },
            1, 1, 1), CancellationToken.None);
        Assert.True(bRes.IsSuccess);

        var receiptHandler = new CreateFinishedGoodsReceiptCommandHandler(ctx);

        // Unverified bundle must be blocked
        var unverifiedRes = await receiptHandler.Handle(new CreateFinishedGoodsReceiptCommand(
            new CreateFinishedGoodsReceiptDto { ProductionOrderId = 1, WarehouseId = 1, WarehouseLocationId = 1, BundleIds = [bRes.Data] },
            1, 1, 1), CancellationToken.None);
        Assert.False(unverifiedRes.IsSuccess);
        Assert.Contains("Unverified", unverifiedRes.Message);

        // Verify PASS
        var verifyRes = await new VerifyBundleCommandHandler(ctx).Handle(new VerifyBundleCommand(
            new VerifyBundleDto { BundleId = bRes.Data, ResultStatus = "PASS" }, 1, 1, 1), CancellationToken.None);
        Assert.True(verifyRes.IsSuccess);

        // Now receipt succeeds
        var okReceipt = await receiptHandler.Handle(new CreateFinishedGoodsReceiptCommand(
            new CreateFinishedGoodsReceiptDto { ProductionOrderId = 1, WarehouseId = 1, WarehouseLocationId = 1, BundleIds = [bRes.Data] },
            1, 1, 1), CancellationToken.None);
        Assert.True(okReceipt.IsSuccess);

        // Duplicate receipt must be blocked
        var dupReceipt = await receiptHandler.Handle(new CreateFinishedGoodsReceiptCommand(
            new CreateFinishedGoodsReceiptDto { ProductionOrderId = 1, WarehouseId = 1, WarehouseLocationId = 1, BundleIds = [bRes.Data] },
            1, 1, 1), CancellationToken.None);
        Assert.False(dupReceipt.IsSuccess);
        Assert.Contains("already been received", dupReceipt.Message);
    }

    [Fact]
    public async Task M12_PackingMaterialUsage_Is_Idempotent_By_RequestKey()
    {
        await using var ctx = CreateDb();
        ctx.Bundle.Add(new Bundle
        {
            Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, BundleNo = "BND-1",
            PackingOrderId = 1, PackingOrderItemId = 1, ProductionBatchId = 1, ItemId = 1, PackingTypeId = 1,
            Quantity = 5, UomId = 1, NetWeight = 100, GrossWeight = 105, StatusId = 1, IsActive = true, IsDelete = false
        });
        ctx.StockBalance.Add(new StockBalanceEntity
        {
            Id = 1, BranchId = 1, PlantId = 1, WarehouseId = 1, ItemId = 10, Quantity = 50, ReservedQuantity = 0, UomId = 1, IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var key = Guid.NewGuid();
        var handler = new RecordPackingMaterialUsageCommandHandler(ctx);
        var dto = new RecordPackingMaterialUsageDto { BundleId = 1, PackingMaterialId = 10, StockBalanceId = 1, Quantity = 12, UomId = 1, RequestKey = key };

        var r1 = await handler.Handle(new RecordPackingMaterialUsageCommand(dto, 1, 1, 1), CancellationToken.None);
        var r2 = await handler.Handle(new RecordPackingMaterialUsageCommand(dto, 1, 1, 1), CancellationToken.None);

        Assert.True(r1.IsSuccess);
        Assert.True(r2.IsSuccess);
        Assert.Equal(r1.Data, r2.Data);
        Assert.Equal(38m, (await ctx.StockBalance.FindAsync(1))!.Quantity);
    }

    [Fact]
    public async Task M13_Chemistry_Rejects_Duplicate_Element_And_MultiHeat_Casting_Reconciles()
    {
        await using var ctx = CreateDb();
        ctx.BilletCastMaster.Add(new BilletCastMaster
        {
            Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, BilletCode = "BLT-152", AlloyId = 1, DiameterMm = 152, IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var meltHandler = new CreateMeltingBatchCommandHandler(ctx);
        var h1 = await meltHandler.Handle(new CreateMeltingBatchCommand(new CreateMeltingBatchDto { HeatNo = "H-001", MachineId = 1, TargetAlloyId = 1, TotalInputWeight = 500 }, 1, 1, 1), CancellationToken.None);
        var h2 = await meltHandler.Handle(new CreateMeltingBatchCommand(new CreateMeltingBatchDto { HeatNo = "H-002", MachineId = 1, TargetAlloyId = 1, TotalInputWeight = 400 }, 1, 1, 1), CancellationToken.None);
        Assert.True(h1.IsSuccess && h2.IsSuccess);

        var chemHandler = new RecordMeltingChemistryCommandHandler(ctx);
        var c1 = await chemHandler.Handle(new RecordMeltingChemistryCommand(new RecordMeltingChemistryDto { MeltingBatchId = h1.Data, SampleNo = "S1", ChemicalKey = "Si", ChemicalValue = 0.45m, LowerLimit = 0.2m, UpperLimit = 0.6m }, 1, 1, 1), CancellationToken.None);
        var cDup = await chemHandler.Handle(new RecordMeltingChemistryCommand(new RecordMeltingChemistryDto { MeltingBatchId = h1.Data, SampleNo = "S1", ChemicalKey = "si", ChemicalValue = 0.46m }, 1, 1, 1), CancellationToken.None);
        Assert.True(c1.IsSuccess);
        Assert.False(cDup.IsSuccess);

        var castHandler = new CreateCastingBatchCommandHandler(ctx);
        var castRes = await castHandler.Handle(new CreateCastingBatchCommand(new CreateCastingBatchDto
        {
            MachineId = 2, AlloyId = 1, BilletCastMasterId = 1, OutputUomId = 1,
            HeatAllocations =
            [
                new HeatAllocationDto { MeltingBatchId = h1.Data, Weight = 300, Quantity = 6, UomId = 1 },
                new HeatAllocationDto { MeltingBatchId = h2.Data, Weight = 250, Quantity = 5, UomId = 1 }
            ]
        }, 1, 1, 1), CancellationToken.None);
        Assert.True(castRes.IsSuccess);

        // Over-weight completion fails
        var compHandler = new CompleteCastingBatchCommandHandler(ctx);
        var over = await compHandler.Handle(new CompleteCastingBatchCommand(new CompleteCastingBatchDto { CastingBatchId = castRes.Data, GoodWeight = 500, RejectedWeight = 40, LossWeight = 20, BilletItemId = 99 }, 1, 1, 1), CancellationToken.None);
        Assert.False(over.IsSuccess);

        // Valid completion posts RawMaterialLot once
        var ok = await compHandler.Handle(new CompleteCastingBatchCommand(new CompleteCastingBatchDto { CastingBatchId = castRes.Data, GoodWeight = 520, RejectedWeight = 20, LossWeight = 10, BilletItemId = 99, RejectionReasonCodeId = 1 }, 1, 1, 1), CancellationToken.None);
        Assert.True(ok.IsSuccess);

        // Duplicate lot credit blocked
        var dup = await compHandler.Handle(new CompleteCastingBatchCommand(new CompleteCastingBatchDto { CastingBatchId = castRes.Data, GoodWeight = 520, BilletItemId = 99, PostDirectlyToLot = true }, 1, 1, 1), CancellationToken.None);
        Assert.False(dup.IsSuccess);
        Assert.Contains("already been credited", dup.Message);
    }

    [Fact]
    public async Task CrossScope_Isolation_Blocks_Other_Branch_Data()
    {
        await using var ctx = CreateDb();
        ctx.WIPBatch.Add(new WIPBatch
        {
            Id = 1, CompanyId = 10, BranchId = 1, PlantId = 1, WIPBatchNo = "WIP-C1", ProductionBatchId = 1,
            ProcessId = 1, Quantity = 10, UomId = 1, Weight = 100, StatusId = 1, ReceivedDateTime = DateTime.UtcNow, IsActive = true, IsDelete = false
        });
        ctx.WIPBatch.Add(new WIPBatch
        {
            Id = 2, CompanyId = 20, BranchId = 2, PlantId = 2, WIPBatchNo = "WIP-C2", ProductionBatchId = 2,
            ProcessId = 1, Quantity = 20, UomId = 1, Weight = 200, StatusId = 1, ReceivedDateTime = DateTime.UtcNow, IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var q = new GetAllWipBatchesQueryHandler(ctx);
        var co1 = await q.Handle(new GetAllWipBatchesQuery(BranchId: 1, PlantId: 1, CompanyId: 10), CancellationToken.None);
        Assert.Single(co1);
        Assert.Equal("WIP-C1", co1[0].WIPBatchNo);
    }

    [Fact]
    public async Task M10_ProductionQualityCheck_And_InwardQualityCheck_Stay_Isolated()
    {
        await using var ctx = CreateDb();
        ctx.QualityCheck.Add(new Domain.Entities.Core.QualityCheck
        {
            Id = 1, BranchId = 1, PlantId = 1, CheckNo = "INW-001", CheckType = "INWARD_MATERIAL",
            StatusId = 1, CheckDate = DateTime.UtcNow, IsActive = true, IsDelete = false
        });
        await ctx.SaveChangesAsync();

        var saveRes = await new SaveProductionQualityCheckCommandHandler(ctx).Handle(
            new SaveProductionQualityCheckCommand(new SaveProductionQualityCheckDto
            {
                SubjectType = "WIP", WIPBatchId = 10, InspectedQuantity = 50, InspectedWeight = 200, Remarks = "After ageing"
            }, BranchId: 1, PlantId: 1, UserId: 1), CancellationToken.None);
        Assert.True(saveRes.IsSuccess);

        var compRes = await new CompleteProductionQualityCheckCommandHandler(ctx).Handle(
            new CompleteProductionQualityCheckCommand(new CompleteProductionQualityCheckDto
            {
                QualityCheckId = saveRes.Data, OverallResult = "PASS"
            }, BranchId: 1, PlantId: 1, UserId: 1), CancellationToken.None);
        Assert.True(compRes.IsSuccess);

        var prodChecks = await new GetAllProductionQualityChecksQueryHandler(ctx)
            .Handle(new GetAllProductionQualityChecksQuery(BranchId: 1, PlantId: 1, CompanyId: 10), CancellationToken.None);
        Assert.Single(prodChecks);
        Assert.Equal("PASS", prodChecks[0].OverallResult);

        var inwardChecks = await new GetAllQualityChecksQueryHandler(ctx)
            .Handle(new GetAllQualityChecksQuery(BranchId: 1, PlantId: 1), CancellationToken.None);
        Assert.Single(inwardChecks);
        Assert.Equal("INW-001", inwardChecks[0].CheckNo);
    }
}
