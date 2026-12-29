using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public void SetRowVersionOriginalValue<TEntity>(TEntity entity, byte[]? rowVersion) where TEntity : class
    {
        if (rowVersion != null && rowVersion.Length > 0)
            Entry(entity).Property("RowVersion").OriginalValue = rowVersion;
    }

    public async Task<IDbContextTransaction?> BeginTransactionIfRelationalAsync(CancellationToken cancellationToken = default)
        => Database.IsRelational() && Database.CurrentTransaction == null ? await Database.BeginTransactionAsync(cancellationToken) : null;

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.CreatedBy <= 0)
                {
                    entry.Entity.CreatedBy = 1;
                }

                if (entry.Entity.CreatedOn == default || entry.Entity.CreatedOn.Kind != DateTimeKind.Utc)
                {
                    entry.Entity.CreatedOn = utcNow;
                }

                entry.Entity.UpdatedBy ??= entry.Entity.CreatedBy;
                if (!entry.Entity.UpdatedOn.HasValue || entry.Entity.UpdatedOn.Value.Kind != DateTimeKind.Utc)
                {
                    entry.Entity.UpdatedOn = utcNow;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                if (!entry.Entity.UpdatedBy.HasValue || entry.Entity.UpdatedBy.Value <= 0)
                {
                    entry.Entity.UpdatedBy = 1;
                }

                if (!entry.Entity.UpdatedOn.HasValue || entry.Entity.UpdatedOn.Value.Kind != DateTimeKind.Utc)
                {
                    entry.Entity.UpdatedOn = utcNow;
                }
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    // Access Control Masters
    public DbSet<BatchGenealogy> BatchGenealogy => Set<BatchGenealogy>();
    public DbSet<ProductionBatchRawMaterial> ProductionBatchRawMaterial => Set<ProductionBatchRawMaterial>();
    public DbSet<ScrapRecovery> ScrapRecovery => Set<ScrapRecovery>();
    public DbSet<WIPBatch> WIPBatch => Set<WIPBatch>();
    public DbSet<WIPTransaction> WIPTransaction => Set<WIPTransaction>();
    public DbSet<WIPTransfer> WIPTransfer => Set<WIPTransfer>();
    public DbSet<WIPTransferReceipt> WIPTransferReceipt => Set<WIPTransferReceipt>();
    public DbSet<AgeingBatch> AgeingBatch => Set<AgeingBatch>();
    public DbSet<AgeingBatchItem> AgeingBatchItem => Set<AgeingBatchItem>();
    public DbSet<AgeingPlan> AgeingPlan => Set<AgeingPlan>();
    public DbSet<AgeingPlanItem> AgeingPlanItem => Set<AgeingPlanItem>();
    public DbSet<AgeingTemperatureLog> AgeingTemperatureLog => Set<AgeingTemperatureLog>();
    public DbSet<NonConformance> NonConformance => Set<NonConformance>();
    public DbSet<QualityInspectionResult> QualityInspectionResult => Set<QualityInspectionResult>();
    public DbSet<QualityInspectionSample> QualityInspectionSample => Set<QualityInspectionSample>();
    public DbSet<QualityMeasurement> QualityMeasurement => Set<QualityMeasurement>();
    public DbSet<QualityParameterMaster> QualityParameterMaster => Set<QualityParameterMaster>();
    public DbSet<ProductionQualityCheck> ProductionQualityCheck => Set<ProductionQualityCheck>();
    public DbSet<QualityPlan> QualityPlan => Set<QualityPlan>();
    public DbSet<QualityPlanCheckpoint> QualityPlanCheckpoint => Set<QualityPlanCheckpoint>();
    public DbSet<QualityPlanCheckpointParameter> QualityPlanCheckpointParameter => Set<QualityPlanCheckpointParameter>();
    public DbSet<QualityRelease> QualityRelease => Set<QualityRelease>();
    public DbSet<ReworkOrder> ReworkOrder => Set<ReworkOrder>();
    public DbSet<ReworkResult> ReworkResult => Set<ReworkResult>();
    public DbSet<SurfaceTreatmentItem> SurfaceTreatmentItem => Set<SurfaceTreatmentItem>();
    public DbSet<SurfaceTreatmentOrder> SurfaceTreatmentOrder => Set<SurfaceTreatmentOrder>();
    public DbSet<SurfaceTreatmentProcessLog> SurfaceTreatmentProcessLog => Set<SurfaceTreatmentProcessLog>();
    public DbSet<SurfaceVendorMovement> SurfaceVendorMovement => Set<SurfaceVendorMovement>();
    public DbSet<BarcodeLabel> BarcodeLabel => Set<BarcodeLabel>();
    public DbSet<Bundle> Bundle => Set<Bundle>();
    public DbSet<BundleItem> BundleItem => Set<BundleItem>();
    public DbSet<BundleTareWeight> BundleTareWeight => Set<BundleTareWeight>();
    public DbSet<FinishedGoodsReceipt> FinishedGoodsReceipt => Set<FinishedGoodsReceipt>();
    public DbSet<FinishedGoodsReceiptItem> FinishedGoodsReceiptItem => Set<FinishedGoodsReceiptItem>();
    public DbSet<FinishedGoodsTransaction> FinishedGoodsTransaction => Set<FinishedGoodsTransaction>();
    public DbSet<PackingMaterialUsage> PackingMaterialUsage => Set<PackingMaterialUsage>();
    public DbSet<PackingOrder> PackingOrder => Set<PackingOrder>();
    public DbSet<PackingOrderItem> PackingOrderItem => Set<PackingOrderItem>();
    public DbSet<PackingSpecification> PackingSpecification => Set<PackingSpecification>();
    public DbSet<PackingSpecificationMaterial> PackingSpecificationMaterial => Set<PackingSpecificationMaterial>();
    public DbSet<PackingTypeMaterial> PackingTypeMaterial => Set<PackingTypeMaterial>();
    public DbSet<PackingVerification> PackingVerification => Set<PackingVerification>();
    public DbSet<BilletCastMaster> BilletCastMaster => Set<BilletCastMaster>();
    public DbSet<CastingBatch> CastingBatch => Set<CastingBatch>();
    public DbSet<CastingChemicalComposition> CastingChemicalComposition => Set<CastingChemicalComposition>();
    public DbSet<CastingRejection> CastingRejection => Set<CastingRejection>();
    public DbSet<HomogenizationBatch> HomogenizationBatch => Set<HomogenizationBatch>();
    public DbSet<HomogenizationBatchItem> HomogenizationBatchItem => Set<HomogenizationBatchItem>();
    public DbSet<HomogenizationTemperatureLog> HomogenizationTemperatureLog => Set<HomogenizationTemperatureLog>();
    public DbSet<MeltingBatch> MeltingBatch => Set<MeltingBatch>();
    public DbSet<MeltingChemicalComposition> MeltingChemicalComposition => Set<MeltingChemicalComposition>();
    public DbSet<MeltingObservation> MeltingObservation => Set<MeltingObservation>();
    public DbSet<MeltingOutput> MeltingOutput => Set<MeltingOutput>();
    public DbSet<MeltingProcessLog> MeltingProcessLog => Set<MeltingProcessLog>();
    public DbSet<MeltingRawMaterial> MeltingRawMaterial => Set<MeltingRawMaterial>();

    public DbSet<Company> Company => Set<Company>();
    public DbSet<Branch> Branch => Set<Branch>();
    public DbSet<Configuration> Configuration => Set<Configuration>();
    public DbSet<Forms> Forms => Set<Forms>();
    public DbSet<FormBusinessRules> FormBusinessRules => Set<FormBusinessRules>();
    public DbSet<FormRulesPermission> FormRulesPermission => Set<FormRulesPermission>();
    public DbSet<Role> Role => Set<Role>();
    public DbSet<Users> Users => Set<Users>();
    public DbSet<UsersInRole> UsersInRole => Set<UsersInRole>();
    public DbSet<State> State => Set<State>();
    public DbSet<Plant> Plant => Set<Plant>();

    // Core Domain Masters
    public DbSet<Machine> Machine => Set<Machine>();
    public DbSet<MachineProcessMapping> MachineProcessMapping => Set<MachineProcessMapping>();
    public DbSet<MachineType> MachineType => Set<MachineType>();
    public DbSet<EntityRemark> EntityRemark => Set<EntityRemark>();
    public DbSet<ReasonCode> ReasonCode => Set<ReasonCode>();
    public DbSet<ProcessMaster> ProcessMaster => Set<ProcessMaster>();
    public DbSet<ProcessRouteMaster> ProcessRouteMaster => Set<ProcessRouteMaster>();
    public DbSet<ProcessRouteStep> ProcessRouteStep => Set<ProcessRouteStep>();
    public DbSet<StatusMaster> StatusMaster => Set<StatusMaster>();
    public DbSet<Uom> Uom => Set<Uom>();
    public DbSet<Warehouse> Warehouse => Set<Warehouse>();
    public DbSet<WarehouseLocation> WarehouseLocation => Set<WarehouseLocation>();

    // Product & Technical Masters (Module 2)
    public DbSet<Alloy> Alloy => Set<Alloy>();
    public DbSet<Category> Category => Set<Category>();
    public DbSet<DieMaster> DieMaster => Set<DieMaster>();
    public DbSet<FinishMaster> FinishMaster => Set<FinishMaster>();
    public DbSet<FinishTreatmentMapping> FinishTreatmentMapping => Set<FinishTreatmentMapping>();
    public DbSet<ItemMaster> ItemMaster => Set<ItemMaster>();
    public DbSet<ItemPlantMapping> ItemPlantMapping => Set<ItemPlantMapping>();
    public DbSet<PackingMaterial> PackingMaterial => Set<PackingMaterial>();
    public DbSet<PackingType> PackingType => Set<PackingType>();
    public DbSet<ProfileDimension> ProfileDimension => Set<ProfileDimension>();
    public DbSet<ProfileMaster> ProfileMaster => Set<ProfileMaster>();
    public DbSet<ProfilePlantMapping> ProfilePlantMapping => Set<ProfilePlantMapping>();
    public DbSet<ProfileTolerance> ProfileTolerance => Set<ProfileTolerance>();
    public DbSet<Temper> Temper => Set<Temper>();
    public DbSet<TreatmentMaster> TreatmentMaster => Set<TreatmentMaster>();

    // Tooling Lifecycle (Module 02 Extension)
    public DbSet<DieBluePrints> DieBluePrints => Set<DieBluePrints>();
    public DbSet<DiePreparation> DiePreparation => Set<DiePreparation>();
    public DbSet<DieTrial> DieTrial => Set<DieTrial>();

    // Order & Technical Review (Module 03)
    public DbSet<Customer> Customer => Set<Customer>();
    public DbSet<CustomerDeliveryAddress> CustomerDeliveryAddress => Set<CustomerDeliveryAddress>();
    public DbSet<SalesOrder> SalesOrder => Set<SalesOrder>();
    public DbSet<SalesOrderItem> SalesOrderItem => Set<SalesOrderItem>();
    public DbSet<TechnicalFeasibilityReview> TechnicalFeasibilityReview => Set<TechnicalFeasibilityReview>();

    // BOM & Process Routing (Module 04)
    public DbSet<BillOfMaterial> BillOfMaterial => Set<BillOfMaterial>();
    public DbSet<BillOfMaterialItem> BillOfMaterialItem => Set<BillOfMaterialItem>();
    public DbSet<BOMDieAssignment> BOMDieAssignment => Set<BOMDieAssignment>();

    // Module 05: Inventory, Inward & Production Orders
    public DbSet<Supplier> Supplier => Set<Supplier>();
    public DbSet<ProductionOrder> ProductionOrder => Set<ProductionOrder>();
    public DbSet<ProductionOrderItem> ProductionOrderItem => Set<ProductionOrderItem>();
    public DbSet<GoodsReceipt> GoodsReceipt => Set<GoodsReceipt>();
    public DbSet<GoodsReceiptItem> GoodsReceiptItem => Set<GoodsReceiptItem>();
    public DbSet<RawMaterialLot> RawMaterialLot => Set<RawMaterialLot>();
    public DbSet<StockBalance> StockBalance => Set<StockBalance>();
    public DbSet<MaterialRequest> MaterialRequest => Set<MaterialRequest>();
    public DbSet<MaterialRequestItem> MaterialRequestItem => Set<MaterialRequestItem>();
    public DbSet<MaterialIssue> MaterialIssue => Set<MaterialIssue>();
    public DbSet<MaterialIssueItem> MaterialIssueItem => Set<MaterialIssueItem>();
    public DbSet<MaterialReservation> MaterialReservation => Set<MaterialReservation>();

    // Quality Check & Inward Returns
    public DbSet<QualityCheck> QualityCheck => Set<QualityCheck>();
    public DbSet<QualityCheckItem> QualityCheckItem => Set<QualityCheckItem>();
    public DbSet<QualityCheckParameter> QualityCheckParameter => Set<QualityCheckParameter>();
    public DbSet<InwardReturn> InwardReturn => Set<InwardReturn>();
    public DbSet<InwardReturnItem> InwardReturnItem => Set<InwardReturnItem>();

    // Module 07: Production Execution
    public DbSet<ProductionOperation> ProductionOperation => Set<ProductionOperation>();
    public DbSet<ProductionOperationOperator> ProductionOperationOperator => Set<ProductionOperationOperator>();
    public DbSet<JobCard> JobCard => Set<JobCard>();
    public DbSet<JobCardOperation> JobCardOperation => Set<JobCardOperation>();
    public DbSet<JobCardWorker> JobCardWorker => Set<JobCardWorker>();
    public DbSet<BilletHeatingCharge> BilletHeatingCharge => Set<BilletHeatingCharge>();
    public DbSet<BilletHeatingChargeItem> BilletHeatingChargeItem => Set<BilletHeatingChargeItem>();
    public DbSet<ExtrusionRun> ExtrusionRun => Set<ExtrusionRun>();
    public DbSet<ExtrusionRunItem> ExtrusionRunItem => Set<ExtrusionRunItem>();
    public DbSet<ExtrusionRunParameter> ExtrusionRunParameter => Set<ExtrusionRunParameter>();
    public DbSet<CoolingLog> CoolingLog => Set<CoolingLog>();
    public DbSet<StretchingLog> StretchingLog => Set<StretchingLog>();
    public DbSet<ProductionBatch> ProductionBatch => Set<ProductionBatch>();
    public DbSet<CuttingLog> CuttingLog => Set<CuttingLog>();
    public DbSet<CuttingLogItem> CuttingLogItem => Set<CuttingLogItem>();
    public DbSet<ProductionOutput> ProductionOutput => Set<ProductionOutput>();
    public DbSet<ProductionRejection> ProductionRejection => Set<ProductionRejection>();
    public DbSet<DocumentSequence> DocumentSequence => Set<DocumentSequence>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        modelBuilder.ConfigurePerformanceIndexes();
    }
}

