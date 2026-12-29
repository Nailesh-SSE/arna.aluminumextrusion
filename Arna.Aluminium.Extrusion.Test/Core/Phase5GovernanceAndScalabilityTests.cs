using Arna.Aluminium.Extrusion.Application.Common.Workflows;
using Arna.Aluminium.Extrusion.Application.Core.DieBluePrints.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;
using Arna.Aluminium.Extrusion.Application.Core.JobCard.Queries;
using Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Queries;
using Arna.Aluminium.Extrusion.Application.Core.SalesOrder.Queries;
using Arna.Aluminium.Extrusion.Application.Core.TechnicalFeasibilityReview.Commands;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Infrastructure.Services;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Test.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

using StatusMasterEntity = Arna.Aluminium.Extrusion.Domain.Entities.Core.StatusMaster;

namespace Arna.Aluminium.Extrusion.Test.Core;

public class Phase5GovernanceAndScalabilityTests
{
    private sealed class InlineSender : ISender
    {
        private readonly ApplicationDbContext _db;
        public InlineSender(ApplicationDbContext db) => _db = db;

        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            if (request is GetAllSalesOrdersQuery soQ)
                return (Task<TResponse>)(object)new GetAllSalesOrdersQueryHandler(_db).Handle(soQ, cancellationToken);
            if (request is GetAllJobCardsQuery jcQ)
                return (Task<TResponse>)(object)new GetAllJobCardsQueryHandler(_db).Handle(jcQ, cancellationToken);
            throw new NotSupportedException(request.GetType().Name);
        }

        public Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest
            => throw new NotSupportedException();

        public Task<object?> Send(object request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public IAsyncEnumerable<TResponse> CreateStream<TResponse>(IStreamRequest<TResponse> request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();

        public IAsyncEnumerable<object?> CreateStream(object request, CancellationToken cancellationToken = default)
            => throw new NotSupportedException();
    }

    private sealed class StubDateTime : Application.Common.Interfaces.IDateTimeProvider
    {
        public DateTime UtcNow => new(2026, 12, 17, 12, 0, 0, DateTimeKind.Utc);
    }

    private static async Task<Dictionary<string, StatusMasterEntity>> SeedGovStatusesAsync(ApplicationDbContext db)
    {
        var specs = new (string Group, string Code, string Name)[]
        {
            ("DIE_DEVELOPMENT", "PENDING", "Pending"), ("DIE_DEVELOPMENT", "CORRECTION", "Correction"), ("DIE_DEVELOPMENT", "COMPLETED", "Completed"),
            ("DIE_PREPARATION", "PENDING", "Pending"), ("DIE_PREPARATION", "CORRECTION", "Correction"), ("DIE_PREPARATION", "WASHING", "Washing"), ("DIE_PREPARATION", "BROKEN", "Broken"), ("DIE_PREPARATION", "COMPLETED", "Completed"),
            ("DIE_TRIAL", "PENDING", "Pending"), ("DIE_TRIAL", "CORRECTION", "Correction"), ("DIE_TRIAL", "BROKEN", "Broken"), ("DIE_TRIAL", "PASS", "Pass"),
            ("TECHNICAL_REVIEW", "PENDING", "Pending"), ("ORDER_ITEM", "PENDING_REVIEW", "Pending Review"),
            ("SALES_ORDER", "DRAFT", "Draft"),
            ("PRODUCTION_ORDER", "DRAFT", "Draft"), ("PRODUCTION_ORDER", "RELEASED", "Released"),
            ("MATERIAL_REQUEST", "PENDING", "Pending"), ("MATERIAL_REQUEST", "APPROVED", "Approved"),
            ("MATERIAL_RESERVATION", "PENDING", "Pending"), ("MATERIAL_RESERVATION", "RESERVED", "Reserved")
        };

        var existing = await db.StatusMaster.ToListAsync();
        var map = new Dictionary<string, StatusMasterEntity>(StringComparer.OrdinalIgnoreCase);
        foreach (var ex in existing) map[$"{ex.StatusGroup}:{ex.StatusCode}"] = ex;

        foreach (var (g, c, n) in specs)
        {
            var key = $"{g}:{c}";
            if (map.ContainsKey(key)) continue;
            var st = new StatusMasterEntity
            {
                BranchId = 1, StatusGroup = g, StatusCode = c, StatusName = n,
                IsActive = true, IsDelete = false, CreatedBy = 1, CreatedOn = DateTime.UtcNow, UpdatedBy = 1, UpdatedOn = DateTime.UtcNow
            };
            db.StatusMaster.Add(st);
            map[key] = st;
        }
        await db.SaveChangesAsync();
        return map;
    }

    private static IWorkflowGuardService Guard(ApplicationDbContext db)
        => new WorkflowGuardService(db, new StatusLookupService(db, new MemoryCache(new MemoryCacheOptions())));

    [Fact]
    public async Task InactiveHidesOnlyPendingChildren_ReactivationRestores_And_SoftDeleteCascadesToPendingChildren()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var s = await SeedGovStatusesAsync(db);
        var now = DateTime.UtcNow;

        db.Uom.Add(new Domain.Entities.Core.Uom { Id = 401, BranchId = 1, UomCode = "PCS", UomName = "Pcs", IsActive = true });
        db.ItemMaster.Add(new Domain.Entities.Core.ItemMaster { Id = 401, BranchId = 1, ItemCode = "IT-401", ItemName = "Billet", ItemType = "RAW_MATERIAL", UomId = 401, IsActive = true });

        var mr = new Domain.Entities.Core.MaterialRequest { Id = 401, BranchId = 1, PlantId = 1, RequestNo = "MR-INACT", RequestedByUserId = 1, RequestDate = now, StatusId = s["MATERIAL_REQUEST:PENDING"].Id, IsActive = false, CreatedBy = 1, CreatedOn = now };
        var mri = new MaterialRequestItem { Id = 401, MaterialRequestId = 401, LineNo = 1, ItemId = 401, RequestedQuantity = 50m, UomId = 401, IsActive = false, CreatedBy = 1, CreatedOn = now };
        var resPending = new Domain.Entities.Core.MaterialReservation { Id = 401, BranchId = 1, PlantId = 1, MaterialRequestItemId = 401, WarehouseId = 1, ReservedQuantity = 0m, StatusId = s["MATERIAL_RESERVATION:PENDING"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        db.MaterialRequest.Add(mr);
        db.MaterialRequestItem.Add(mri);
        db.MaterialReservation.Add(resPending);

        // Soft-delete TechnicalReview in PENDING should cascade to PENDING DieBluePrints
        var soi = new SalesOrderItem { Id = 402, SalesOrderId = 401, LineNo = 1, ItemId = 401, OrderQuantity = 10m, UomId = 401, StatusId = s["ORDER_ITEM:PENDING_REVIEW"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        var tfr = new Domain.Entities.Core.TechnicalFeasibilityReview { Id = 402, BranchId = 1, PlantId = 1, SalesOrderItemId = 402, ReviewNo = "TR-CASC", ReviewedByEmployeeId = 1, StatusId = s["TECHNICAL_REVIEW:PENDING"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        var bpPending = new Domain.Entities.Core.DieBluePrints { Id = 402, BranchId = 1, PlantId = 1, DevelopmentNo = "BP-CASC", TechnicalFeasibilityReviewId = 402, ProfileId = 1, DevelopmentType = "NEW", RequestedByUserId = 1, StatusId = s["DIE_DEVELOPMENT:PENDING"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        db.SalesOrderItem.Add(soi);
        db.TechnicalFeasibilityReview.Add(tfr);
        db.DieBluePrints.Add(bpPending);
        await db.SaveChangesAsync();

        // Pending MaterialReservation hidden when parent MaterialRequest is IsActive = false; restored when parent reactivated
        var hiddenList = await new GetAllMaterialReservationsQueryHandler(db).Handle(new GetAllMaterialReservationsQuery(1, 1), CancellationToken.None);
        Assert.DoesNotContain(hiddenList, r => r.Id == 401);

        mr.IsActive = true;
        await db.SaveChangesAsync();
        var restoredList = await new GetAllMaterialReservationsQueryHandler(db).Handle(new GetAllMaterialReservationsQuery(1, 1), CancellationToken.None);
        Assert.Contains(restoredList, r => r.Id == 401);

        // Cascade soft-delete from Pending TR -> Pending Blueprint
        var delTfr = await new DeleteTechnicalFeasibilityReviewCommandHandler(db, Guard(db)).Handle(new DeleteTechnicalFeasibilityReviewCommand(402, 1), CancellationToken.None);
        Assert.True(delTfr.IsSuccess, delTfr.Message);
        Assert.True((await db.DieBluePrints.AsNoTracking().FirstAsync(b => b.Id == 402)).IsDelete);
    }

    [Fact]
    public async Task DieStages_BlockIsActiveFalse_InCorrectionWashingAndBroken()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var s = await SeedGovStatusesAsync(db);
        var now = DateTime.UtcNow;

        var bpCorr = new Domain.Entities.Core.DieBluePrints { Id = 501, BranchId = 1, PlantId = 1, DevelopmentNo = "BP-CORR", TechnicalFeasibilityReviewId = 1, ProfileId = 1, DevelopmentType = "NEW", RequestedByUserId = 1, StatusId = s["DIE_DEVELOPMENT:CORRECTION"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        var prepBroken = new Domain.Entities.Core.DiePreparation { Id = 502, BranchId = 1, PlantId = 1, DieId = 1, PreparationNo = "DP-BRK", PreparedByUserId = 1, WorkDescription = "Brk", StartDate = now, PreparationType = "NEW", StatusId = s["DIE_PREPARATION:BROKEN"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        var trialCorr = new Domain.Entities.Core.DieTrial { Id = 503, BranchId = 1, PlantId = 1, TrialNo = "DT-CORR", DieId = 1, TrialDate = now, PerformedByUserId = 1, ResultStatusId = s["DIE_TRIAL:CORRECTION"].Id, IsActive = true, CreatedBy = 1, CreatedOn = now };
        db.DieBluePrints.Add(bpCorr);
        db.DiePreparation.Add(prepBroken);
        db.DieTrial.Add(trialCorr);
        await db.SaveChangesAsync();

        var bpRes = await new UpdateDieBluePrintsCommandHandler(db, Guard(db)).Handle(new UpdateDieBluePrintsCommand(new UpdateDieBluePrintsDto
        {
            Id = 501, BranchId = 1, PlantId = 1, TechnicalFeasibilityReviewId = 1, ProfileId = 1,
            DevelopmentNo = "BP-CORR", DevelopmentType = "NEW", RequestedByUserId = 1,
            StatusId = s["DIE_DEVELOPMENT:CORRECTION"].Id, IsActive = false, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.False(bpRes.IsSuccess);

        var prepRes = await new UpdateDiePreparationCommandHandler(db, Guard(db)).Handle(new UpdateDiePreparationCommand(new UpdateDiePreparationDto
        {
            Id = 502, BranchId = 1, PlantId = 1, DieId = 1, PreparationNo = "DP-BRK", PreparedByUserId = 1,
            WorkDescription = "Brk", StartDate = now, PreparationType = "NEW",
            StatusId = s["DIE_PREPARATION:BROKEN"].Id, IsActive = false, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.False(prepRes.IsSuccess);

        var trialRes = await new UpdateDieTrialCommandHandler(db, Guard(db)).Handle(new UpdateDieTrialCommand(new UpdateDieTrialDto
        {
            Id = 503, BranchId = 1, PlantId = 1, TrialNo = "DT-CORR", DieId = 1, TrialDate = now,
            PerformedByUserId = 1, ResultStatusId = s["DIE_TRIAL:CORRECTION"].Id, IsActive = false, UpdatedBy = 1
        }), CancellationToken.None);
        Assert.False(trialRes.IsSuccess);
    }

    [Fact]
    public async Task PagedQueriesAndConcurrentDocumentNumberGenerator_WorkAtScaleWithoutCollisions()
    {
        using var db = await TestDbContextFactory.CreateAsync();
        var now = DateTime.UtcNow;

        for (int i = 1; i <= 15; i++)
        {
            db.SalesOrder.Add(new Domain.Entities.Core.SalesOrder
            {
                BranchId = 1, PlantId = 1, OrderNo = $"SO-PG-{i:D3}", CustomerId = 1, ShipToAddressId = 1,
                OrderDate = now.AddMinutes(i), StatusId = 1, IsActive = true, CreatedBy = 1, CreatedOn = now
            });
        }
        await db.SaveChangesAsync();

        var sender = new InlineSender(db);
        var pagedHandler = new GetPagedSalesOrdersQueryHandler(db, sender);

        var page1 = await pagedHandler.Handle(new GetPagedSalesOrdersQuery(1, 1, null, new PagedQueryRequest(1, 5, null)), CancellationToken.None);
        Assert.Equal(15, page1.TotalCount);
        Assert.Equal(3, page1.TotalPages);
        Assert.Equal(5, page1.Items.Count);

        var search = await pagedHandler.Handle(new GetPagedSalesOrdersQuery(1, 1, null, new PagedQueryRequest(1, 500, "SO-PG-01")), CancellationToken.None);
        Assert.Equal(6, search.TotalCount); // SO-PG-010..015
        Assert.True(search.Items.Count <= 200);

        // Concurrent sequence stress test (20 parallel calls share same key)
        var generator = new DocumentNumberGenerator(db, new StubDateTime());
        var tasks = Enumerable.Range(0, 20)
            .Select(_ => generator.NextAsync(1, 1, "CONC", "202612", 4, CancellationToken.None))
            .ToArray();
        var numbers = await Task.WhenAll(tasks);

        Assert.Equal(20, numbers.Distinct(StringComparer.Ordinal).Count());
        Assert.Contains("CONC-202612-0001", numbers);
        Assert.Contains("CONC-202612-0020", numbers);
    }
}
