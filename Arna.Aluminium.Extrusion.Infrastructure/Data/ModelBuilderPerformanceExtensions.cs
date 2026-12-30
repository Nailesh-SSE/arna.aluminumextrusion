using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Infrastructure.Data;

internal static class ModelBuilderPerformanceExtensions
{
    public static void ConfigurePerformanceIndexes(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DocumentSequence>(e =>
        {
            e.ToTable("DocumentSequence");
            e.Property(x => x.CompanyId);
            e.HasOne<Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Company>()
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .HasConstraintName("FK_DocumentSequence_Company")
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.Prefix, x.PeriodKey }).IsUnique();
        });

        // StatusMaster lookup index
        modelBuilder.Entity<StatusMaster>()
            .HasIndex(s => new { s.StatusGroup, s.StatusCode, s.BranchId });

        // SalesOrder & SalesOrderItem
        modelBuilder.Entity<SalesOrder>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.OrderDate, x.Id });
            e.HasIndex(x => new { x.CustomerId, x.IsDelete });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<SalesOrderItem>(e =>
        {
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
            e.HasIndex(x => x.SalesOrderId);
        });

        // TechnicalFeasibilityReview
        modelBuilder.Entity<TechnicalFeasibilityReview>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
            e.HasIndex(x => x.SalesOrderItemId);
        });

        // Die lifecycle
        modelBuilder.Entity<DieBluePrints>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
            e.HasIndex(x => x.TechnicalFeasibilityReviewId);
            e.HasIndex(x => x.DieId);
        });
        modelBuilder.Entity<DiePreparation>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
            e.HasIndex(x => x.DieId);
        });
        modelBuilder.Entity<DieTrial>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
            e.HasIndex(x => x.DieId);
            e.HasIndex(x => x.DiePreparationId);
            e.HasIndex(x => x.TechnicalFeasibilityReviewId);
        });
        modelBuilder.Entity<DieMaster>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
        });

        // ProductionOrder & Items
        modelBuilder.Entity<ProductionOrder>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.StatusId });
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<ProductionOrderItem>(e =>
        {
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
            e.HasIndex(x => x.ProductionOrderId);
            e.HasIndex(x => x.SalesOrderItemId);
        });

        // MaterialRequest, MaterialReservation, MaterialIssue, StockBalance, RawMaterialLot
        modelBuilder.Entity<MaterialRequest>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
            e.HasIndex(x => x.ProductionOrderId);
        });
        modelBuilder.Entity<MaterialRequestItem>(e =>
        {
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
            e.HasIndex(x => x.MaterialRequestId);
        });
        modelBuilder.Entity<MaterialReservation>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
            e.HasIndex(x => x.MaterialRequestItemId);
        });
        modelBuilder.Entity<MaterialIssue>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
            e.HasIndex(x => x.MaterialRequestId);
            e.HasIndex(x => x.ProductionOrderId);
        });
        modelBuilder.Entity<MaterialIssueItem>(e =>
        {
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
            e.HasIndex(x => x.MaterialRequestItemId);
        });
        modelBuilder.Entity<StockBalance>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<RawMaterialLot>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
        });

        // Module 07: Production Execution composite covering indexes
        modelBuilder.Entity<ProductionOperation>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.ProductionOrderItemId, x.IsDelete });
            e.HasIndex(x => new { x.StatusId, x.IsDelete });
        });
        modelBuilder.Entity<ProductionOperationOperator>(e =>
        {
            e.HasIndex(x => new { x.ProductionOperationId, x.UserId, x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<JobCard>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.ProductionOrderId, x.IsDelete });
        });
        modelBuilder.Entity<JobCardOperation>(e =>
        {
            e.HasIndex(x => new { x.JobCardId, x.IsDelete });
            e.HasIndex(x => new { x.ProductionOperationId, x.IsDelete });
        });
        modelBuilder.Entity<JobCardWorker>(e =>
        {
            e.Property(x => x.AllocatedQuantity).HasPrecision(18, 2);
            e.HasIndex(x => new { x.ProductionOperationId, x.UserId, x.IsDelete, x.IsActive });
            e.HasIndex(x => new { x.JobCardId, x.UserId, x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<BilletHeatingCharge>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.ProductionOrderId, x.IsDelete, x.StatusId });
            e.HasIndex(x => new { x.ProductionOperationId, x.IsDelete });
            e.HasIndex(x => new { x.OperatorUserId, x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<BilletHeatingChargeItem>(e =>
        {
            e.HasIndex(x => new { x.BilletHeatingChargeId, x.IsDelete });
            e.HasIndex(x => new { x.MaterialIssueItemId, x.IsDelete });
        });
        modelBuilder.Entity<ExtrusionRun>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.ProductionOperationId, x.IsDelete, x.StatusId });
            e.HasIndex(x => new { x.OperatorUserId, x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<ExtrusionRunItem>(e =>
        {
            e.HasIndex(x => new { x.ExtrusionRunId, x.IsDelete });
            e.HasIndex(x => new { x.BilletHeatingChargeItemId, x.IsDelete });
        });
        modelBuilder.Entity<CoolingLog>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.ExtrusionRunId, x.IsDelete });
            e.HasIndex(x => new { x.ProductionOperationId, x.IsDelete });
            e.HasIndex(x => new { x.OperatorUserId, x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<StretchingLog>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.ExtrusionRunId, x.IsDelete });
            e.HasIndex(x => new { x.ProductionOperationId, x.IsDelete });
            e.HasIndex(x => new { x.OperatorUserId, x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<ProductionBatch>(e =>
        {
            e.HasIndex(x => new { x.ProductionOrderItemId, x.IsDelete });
        });
        modelBuilder.Entity<CuttingLog>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.ProductionOperationId, x.IsDelete });
            e.HasIndex(x => new { x.OperatorUserId, x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<CuttingLogItem>(e =>
        {
            e.HasIndex(x => new { x.CuttingLogId, x.IsDelete });
            e.HasIndex(x => new { x.ProductionBatchId, x.IsDelete });
        });
        modelBuilder.Entity<ProductionOutput>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.OutputDateTime });
            e.HasIndex(x => new { x.ProductionOperationId, x.IsDelete });
            e.HasIndex(x => new { x.ProductionBatchId, x.IsDelete });
        });
        modelBuilder.Entity<ProductionRejection>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.RejectionDateTime });
            e.HasIndex(x => new { x.ProductionOperationId, x.IsDelete });
            e.HasIndex(x => new { x.ProductionBatchId, x.IsDelete });
        });

        // Master & Inward/QC composite covering indexes (zero full table scans at scale)
        modelBuilder.Entity<Category>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<ItemMaster>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<Customer>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<Supplier>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<ProfileMaster>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<Alloy>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<Temper>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<FinishMaster>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<TreatmentMaster>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<Uom>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<PackingType>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<ReasonCode>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<BillOfMaterial>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<ProcessRouteMaster>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<ProcessMaster>().HasIndex(x => new { x.BranchId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<Machine>().HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<Warehouse>().HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.IsActive });
        modelBuilder.Entity<WarehouseLocation>().HasIndex(x => new { x.WarehouseId, x.IsDelete, x.IsActive });

        modelBuilder.Entity<GoodsReceipt>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<GoodsReceiptItem>(e =>
        {
            e.HasIndex(x => new { x.GoodsReceiptId, x.IsDelete });
        });
        modelBuilder.Entity<InwardReturn>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
        });
        modelBuilder.Entity<QualityCheck>(e =>
        {
            e.HasIndex(x => new { x.BranchId, x.PlantId, x.IsDelete, x.CreatedOn });
            e.HasIndex(x => new { x.IsDelete, x.IsActive });
        });
    }
}
