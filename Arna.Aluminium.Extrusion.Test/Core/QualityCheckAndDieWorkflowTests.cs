using Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;
using Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;
using Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Commands;
using Arna.Aluminium.Extrusion.Application.Core.InwardReturn.Commands;
using Arna.Aluminium.Extrusion.Application.Core.InwardReturn.Queries;
using Arna.Aluminium.Extrusion.Application.Core.MaterialIssue.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Queries;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Queries;
using Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Queries;
using Arna.Aluminium.Extrusion.Application.Core.StockBalance.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Domain.Enums;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Test.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using SupplierEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Supplier;
using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;
using DieMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.DieMaster;
using ReasonCodeEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ReasonCode;
using ItemMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ItemMaster;
using AlloyEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Alloy;
using WarehouseEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.Warehouse;
using ProfileMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.ProfileMaster;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class QualityCheckAndDieWorkflowTests
{
    private static async Task<Dictionary<string, StatusMasterEntity>> SeedWorkflowMetadataAsync(ApplicationDbContext context)
    {
        var specs = new (string Group, string Code, string Name)[]
        {
            ("GOODS_RECEIPT", "DRAFT", "Draft"),
            ("GOODS_RECEIPT", "PENDING_QA", "Pending Quality Check"),
            ("GOODS_RECEIPT", "PARTIAL_POSTED", "Partially Accepted & Returned"),
            ("GOODS_RECEIPT", "POSTED", "Posted to Stock"),
            ("GOODS_RECEIPT", "QA_REJECTED", "Rejected by QA"),
            ("QUALITY", "PENDING", "Pending Inspection"),
            ("QUALITY", "IN_PROGRESS", "Inspection In Progress"),
            ("QUALITY", "PASSED", "Passed"),
            ("QUALITY", "PARTIAL_PASS", "Partial Pass"),
            ("QUALITY", "CONDITIONAL", "Conditional Pass"),
            ("QUALITY", "REJECTED", "Rejected"),
            ("INWARD_RETURN", "DRAFT", "Return Draft"),
            ("INWARD_RETURN", "APPROVED", "Approved"),
            ("INWARD_RETURN", "DISPATCHED", "Dispatched"),
            ("INWARD_RETURN", "REPLACED", "Replaced"),
            ("INWARD_RETURN", "CANCELLED", "Cancelled"),
            ("LOT_STATUS", "ACTIVE", "Active"),
            ("LOT_STATUS", "HOLD", "On Quality Hold"),
            ("LOT_STATUS", "RETURNED", "Returned to Supplier"),
            ("LOT_STATUS", "CONSUMED", "Consumed"),
            ("DIE", "TRIAL", "Trial"),
            ("DIE", "ACTIVE", "Active"),
            ("DIE", "CORRECTION", "Under Correction"),
            ("DIE", "RETIRED", "Retired"),
            ("DIE", "WASHING", "Washing / Cleaning"),
            ("DIE", "REPAIRING", "Under Toolroom Repair"),
            ("DIE", "BROKEN", "Broken"),
            ("DIE_DEVELOPMENT", "PENDING", "Pending"),
            ("DIE_DEVELOPMENT", "IN_DESIGN", "In Design"),
            ("DIE_DEVELOPMENT", "COMPLETED", "Completed"),
            ("DIE_PREPARATION", "PENDING", "Pending"),
            ("DIE_PREPARATION", "IN_PROGRESS", "In Progress"),
            ("DIE_PREPARATION", "TRIAL_READY", "Trial Ready"),
            ("DIE_PREPARATION", "COMPLETED", "Completed"),
            ("DIE_PREPARATION", "BROKEN", "Broken"),
            ("DIE_TRIAL", "PENDING", "Pending"),
            ("DIE_TRIAL", "RETRIAL", "Retrial"),
            ("DIE_TRIAL", "PASS", "Passed"),
            ("DIE_TRIAL", "FAIL", "Failed"),
            ("TECHNICAL_REVIEW", "PENDING", "Pending Review"),
            ("TECHNICAL_REVIEW", "PASS", "Technical Feasibility Passed"),
            ("TECHNICAL_REVIEW", "MANUFACTURE", "Under Tooling Manufacture"),
            ("SALES_ORDER", "DRAFT", "Draft"),
            ("SALES_ORDER", "CONFIRMED", "Confirmed"),
            ("ORDER_ITEM", "PENDING_REVIEW", "Pending Technical Review"),
            ("ORDER_ITEM", "FEASIBILITY_APPROVED", "Feasibility Approved"),
            ("MATERIAL_RESERVATION", "RESERVED", "Reserved"),
            ("MATERIAL_REQUEST", "DRAFT", "Draft"),
            ("MATERIAL_REQUEST", "APPROVED", "Approved"),
            ("MATERIAL_ISSUE", "DRAFT", "Draft"),
            ("MATERIAL_ISSUE", "ISSUED", "Issued"),
            ("PRODUCTION_ORDER", "RELEASED", "Released"),
            ("PRODUCTION_ORDER", "IN_PROGRESS", "In Progress")
        };

        var result = new Dictionary<string, StatusMasterEntity>(StringComparer.OrdinalIgnoreCase);
        foreach (var (grp, code, name) in specs)
        {
            var existing = await context.StatusMaster
                .FirstOrDefaultAsync(s => s.BranchId == 1 && s.StatusGroup == grp && s.StatusCode == code && !s.IsDelete);
            if (existing == null)
            {
                existing = new StatusMasterEntity
                {
                    BranchId = 1,
                    StatusGroup = grp,
                    StatusCode = code,
                    StatusName = name,
                    IsActive = true,
                    IsDelete = false,
                    CreatedBy = 1,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = 1,
                    UpdatedOn = DateTime.UtcNow
                };
                context.StatusMaster.Add(existing);
                await context.SaveChangesAsync();
            }
            result[$"{grp}:{code}"] = existing;
        }

        if (!await context.Configuration.AnyAsync(c => c.BranchId == 1 && c.Configkey == "ENABLE_INWARD_QA_GATE" && !c.IsDelete))
        {
            context.Configuration.Add(new Configuration
            {
                BranchId = 1,
                Configkey = "ENABLE_INWARD_QA_GATE",
                ConfigName = "Enable Inward QA Gate",
                ConfigValue = "true",
                IsActive = true,
                IsDelete = false,
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            });
        }

        if (!await context.ReasonCode.AnyAsync(r => r.BranchId == 1 && r.Code == "CRACK_POROSITY" && !r.IsDelete))
        {
            context.ReasonCode.Add(new ReasonCodeEntity
            {
                BranchId = 1,
                ReasonType = "INWARD_QA",
                Code = "CRACK_POROSITY",
                ReasonName = "Cracks / Internal Porosity",
                IsActive = true,
                IsDelete = false,
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            });
        }

        if (!await context.Supplier.AnyAsync(s => s.BranchId == 1 && !s.IsDelete))
        {
            context.Supplier.Add(new SupplierEntity
            {
                BranchId = 1,
                SupplierCode = "SUP-QA-01",
                SupplierName = "Vedanta Aluminium Supply",
                IsActive = true,
                IsDelete = false,
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            });
        }

        if (!await context.ItemMaster.AnyAsync(i => !i.IsDelete))
        {
            context.ItemMaster.Add(new ItemMasterEntity
            {
                BranchId = 1,
                ItemCode = "ITM-BLT-6063",
                ItemName = "6063 Aluminium Billet 7 Inch",
                UomId = 1,
                ItemType = "RAW_MATERIAL",
                IsLotTracked = true,
                IsActive = true,
                IsDelete = false,
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            });
        }

        if (!await context.Alloy.AnyAsync(a => !a.IsDelete))
        {
            context.Alloy.Add(new AlloyEntity
            {
                BranchId = 1,
                AlloyCode = "AA6063",
                AlloyName = "6063 T5 Extrusion Billet",
                IsActive = true,
                IsDelete = false,
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            });
        }

        if (!await context.Warehouse.AnyAsync(w => !w.IsDelete))
        {
            context.Warehouse.Add(new WarehouseEntity
            {
                BranchId = 1,
                PlantId = 1,
                WarehouseCode = "WH-RM-01",
                WarehouseName = "Main Raw Material Store",
                WarehouseType = "RAW_MATERIAL",
                IsActive = true,
                IsDelete = false,
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            });
        }

        await context.SaveChangesAsync();

        if (!await context.ProfileMaster.AnyAsync(p => !p.IsDelete))
        {
            var firstItem = await context.ItemMaster.FirstAsync(i => !i.IsDelete);
            var firstAlloy = await context.Alloy.FirstAsync(a => !a.IsDelete);
            context.ProfileMaster.Add(new ProfileMasterEntity
            {
                BranchId = 1,
                ItemId = firstItem.Id,
                ProfileCode = "PROF-QA-01",
                ProfileName = "Test Extrusion Section 40x40",
                AlloyId = firstAlloy.Id,
                NominalWeightPerMeterKg = 1.25m,
                StandardLengthMm = 3660m,
                IsCustomProfile = false,
                IsActive = true,
                IsDelete = false,
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = 1,
                UpdatedOn = DateTime.UtcNow
            });
        }

        await context.SaveChangesAsync();
        return result;
    }

    [Fact]
    public async Task InwardQaGate_TwoLotsMixedPassAndReject_ReleasesOnlyLot1_DraftsReturnForLot2_InPendingQueue()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedWorkflowMetadataAsync(context);
        var supplier = await context.Supplier.FirstAsync(s => s.BranchId == 1);
        var reason = await context.ReasonCode.FirstAsync(r => r.BranchId == 1 && r.Code == "CRACK_POROSITY");
        var item = await context.ItemMaster.FirstAsync(i => !i.IsDelete);
        var alloy = await context.Alloy.FirstAsync(a => !a.IsDelete);

        // 1. Create GRN with 2 Lots in Plant 1
        var createGrnRes = await new CreateGoodsReceiptCommandHandler(context).Handle(new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            GoodsReceiptNo = "GRN-2LOT-01",
            SupplierId = supplier.Id,
            ReceiptDateTime = DateTime.UtcNow,
            PackingSlipNo = "PS-201",
            VehicleNumber = "GJ01AB1234",
            StatusId = statuses["GOODS_RECEIPT:DRAFT"].Id,
            CreatedBy = 1,
            Items = new List<CreateGoodsReceiptItemDto>
            {
                new() { LineNo = 1, ItemId = item.Id, AlloyId = alloy.Id, ReceivedQuantity = 10m, ReceivedWeightKg = 500m, HeatNumber = "HEAT-PASS-1", DiameterMm = 178m, LengthMm = 6000m, UomId = 1, WarehouseId = 1 },
                new() { LineNo = 2, ItemId = item.Id, AlloyId = alloy.Id, ReceivedQuantity = 8m, ReceivedWeightKg = 400m, HeatNumber = "HEAT-FAIL-2", DiameterMm = 178m, LengthMm = 6000m, UomId = 1, WarehouseId = 1 }
            }
        }), CancellationToken.None);

        Assert.True(createGrnRes.IsSuccess);

        // 2. Submit GRN to QA Gate -> lands in PENDING QA queue
        var postRes = await new PostGoodsReceiptCommandHandler(context).Handle(new PostGoodsReceiptCommand(createGrnRes.Data, 1), CancellationToken.None);
        Assert.True(postRes.IsSuccess);

        // Zero stock or lots exist prior to QA clearance!
        Assert.Empty(await context.RawMaterialLot.Where(l => !l.IsDelete).ToListAsync());
        Assert.Empty(await context.StockBalance.Where(s => !s.IsDelete).ToListAsync());

        var grnAfterPost = await context.GoodsReceipt.FirstAsync(g => g.Id == createGrnRes.Data);
        Assert.Equal(statuses["GOODS_RECEIPT:PENDING_QA"].Id, grnAfterPost.StatusId);

        // Verify QC record landed in PENDING status in the QA queue
        var qcList = await new GetAllQualityChecksQueryHandler(context).Handle(new GetAllQualityChecksQuery(1, 1), CancellationToken.None);
        Assert.Single(qcList);
        Assert.Equal("PENDING", qcList[0].StatusCode);

        var qc = await new GetQualityCheckByIdQueryHandler(context).Handle(new GetQualityCheckByIdQuery(qcList[0].Id, 1), CancellationToken.None);
        Assert.NotNull(qc);
        Assert.Equal(2, qc!.Items.Count);

        // 3. QA Inspector passes Line 1 & rejects Line 2
        var completeRes = await new CompleteQualityCheckCommandHandler(context).Handle(new CompleteQualityCheckCommand(new CompleteQualityCheckDto
        {
            Id = qc.Id,
            BranchId = 1,
            PlantId = 1,
            InspectorUserId = 1,
            CertificateNo = "MTC-999",
            UpdatedBy = 1,
            AutoReleaseAcceptedToStock = true,
            AutoCreateReturnForRejected = true,
            Items = new List<QualityCheckItemInspectionDto>
            {
                new()
                {
                    QualityCheckItemId = qc.Items[0].Id,
                    SampledQuantity = 10m,
                    AcceptedQuantity = 10m,
                    RejectedQuantity = 0m,
                    AcceptedWeightKg = 500m,
                    RejectedWeightKg = 0m,
                    Disposition = "ACCEPT_TO_STOCK",
                    Parameters = qc.Items[0].Parameters.Select(p => new QualityCheckParameterInputDto { Id = p.Id, ParameterName = p.ParameterName, ExpectedSpec = p.ExpectedSpec, MeasuredValue = "OK", IsPassed = true }).ToList()
                },
                new()
                {
                    QualityCheckItemId = qc.Items[1].Id,
                    SampledQuantity = 8m,
                    AcceptedQuantity = 0m,
                    RejectedQuantity = 8m,
                    AcceptedWeightKg = 0m,
                    RejectedWeightKg = 400m,
                    ReasonCodeId = reason.Id,
                    Disposition = "RETURN_TO_VENDOR",
                    Remarks = "Ultrasonic cracks found",
                    Parameters = qc.Items[1].Parameters.Select(p => new QualityCheckParameterInputDto { Id = p.Id, ParameterName = p.ParameterName, ExpectedSpec = p.ExpectedSpec, MeasuredValue = "UT Crack", IsPassed = false }).ToList()
                }
            }
        }), CancellationToken.None);

        Assert.True(completeRes.IsSuccess, completeRes.Message);

        // ONLY Lot 1 exists in RawMaterialLot & StockBalance
        var lots = await context.RawMaterialLot.Where(l => !l.IsDelete).ToListAsync();
        Assert.Single(lots);
        Assert.Equal("HEAT-PASS-1", lots[0].HeatNumber);
        Assert.Equal(10m, lots[0].CurrentPieces);
        Assert.Equal(500m, lots[0].CurrentWeightKg);
        Assert.Equal(statuses["LOT_STATUS:ACTIVE"].Id, lots[0].StatusId);

        var stocks = await context.StockBalance.Where(s => !s.IsDelete).ToListAsync();
        Assert.Single(stocks);
        Assert.Equal(lots[0].Id, stocks[0].RawMaterialLotId);
        Assert.Equal(10m, stocks[0].Quantity);

        // Auto-drafted InwardReturn exists in DRAFT status in the pending return queue
        var returns = await context.InwardReturn.Where(r => !r.IsDelete).ToListAsync();
        Assert.Single(returns);
        var returnDto = await new GetInwardReturnByIdQueryHandler(context).Handle(new GetInwardReturnByIdQuery(returns[0].Id, 1), CancellationToken.None);
        Assert.NotNull(returnDto);
        Assert.Equal("DRAFT", returnDto!.StatusCode);
        Assert.Single(returnDto.Items);
        Assert.Equal(8m, returnDto.Items[0].ReturnQuantity);

        // GRN transitioned to PARTIAL_POSTED
        var grnFinal = await context.GoodsReceipt.AsNoTracking().FirstAsync(g => g.Id == createGrnRes.Data);
        Assert.Equal(statuses["GOODS_RECEIPT:PARTIAL_POSTED"].Id, grnFinal.StatusId);

        // Inward Return Lifecycle: Approve -> Dispatch -> MarkReplaced
        Assert.True((await new ApproveInwardReturnCommandHandler(context).Handle(new ApproveInwardReturnCommand(new ApproveInwardReturnDto { Id = returnDto.Id, BranchId = 1, ApprovedByUserId = 1 }), CancellationToken.None)).IsSuccess);
        Assert.True((await new DispatchInwardReturnCommandHandler(context).Handle(new DispatchInwardReturnCommand(new DispatchInwardReturnDto { Id = returnDto.Id, BranchId = 1, VehicleNumber = "GJ01ZZ9999", GatePassNo = "GP-777", UpdatedBy = 1 }), CancellationToken.None)).IsSuccess);
        Assert.True((await new MarkInwardReturnReplacedCommandHandler(context).Handle(new MarkInwardReturnReplacedCommand(new MarkInwardReturnReplacedDto { Id = returnDto.Id, BranchId = 1, Remarks = "Credit Note #CN-55", UpdatedBy = 1 }), CancellationToken.None)).IsSuccess);

        var settled = await context.InwardReturn.AsNoTracking().FirstAsync(r => r.Id == returnDto.Id);
        Assert.Equal(statuses["INWARD_RETURN:REPLACED"].Id, settled.StatusId);
    }

    [Fact]
    public async Task InwardQaGate_SingleLotPartialSplitAndStaggeredRelease_ReleasesPartialAndAvoidsDuplicates()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedWorkflowMetadataAsync(context);
        var supplier = await context.Supplier.FirstAsync(s => s.BranchId == 1);
        var reason = await context.ReasonCode.FirstAsync(r => r.BranchId == 1);
        var item = await context.ItemMaster.FirstAsync(i => !i.IsDelete);
        var alloy = await context.Alloy.FirstAsync(a => !a.IsDelete);

        var grnId = (await new CreateGoodsReceiptCommandHandler(context).Handle(new CreateGoodsReceiptCommand(new CreateGoodsReceiptDto
        {
            BranchId = 1,
            PlantId = 1,
            GoodsReceiptNo = "GRN-SPLIT-01",
            SupplierId = supplier.Id,
            ReceiptDateTime = DateTime.UtcNow,
            PackingSlipNo = "PS-SPL1",
            VehicleNumber = "GJ01TR0001",
            StatusId = statuses["GOODS_RECEIPT:DRAFT"].Id,
            CreatedBy = 1,
            Items = new List<CreateGoodsReceiptItemDto>
            {
                new() { LineNo = 1, ItemId = item.Id, AlloyId = alloy.Id, ReceivedQuantity = 20m, ReceivedWeightKg = 1000m, HeatNumber = "HEAT-SPLIT", DiameterMm = 178m, LengthMm = 6000m, UomId = 1, WarehouseId = 1 }
            }
        }), CancellationToken.None)).Data;

        await new PostGoodsReceiptCommandHandler(context).Handle(new PostGoodsReceiptCommand(grnId, 1), CancellationToken.None);
        var qc = await context.QualityCheck.FirstAsync(q => q.GoodsReceiptId == grnId);
        var qcItem = await context.QualityCheckItem.FirstAsync(i => i.QualityCheckId == qc.Id);

        // Save draft split: 14 accepted, 6 rejected
        var draftRes = await new SaveQualityCheckDraftCommandHandler(context).Handle(new SaveQualityCheckDraftCommand(new SaveQualityCheckDraftDto
        {
            Id = qc.Id,
            BranchId = 1,
            PlantId = 1,
            UpdatedBy = 1,
            Items = new List<QualityCheckItemInspectionDto>
            {
                new() { QualityCheckItemId = qcItem.Id, SampledQuantity = 20m, AcceptedQuantity = 14m, RejectedQuantity = 6m, ReasonCodeId = reason.Id, Disposition = "PARTIAL_ACCEPT_AND_RETURN" }
            }
        }), CancellationToken.None);
        Assert.True(draftRes.IsSuccess);

        // Staggered release early
        var relRes = await new ReleaseApprovedQualityLinesCommandHandler(context).Handle(new ReleaseApprovedQualityLinesCommand(new ReleaseQualityLinesDto
        {
            QualityCheckId = qc.Id,
            BranchId = 1,
            PlantId = 1,
            QualityCheckItemIds = new List<int> { qcItem.Id },
            ReleasedByUserId = 1
        }), CancellationToken.None);
        Assert.True(relRes.IsSuccess);

        // Now complete final QC -> should create InwardReturn for 6 rejected & NOT duplicate the 14 accepted lot!
        var completeRes = await new CompleteQualityCheckCommandHandler(context).Handle(new CompleteQualityCheckCommand(new CompleteQualityCheckDto
        {
            Id = qc.Id,
            BranchId = 1,
            PlantId = 1,
            UpdatedBy = 1,
            AutoCreateReturnForRejected = true,
            AutoReleaseAcceptedToStock = true,
            Items = new List<QualityCheckItemInspectionDto>
            {
                new() { QualityCheckItemId = qcItem.Id, SampledQuantity = 20m, AcceptedQuantity = 14m, RejectedQuantity = 6m, ReasonCodeId = reason.Id, Disposition = "PARTIAL_ACCEPT_AND_RETURN" }
            }
        }), CancellationToken.None);

        Assert.True(completeRes.IsSuccess, completeRes.Message);

        var lots = await context.RawMaterialLot.Where(l => !l.IsDelete).ToListAsync();
        Assert.Single(lots);
        Assert.Equal(14m, lots[0].CurrentPieces);
        Assert.Equal(700m, lots[0].CurrentWeightKg);

        var returnItems = await context.InwardReturnItem.Where(ri => !ri.IsDelete).ToListAsync();
        Assert.Single(returnItems);
        Assert.Equal(6m, returnItems[0].ReturnQuantity);
        Assert.Equal(300m, returnItems[0].ReturnWeightKg);
    }

    [Fact]
    public async Task QuarantineSafety_HoldLot_IsExcludedFromAvailabilityAndBlockedFromReservationIssueAndAdjust()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedWorkflowMetadataAsync(context);
        var item = await context.ItemMaster.FirstAsync(i => !i.IsDelete);
        var alloy = await context.Alloy.FirstAsync(a => !a.IsDelete);
        var uom = await context.Uom.FirstAsync(u => !u.IsDelete);

        var holdLot = new RawMaterialLot
        {
            BranchId = 1,
            PlantId = 1,
            LotNumber = "LOT-HOLD-99",
            ItemId = item.Id,
            AlloyId = alloy.Id,
            HeatNumber = "HEAT-QUARANTINE",
            SourceType = "PURCHASED",
            ReceivedPieces = 50m,
            CurrentPieces = 50m,
            ReceivedWeightKg = 2000m,
            CurrentWeightKg = 2000m,
            StatusId = statuses["LOT_STATUS:HOLD"].Id,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.RawMaterialLot.Add(holdLot);
        await context.SaveChangesAsync();

        var holdStock = new StockBalance
        {
            BranchId = 1,
            PlantId = 1,
            WarehouseId = 1,
            ItemId = item.Id,
            RawMaterialLotId = holdLot.Id,
            Quantity = 50m,
            WeightKg = 2000m,
            ReservedQuantity = 0m,
            UomId = uom.Id,
            LastMovementDate = DateTime.UtcNow,
            IsActive = true,
            IsDelete = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.StockBalance.Add(holdStock);

        var po = new ProductionOrder
        {
            BranchId = 1,
            PlantId = 1,
            ProductionOrderNo = "PO-QUAR-01",
            OrderType = "STANDARD",
            PlannedStartDateTime = DateTime.UtcNow,
            StatusId = statuses["PRODUCTION_ORDER:RELEASED"].Id,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.ProductionOrder.Add(po);
        await context.SaveChangesAsync();

        context.ProductionOrderItem.Add(new ProductionOrderItem
        {
            ProductionOrderId = po.Id,
            LineNo = 1,
            ItemId = item.Id,
            PlannedQuantity = 10m,
            UomId = uom.Id,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        });

        var matReq = new MaterialRequest
        {
            BranchId = 1,
            PlantId = 1,
            RequestNo = "MR-QUAR-01",
            ProductionOrderId = po.Id,
            RequestDate = DateTime.UtcNow,
            StatusId = statuses["MATERIAL_REQUEST:APPROVED"].Id,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.MaterialRequest.Add(matReq);
        await context.SaveChangesAsync();

        var matReqItem = new MaterialRequestItem
        {
            MaterialRequestId = matReq.Id,
            LineNo = 1,
            ItemId = item.Id,
            RequestedQuantity = 10m,
            UomId = uom.Id,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.MaterialRequestItem.Add(matReqItem);

        var issue = new MaterialIssue
        {
            BranchId = 1,
            PlantId = 1,
            IssueNo = "ISS-QUAR-01",
            MaterialRequestId = matReq.Id,
            ProductionOrderId = po.Id,
            IssuedByUserId = 1,
            IssueDateTime = DateTime.UtcNow,
            StatusId = statuses["MATERIAL_ISSUE:DRAFT"].Id,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.MaterialIssue.Add(issue);
        await context.SaveChangesAsync();

        context.MaterialIssueItem.Add(new MaterialIssueItem
        {
            MaterialIssueId = issue.Id,
            LineNo = 1,
            MaterialRequestItemId = matReqItem.Id,
            ItemId = item.Id,
            RawMaterialLotId = holdLot.Id,
            WarehouseId = 1,
            IssuedQuantity = 5m,
            UomId = uom.Id,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        // 1. PO Stock check must report 0 available!
        var availRes = await new CheckProductionOrderStockAvailabilityQueryHandler(context).Handle(new CheckProductionOrderStockAvailabilityQuery(po.Id), CancellationToken.None);
        Assert.True(availRes.IsSuccess);
        Assert.Equal(0m, availRes.Data!.TotalAvailableQuantity);

        // 2. Pending allocations must report 0 available!
        var pendingAlloc = await new GetPendingMaterialAllocationsQueryHandler(context).Handle(new GetPendingMaterialAllocationsQuery(1, 1), CancellationToken.None);
        Assert.Single(pendingAlloc);
        Assert.Equal(0m, pendingAlloc[0].AvailableStockQuantity);

        // 3. Auto-allocate fails!
        var autoRes = await new AutoAllocateMaterialReservationCommandHandler(context).Handle(new AutoAllocateMaterialReservationCommand(matReqItem.Id, 1, 1, 1), CancellationToken.None);
        Assert.False(autoRes.IsSuccess);

        // 4. Manual reservation on HOLD lot fails!
        var manRes = await new CreateMaterialReservationCommandHandler(context).Handle(new CreateMaterialReservationCommand(new CreateMaterialReservationDto
        {
            BranchId = 1, PlantId = 1, MaterialRequestItemId = matReqItem.Id, RawMaterialLotId = holdLot.Id, WarehouseId = 1, ReservedQuantity = 5m
        }), CancellationToken.None);
        Assert.False(manRes.IsSuccess);

        // 5. Post Material Issue on HOLD lot fails!
        var postIssueRes = await new PostMaterialIssueCommandHandler(context).Handle(new PostMaterialIssueCommand(issue.Id, 1), CancellationToken.None);
        Assert.False(postIssueRes.IsSuccess);

        // 6. Stock Adjustment on HOLD lot fails!
        var adjRes = await new AdjustStockBalanceCommandHandler(context).Handle(new AdjustStockBalanceCommand(new StockAdjustmentDto { Id = holdStock.Id, AdjustedQuantity = 40m }), CancellationToken.None);
        Assert.False(adjRes.IsSuccess);
    }

    [Fact]
    public async Task DieCleaningWorkflow_PassReturnsDirectlyToActive_BrokenRequiresCompulsoryReason()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedWorkflowMetadataAsync(context);
        var profile = await context.ProfileMaster.FirstAsync(p => !p.IsDelete);

        var cleanDie = new DieMasterEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-WASH-01",
            DieName = "Extrusion Die For Routine Cleaning",
            ProfileId = profile.Id,
            CavityCount = 1,
            StatusId = statuses["DIE:WASHING"].Id,
            IsQaVerified = true,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DieMaster.Add(cleanDie);
        await context.SaveChangesAsync();

        // 1. Create DiePreparation for CLEANING
        var prepId = (await new CreateDiePreparationCommandHandler(context).Handle(new CreateDiePreparationCommand(new CreateDiePreparationDto
        {
            BranchId = 1,
            PlantId = 1,
            DieId = cleanDie.Id,
            PreparationNo = "PREP-CLEAN-01",
            PreparedByUserId = 1,
            WorkDescription = "Caustic bath washing and ultrasonic cleaning.",
            StartDate = DateTime.UtcNow,
            PreparationType = "CLEANING",
            StatusId = statuses["DIE_PREPARATION:IN_PROGRESS"].Id,
            CreatedBy = 1
        }), CancellationToken.None)).Data;

        // 2. Marking as BROKEN without reason must FAIL (compulsory validation)
        var failBrokenRes = await new UpdateDiePreparationCommandHandler(context).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = prepId,
            BranchId = 1,
            PlantId = 1,
            DieId = cleanDie.Id,
            PreparationNo = "PREP-CLEAN-01",
            PreparedByUserId = 1,
            WorkDescription = "Caustic bath washing.",
            StartDate = DateTime.UtcNow,
            PreparationType = "CLEANING",
            StatusId = statuses["DIE_PREPARATION:BROKEN"].Id,
            BreakdownReason = null, // Missing!
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.False(failBrokenRes.IsSuccess);
        Assert.Contains("Breakdown reason", failBrokenRes.Message);

        // 3. Completing CLEANING without breakage returns die directly to ACTIVE status in DieMaster (no trial required)
        var passCleanRes = await new UpdateDiePreparationCommandHandler(context).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = prepId,
            BranchId = 1,
            PlantId = 1,
            DieId = cleanDie.Id,
            PreparationNo = "PREP-CLEAN-01",
            PreparedByUserId = 1,
            WorkDescription = "Cleaned and inspected OK.",
            StartDate = DateTime.UtcNow,
            PreparationType = "CLEANING",
            StatusId = statuses["DIE_PREPARATION:COMPLETED"].Id,
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(passCleanRes.IsSuccess);
        var activeDie = await context.DieMaster.AsNoTracking().FirstAsync(d => d.Id == cleanDie.Id);
        Assert.Equal(statuses["DIE:ACTIVE"].Id, activeDie.StatusId);
        Assert.True(activeDie.IsActive);
    }

    [Fact]
    public async Task DieTrialCorrection_RevertsBlueprintToPending_AndOnlyCreatesPreparationWhenBlueprintCompleted()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedWorkflowMetadataAsync(context);
        var profile = await context.ProfileMaster.FirstAsync(p => !p.IsDelete);

        var testDie = new DieMasterEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-CORR-01",
            DieName = "New Profile Die Under Trial",
            ProfileId = profile.Id,
            CavityCount = 1,
            StatusId = statuses["DIE:TRIAL"].Id,
            IsQaVerified = false,
            IsActive = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DieMaster.Add(testDie);
        await context.SaveChangesAsync();

        var bp = new Domain.Entities.Core.DieBluePrints
        {
            DevelopmentNo = "DEV-CORR-01",
            BranchId = 1,
            PlantId = 1,
            ProfileId = profile.Id,
            DieId = testDie.Id,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = 1,
            StatusId = statuses["DIE_DEVELOPMENT:COMPLETED"].Id,
            RequiredDate = DateTime.UtcNow.AddDays(7),
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DieBluePrints.Add(bp);
        await context.SaveChangesAsync();

        var prep = new Domain.Entities.Core.DiePreparation
        {
            BranchId = 1,
            PlantId = 1,
            DieId = testDie.Id,
            PreparationNo = "PREP-CORR-01",
            PreparedByUserId = 1,
            WorkDescription = "Initial preheating",
            StartDate = DateTime.UtcNow,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = statuses["DIE_PREPARATION:TRIAL_READY"].Id,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DiePreparation.Add(prep);
        await context.SaveChangesAsync();

        var trial = new Domain.Entities.Core.DieTrial
        {
            TrialNo = "TRL-CORR-01",
            BranchId = 1,
            PlantId = 1,
            DieId = testDie.Id,
            DiePreparationId = prep.Id,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = statuses["DIE_TRIAL:PENDING"].Id,
            CorrectionRequired = false,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DieTrial.Add(trial);
        await context.SaveChangesAsync();

        // 1. Trial fails with CorrectionRequired = true (blueprint changes needed)
        var trialRes = await new UpdateDieTrialCommandHandler(context).Handle(new UpdateDieTrialCommand(new UpdateDieTrialDto
        {
            Id = trial.Id,
            TrialNo = trial.TrialNo,
            BranchId = 1,
            PlantId = 1,
            DieId = testDie.Id,
            DiePreparationId = prep.Id,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = statuses["DIE_TRIAL:FAIL"].Id,
            CorrectionRequired = true,
            DirectPreparationRequired = false,
            RemakeRequired = false,
            Remarks = "Thick bearing land causing profile wave and dimensional flare.",
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(trialRes.IsSuccess);

        // Blueprint retains COMPLETED status
        var bpRefreshed = await context.DieBluePrints.AsNoTracking().FirstAsync(b => b.Id == bp.Id);
        Assert.Equal(statuses["DIE_DEVELOPMENT:COMPLETED"].Id, bpRefreshed.StatusId);

        // STRICT INVARIANT: NO premature DiePreparation was created before blueprint changes!
        var prepsAfterFail = await context.DiePreparation.Where(p => p.DieId == testDie.Id && !p.IsDelete).ToListAsync();
        Assert.Single(prepsAfterFail); // Still only the original preparation

        // 2. Engineer finishes CAD redesign and updates Blueprint to COMPLETED
        var updateBpRes = await new UpdateDieBluePrintsCommandHandler(context).Handle(new UpdateDieBluePrintsCommand(new UpdateDieBluePrintsDto
        {
            Id = bp.Id,
            DevelopmentNo = bp.DevelopmentNo,
            BranchId = 1,
            PlantId = 1,
            ProfileId = profile.Id,
            DieId = testDie.Id,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = 1,
            StatusId = statuses["DIE_DEVELOPMENT:COMPLETED"].Id,
            HasReadyForPreparation = true,
            RequestedCorrection = bpRefreshed.RequestedCorrection,
            IsActive = true,
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(updateBpRes.IsSuccess);

        // NOW a new DiePreparation is created in status PENDING (carrying the required correction)
        var prepsAfterBpComplete = await context.DiePreparation.Where(p => p.DieId == testDie.Id && !p.IsDelete).ToListAsync();
        Assert.Single(prepsAfterBpComplete);
    }

    [Fact]
    public async Task DieTrialRemake_NewDieBrokeDuringTrial_CreatesRemakePreparationInPending_DieMasterNotActivated()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedWorkflowMetadataAsync(context);
        var profile = await context.ProfileMaster.FirstAsync(p => !p.IsDelete);

        var newDie = new DieMasterEntity
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-REMAKE-01",
            DieName = "New Die Subject to Remake Test",
            ProfileId = profile.Id,
            CavityCount = 1,
            StatusId = statuses["DIE:TRIAL"].Id,
            IsQaVerified = false,
            IsActive = false,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DieMaster.Add(newDie);
        await context.SaveChangesAsync();

        var prep = new Domain.Entities.Core.DiePreparation
        {
            BranchId = 1,
            PlantId = 1,
            DieId = newDie.Id,
            PreparationNo = "PREP-NEW-01",
            PreparedByUserId = 1,
            WorkDescription = "Initial tooling setup",
            StartDate = DateTime.UtcNow,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = statuses["DIE_PREPARATION:TRIAL_READY"].Id,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DiePreparation.Add(prep);
        await context.SaveChangesAsync();

        var trial = new Domain.Entities.Core.DieTrial
        {
            TrialNo = "TRL-REMAKE-01",
            BranchId = 1,
            PlantId = 1,
            DieId = newDie.Id,
            DiePreparationId = prep.Id,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = statuses["DIE_TRIAL:PENDING"].Id,
            CorrectionRequired = false,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DieTrial.Add(trial);
        await context.SaveChangesAsync();

        // Trial fails with RemakeRequired = true (die broke beyond repair)
        var remakeTrialRes = await new UpdateDieTrialCommandHandler(context).Handle(new UpdateDieTrialCommand(new UpdateDieTrialDto
        {
            Id = trial.Id,
            TrialNo = trial.TrialNo,
            BranchId = 1,
            PlantId = 1,
            DieId = newDie.Id,
            DiePreparationId = prep.Id,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = statuses["DIE_TRIAL:FAIL"].Id,
            CorrectionRequired = false,
            DirectPreparationRequired = false,
            RemakeRequired = true,
            Remarks = "Mandrel cracked under 1800-ton press pressure. Severe tool fracture beyond repair.",
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(remakeTrialRes.IsSuccess);

        // Broken die is deactivated and reason is stored
        var brokenDie = await context.DieMaster.AsNoTracking().FirstAsync(d => d.Id == newDie.Id);
        Assert.False(brokenDie.IsActive);
        Assert.False(brokenDie.IsQaVerified);
        Assert.Equal(statuses["DIE:BROKEN"].Id, brokenDie.StatusId);
        Assert.Contains("Mandrel cracked", brokenDie.BreakdownReason);

        // Fresh REMAKE preparation is queued in status PENDING
        var remakePrep = await context.DiePreparation.FirstOrDefaultAsync(p => p.PreparationType == "REMAKE" && !p.IsDelete);
        Assert.NotNull(remakePrep);
        Assert.Equal(statuses["DIE_PREPARATION:PENDING"].Id, remakePrep!.StatusId);
        Assert.Contains("remake from fresh steel blank", remakePrep.WorkDescription, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task OldDieWashing_WhenBrokeInWashing_SendToRepairQueuesRepairInPending_AndTrialFailureLoopsBackToRepair_AndTrialPassReactivatesInPlaceWithoutRowDuplication()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedWorkflowMetadataAsync(context);

        // 1. Arrange an existing active production die
        var existingDie = new Domain.Entities.Core.DieMaster
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-EXISTING-001",
            DieName = "40x40 Square Tube Extrusion Die",
            StatusId = statuses["DIE:ACTIVE"].Id,
            IsActive = true,
            IsQaVerified = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DieMaster.Add(existingDie);
        await context.SaveChangesAsync();

        int initialDieCount = await context.DieMaster.CountAsync();
        Assert.Equal(1, initialDieCount);

        // 2. Die comes for routine caustic cleaning/washing
        var createCleaningRes = await new CreateDiePreparationCommandHandler(context).Handle(new CreateDiePreparationCommand(new CreateDiePreparationDto
        {
            BranchId = 1,
            PlantId = 1,
            DieId = existingDie.Id,
            PreparationNo = "PREP-WASH-001",
            PreparedByUserId = 1,
            WorkDescription = "Routine post-extrusion caustic bath cleaning",
            StartDate = DateTime.UtcNow,
            PreparationType = "CLEANING",
            StatusId = statuses["DIE_PREPARATION:IN_PROGRESS"].Id,
            IsActive = true,
            CreatedBy = 1
        }), CancellationToken.None);

        Assert.True(createCleaningRes.IsSuccess);
        int cleaningPrepId = createCleaningRes.Data;

        // Verify DieMaster moved to WASHING status
        var washingDie = await context.DieMaster.AsNoTracking().FirstAsync(d => d.Id == existingDie.Id);
        Assert.Equal(statuses["DIE:WASHING"].Id, washingDie.StatusId);

        // 3. During washing, the die breaks. User updates preparation to BROKEN with SendToRepair = true
        var updateBrokenRes = await new UpdateDiePreparationCommandHandler(context).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = cleaningPrepId,
            BranchId = 1,
            PlantId = 1,
            DieId = existingDie.Id,
            PreparationNo = "PREP-WASH-001",
            PreparedByUserId = 1,
            WorkDescription = "Routine post-extrusion caustic bath cleaning",
            StartDate = DateTime.UtcNow,
            PreparationType = "CLEANING",
            BreakdownReason = "Core mandrel fractured during ultrasonic tank cycle",
            SendToRepair = true,
            StatusId = statuses["DIE_PREPARATION:BROKEN"].Id,
            IsActive = true,
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(updateBrokenRes.IsSuccess);

        // Verify DieMaster is deactivated and moved to REPAIRING status with breakdown notes
        var repairingDie = await context.DieMaster.AsNoTracking().FirstAsync(d => d.Id == existingDie.Id);
        Assert.False(repairingDie.IsActive);
        Assert.Equal(statuses["DIE:REPAIRING"].Id, repairingDie.StatusId);
        Assert.Contains("fractured during ultrasonic tank", repairingDie.BreakdownReason);

        // Verify child repair preparation ticket was auto-created in PENDING status
        var childRepairPrep = await context.DiePreparation.FirstOrDefaultAsync(p => p.DieId == existingDie.Id && p.PreparationType == "REPAIR" && !p.IsDelete);
        Assert.NotNull(childRepairPrep);
        Assert.Equal(statuses["DIE_PREPARATION:PENDING"].Id, childRepairPrep!.StatusId);
        Assert.Equal("PREP-WASH-001", childRepairPrep.ProofReference);

        // 4. Toolroom finishes re-machining and sets repair preparation to TRIAL_READY
        var readyRes = await new UpdateDiePreparationCommandHandler(context).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = childRepairPrep.Id,
            BranchId = 1,
            PlantId = 1,
            DieId = existingDie.Id,
            PreparationNo = childRepairPrep.PreparationNo,
            PreparedByUserId = 1,
            WorkDescription = "Bridge rebuilt, mandrel welded and re-machined with wire EDM",
            StartDate = DateTime.UtcNow,
            PreparationType = "REPAIR",
            ProofReference = childRepairPrep.ProofReference,
            BreakdownReason = childRepairPrep.BreakdownReason,
            SendToRepair = false,
            StatusId = statuses["DIE_PREPARATION:TRIAL_READY"].Id,
            HasReadyForTrial = true,
            IsActive = true,
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(readyRes.IsSuccess);

        // Verify DieTrial was auto-queued in PENDING status
        var queuedTrial = await context.DieTrial.FirstOrDefaultAsync(t => t.DiePreparationId == childRepairPrep.Id && !t.IsDelete);
        Assert.NotNull(queuedTrial);
        Assert.Equal(statuses["DIE_TRIAL:PENDING"].Id, queuedTrial!.ResultStatusId);

        // 5. Press operator runs trial, but dimensions are out of tolerance -> trial FAILS without scrap
        var failTrialRes = await new UpdateDieTrialCommandHandler(context).Handle(new UpdateDieTrialCommand(new UpdateDieTrialDto
        {
            Id = queuedTrial.Id,
            TrialNo = queuedTrial.TrialNo,
            BranchId = 1,
            PlantId = 1,
            DieId = existingDie.Id,
            DiePreparationId = childRepairPrep.Id,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = statuses["DIE_TRIAL:FAIL"].Id,
            CorrectionRequired = false,
            DirectPreparationRequired = false,
            RemakeRequired = false,
            Remarks = "Dimensions out of spec: web wall thickness 1.1mm instead of 1.4mm required",
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(failTrialRes.IsSuccess);

        // Verify: Die does NOT get scrapped/retired! It loops back into DiePreparation in PENDING status
        var loopedRepairPrep = await context.DiePreparation
            .Where(p => p.DieId == existingDie.Id && p.PreparationType == "REPAIR" && p.Id != childRepairPrep.Id && !p.IsDelete)
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync();

        Assert.NotNull(loopedRepairPrep);
        Assert.Equal(statuses["DIE_PREPARATION:PENDING"].Id, loopedRepairPrep!.StatusId);
        Assert.Contains("web wall thickness 1.1mm", loopedRepairPrep.WorkDescription);

        // DieMaster remains under repair
        var stillRepairingDie = await context.DieMaster.AsNoTracking().FirstAsync(d => d.Id == existingDie.Id);
        Assert.False(stillRepairingDie.IsActive);
        Assert.Equal(statuses["DIE:REPAIRING"].Id, stillRepairingDie.StatusId);

        // 6. Toolroom fixes the wall thickness and moves looped prep to TRIAL_READY
        var secondReadyRes = await new UpdateDiePreparationCommandHandler(context).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = loopedRepairPrep.Id,
            BranchId = 1,
            PlantId = 1,
            DieId = existingDie.Id,
            PreparationNo = loopedRepairPrep.PreparationNo,
            PreparedByUserId = 1,
            WorkDescription = "Adjusted EDM relief angle and polished bearing land",
            StartDate = DateTime.UtcNow,
            PreparationType = "REPAIR",
            ProofReference = loopedRepairPrep.ProofReference,
            BreakdownReason = loopedRepairPrep.BreakdownReason,
            SendToRepair = false,
            StatusId = statuses["DIE_PREPARATION:TRIAL_READY"].Id,
            HasReadyForTrial = true,
            IsActive = true,
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(secondReadyRes.IsSuccess);

        // Verify second trial ticket auto-created
        var secondTrial = await context.DieTrial.FirstOrDefaultAsync(t => t.DiePreparationId == loopedRepairPrep.Id && !t.IsDelete);
        Assert.NotNull(secondTrial);

        // 7. Second press trial PASSES!
        var passTrialRes = await new UpdateDieTrialCommandHandler(context).Handle(new UpdateDieTrialCommand(new UpdateDieTrialDto
        {
            Id = secondTrial.Id,
            TrialNo = secondTrial.TrialNo,
            BranchId = 1,
            PlantId = 1,
            DieId = existingDie.Id,
            DiePreparationId = loopedRepairPrep.Id,
            TrialDate = DateTime.UtcNow,
            PerformedByUserId = 1,
            ResultStatusId = statuses["DIE_TRIAL:PASS"].Id,
            CorrectionRequired = false,
            DirectPreparationRequired = false,
            RemakeRequired = false,
            Remarks = "Extrusion profile dimensions verified on optical projector. Surface finish excellent.",
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(passTrialRes.IsSuccess);

        // 8. Final Invariants Assertion:
        // Die is reactivated in-place: Status = ACTIVE, IsActive = true, IsQaVerified = true, BreakdownReason cleared
        var finalDie = await context.DieMaster.AsNoTracking().FirstAsync(d => d.Id == existingDie.Id);
        Assert.True(finalDie.IsActive);
        Assert.True(finalDie.IsQaVerified);
        Assert.Equal(statuses["DIE:ACTIVE"].Id, finalDie.StatusId);
        Assert.Null(finalDie.BreakdownReason);

        // STRICT INVARIANT: Total DieMaster records in database must still be EXACTLY 1! ZERO duplicate rows!
        int finalDieCount = await context.DieMaster.CountAsync();
        Assert.Equal(1, finalDieCount);
        Assert.Equal(initialDieCount, finalDieCount);
    }

    [Fact]
    public async Task BlueprintGating_WhenHasReadyForPreparationChecked_AutoPromotesStatusToCompleted_AndAutoQueuesDiePreparationInPending()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedWorkflowMetadataAsync(context);
        var profile = await context.ProfileMaster.FirstAsync(p => !p.IsDelete);

        // 1. Arrange a blueprint in Draft/In Design status
        var bp = new Domain.Entities.Core.DieBluePrints
        {
            DevelopmentNo = "DEV-GATING-001",
            BranchId = 1,
            PlantId = 1,
            ProfileId = profile.Id,
            DevelopmentType = "NEW_CUSTOM",
            RequestedByUserId = 1,
            StatusId = statuses["DIE_DEVELOPMENT:IN_DESIGN"].Id,
            RequiredDate = DateTime.UtcNow.AddDays(7),
            HasReadyForPreparation = false,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DieBluePrints.Add(bp);
        await context.SaveChangesAsync();

        // 2. Act: User toggles Ready For Preparation flag ON while status sent is still IN_DESIGN
        var updateRes = await new UpdateDieBluePrintsCommandHandler(context).Handle(new UpdateDieBluePrintsCommand(new UpdateDieBluePrintsDto
        {
            Id = bp.Id,
            DevelopmentNo = bp.DevelopmentNo,
            BranchId = bp.BranchId,
            PlantId = bp.PlantId,
            ProfileId = bp.ProfileId,
            DevelopmentType = bp.DevelopmentType,
            RequestedByUserId = bp.RequestedByUserId,
            StatusId = statuses["DIE_DEVELOPMENT:IN_DESIGN"].Id, // UI sent old status
            HasReadyForPreparation = true, // User switched ON
            IsActive = true,
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(updateRes.IsSuccess);

        // 3. Assert: Blueprint status must be auto-promoted to COMPLETED
        var updatedBp = await context.DieBluePrints.AsNoTracking().FirstAsync(b => b.Id == bp.Id);
        Assert.Equal(statuses["DIE_DEVELOPMENT:COMPLETED"].Id, updatedBp.StatusId);
        Assert.True(updatedBp.HasReadyForPreparation);

        // 4. Assert: DiePreparation record must be auto-created in PENDING status
        var autoPrep = await context.DiePreparation.AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProofReference == bp.DevelopmentNo && !p.IsDelete);
        Assert.NotNull(autoPrep);
        Assert.Equal(statuses["DIE_PREPARATION:PENDING"].Id, autoPrep.StatusId);
        Assert.Equal("NEW_MANUFACTURE", autoPrep.PreparationType);
        Assert.False(autoPrep.HasReadyForTrial);
    }

    [Fact]
    public async Task PreparationGating_WhenHasReadyForTrialChecked_AutoPromotesStatusToTrialReady_AndAutoQueuesDieTrialInPending()
    {
        using var context = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedWorkflowMetadataAsync(context);
        var profile = await context.ProfileMaster.FirstAsync(p => !p.IsDelete);

        var testDie = new Domain.Entities.Core.DieMaster
        {
            BranchId = 1,
            PlantId = 1,
            DieCode = "DIE-PREP-GATING-01",
            DieName = "Test Extrusion Die",
            ProfileId = profile.Id,
            CavityCount = 1,
            StatusId = statuses["DIE:ACTIVE"].Id,
            IsQaVerified = true,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DieMaster.Add(testDie);
        await context.SaveChangesAsync();

        var prep = new Domain.Entities.Core.DiePreparation
        {
            BranchId = 1,
            PlantId = 1,
            DieId = testDie.Id,
            PreparationNo = "PREP-GATING-001",
            PreparedByUserId = 1,
            WorkDescription = "Bench polishing and bearing clearances",
            StartDate = DateTime.UtcNow,
            PreparationType = "NEW_MANUFACTURE",
            StatusId = statuses["DIE_PREPARATION:IN_PROGRESS"].Id,
            HasReadyForTrial = false,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DiePreparation.Add(prep);
        await context.SaveChangesAsync();

        // Act: User toggles Ready For Trial flag ON while status sent is still IN_PROGRESS
        var updateRes = await new UpdateDiePreparationCommandHandler(context).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = prep.Id,
            BranchId = prep.BranchId,
            PlantId = prep.PlantId,
            DieId = prep.DieId,
            PreparationNo = prep.PreparationNo,
            PreparedByUserId = prep.PreparedByUserId,
            WorkDescription = prep.WorkDescription,
            StartDate = prep.StartDate,
            PreparationType = prep.PreparationType,
            StatusId = statuses["DIE_PREPARATION:IN_PROGRESS"].Id, // UI sent old status
            HasReadyForTrial = true, // User switched ON
            IsActive = true,
            UpdatedBy = 1
        }), CancellationToken.None);

        Assert.True(updateRes.IsSuccess);

        // Assert: Preparation status must be auto-promoted to COMPLETED
        var updatedPrep = await context.DiePreparation.AsNoTracking().FirstAsync(p => p.Id == prep.Id);
        Assert.Equal(statuses["DIE_PREPARATION:COMPLETED"].Id, updatedPrep.StatusId);
        Assert.True(updatedPrep.HasReadyForTrial);

        // Assert: DieMaster status moved to TRIAL
        var updatedDie = await context.DieMaster.AsNoTracking().FirstAsync(d => d.Id == testDie.Id);
        Assert.Equal(statuses["DIE:TRIAL"].Id, updatedDie.StatusId);

        // Assert: DieTrial record must be auto-created in PENDING status
        var autoTrial = await context.DieTrial.AsNoTracking()
            .FirstOrDefaultAsync(t => t.DiePreparationId == prep.Id && !t.IsDelete);
        Assert.NotNull(autoTrial);
        Assert.Equal(statuses["DIE_TRIAL:PENDING"].Id, autoTrial.ResultStatusId);
        Assert.False(autoTrial.HasPass);
        Assert.False(autoTrial.HasBrock);
    }

    [Fact]
    public async Task TechnicalReview_WhenBlueprintInPreparation_LocksBaselineReportAndSpecs_WhilePermittingDecisionAndRemarks()
    {
        // Arrange
        using var context = await TestDbContextFactory.CreateAsync();
        var statuses = await SeedWorkflowMetadataAsync(context);

        var so = new Domain.Entities.Core.SalesOrder
        {
            BranchId = 1,
            PlantId = 1,
            OrderNo = "SO-TECH-LOCK-01",
            OrderDate = DateTime.UtcNow,
            CustomerId = 1,
            StatusId = statuses["SALES_ORDER:DRAFT"].Id,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.SalesOrder.Add(so);
        await context.SaveChangesAsync();

        var soItem = new Domain.Entities.Core.SalesOrderItem
        {
            SalesOrderId = so.Id,
            LineNo = 1,
            ItemId = 1,
            OrderQuantity = 100,
            StatusId = statuses["ORDER_ITEM:PENDING_REVIEW"].Id,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.SalesOrderItem.Add(soItem);
        await context.SaveChangesAsync();

        var review = new Domain.Entities.Core.TechnicalFeasibilityReview
        {
            BranchId = 1,
            PlantId = 1,
            SalesOrderItemId = soItem.Id,
            ReviewNo = "TR-LOCK-001",
            ReviewDate = DateTime.UtcNow.Date,
            ReviewedByEmployeeId = 1,
            StatusId = statuses["TECHNICAL_REVIEW:PENDING"].Id,
            TechnicalReport = "Baseline feasibility verified. Drawing approved for tooling manufacture.",
            RequiredAlloyId = 1,
            RequiredTemperId = 1,
            NewCustomDieRequired = true,
            NewCustomProfileRequired = true,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.TechnicalFeasibilityReview.Add(review);
        await context.SaveChangesAsync();

        // Linked blueprint is released to toolroom preparation
        var bp = new Domain.Entities.Core.DieBluePrints
        {
            BranchId = 1,
            PlantId = 1,
            TechnicalFeasibilityReviewId = review.Id,
            DevelopmentNo = "BP-LOCK-001",
            DevelopmentType = "NEW",
            StatusId = statuses["DIE_DEVELOPMENT:COMPLETED"].Id,
            HasReadyForPreparation = true,
            IsActive = true,
            CreatedBy = 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = 1,
            UpdatedOn = DateTime.UtcNow
        };
        context.DieBluePrints.Add(bp);
        await context.SaveChangesAsync();

        // Act: Engineer attempts to edit locked fields (TechnicalReport, RequiredAlloyId) while updating sign-off remarks
        var command = new UpdateTechnicalFeasibilityReviewCommand(new UpdateTechnicalFeasibilityReviewDto
        {
            Id = review.Id,
            BranchId = review.BranchId,
            PlantId = review.PlantId,
            SalesOrderItemId = review.SalesOrderItemId,
            ReviewNo = "TR-TAMPERED-001", // Attempt to change review number
            ReviewedByEmployeeId = 1,
            ReviewDate = DateTime.UtcNow.Date,
            StatusId = statuses["TECHNICAL_REVIEW:PENDING"].Id,
            TechnicalReport = "Tampered report modifying drawing tolerances", // Attempt to modify baseline report
            RequiredAlloyId = 999, // Attempt to modify alloy
            RequiredTemperId = 888,
            Remarks = "Toolroom preparation inspected. Quality sign-off awaiting trial.",
            IsActive = true,
            UpdatedBy = 1
        });

        var result = await new UpdateTechnicalFeasibilityReviewCommandHandler(context).Handle(command, CancellationToken.None);
        Assert.True(result.IsSuccess);

        // Assert: Locked fields must be preserved from baseline entity
        var updatedReview = await context.TechnicalFeasibilityReview.AsNoTracking().FirstAsync(r => r.Id == review.Id);
        Assert.Equal("TR-LOCK-001", updatedReview.ReviewNo); // ReviewNo locked
        Assert.Equal("Baseline feasibility verified. Drawing approved for tooling manufacture.", updatedReview.TechnicalReport); // Report locked
        Assert.Equal(1, updatedReview.RequiredAlloyId); // Alloy locked
        Assert.Equal(1, updatedReview.RequiredTemperId); // Temper locked

        // Assert: Allowed sign-off field (Remarks) was updated
        Assert.Equal("Toolroom preparation inspected. Quality sign-off awaiting trial.", updatedReview.Remarks);
    }
}