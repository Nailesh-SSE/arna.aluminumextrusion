using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace Arna.Aluminium.Extrusion.Application.Common.Interfaces;

/// <summary>
/// Abstraction over IApplicationDbContext to decouple Application handlers from Infrastructure.
/// </summary>
public interface IApplicationDbContext
{
    DatabaseFacade Database { get; }

    // Access Control Masters
    DbSet<BatchGenealogy> BatchGenealogy { get; }
    DbSet<ProductionBatchRawMaterial> ProductionBatchRawMaterial { get; }
    DbSet<ScrapRecovery> ScrapRecovery { get; }
    DbSet<WIPBatch> WIPBatch { get; }
    DbSet<WIPTransaction> WIPTransaction { get; }
    DbSet<WIPTransfer> WIPTransfer { get; }
    DbSet<WIPTransferReceipt> WIPTransferReceipt { get; }
    DbSet<AgeingBatch> AgeingBatch { get; }
    DbSet<AgeingBatchItem> AgeingBatchItem { get; }
    DbSet<AgeingPlan> AgeingPlan { get; }
    DbSet<AgeingPlanItem> AgeingPlanItem { get; }
    DbSet<AgeingTemperatureLog> AgeingTemperatureLog { get; }
    DbSet<NonConformance> NonConformance { get; }
    DbSet<QualityInspectionResult> QualityInspectionResult { get; }
    DbSet<QualityInspectionSample> QualityInspectionSample { get; }
    DbSet<QualityMeasurement> QualityMeasurement { get; }
    DbSet<QualityParameterMaster> QualityParameterMaster { get; }
    DbSet<ProductionQualityCheck> ProductionQualityCheck { get; }
    DbSet<QualityPlan> QualityPlan { get; }
    DbSet<QualityPlanCheckpoint> QualityPlanCheckpoint { get; }
    DbSet<QualityPlanCheckpointParameter> QualityPlanCheckpointParameter { get; }
    DbSet<QualityRelease> QualityRelease { get; }
    DbSet<ReworkOrder> ReworkOrder { get; }
    DbSet<ReworkResult> ReworkResult { get; }
    DbSet<SurfaceTreatmentItem> SurfaceTreatmentItem { get; }
    DbSet<SurfaceTreatmentOrder> SurfaceTreatmentOrder { get; }
    DbSet<SurfaceTreatmentProcessLog> SurfaceTreatmentProcessLog { get; }
    DbSet<SurfaceVendorMovement> SurfaceVendorMovement { get; }
    DbSet<BarcodeLabel> BarcodeLabel { get; }
    DbSet<Bundle> Bundle { get; }
    DbSet<BundleItem> BundleItem { get; }
    DbSet<BundleTareWeight> BundleTareWeight { get; }
    DbSet<FinishedGoodsReceipt> FinishedGoodsReceipt { get; }
    DbSet<FinishedGoodsReceiptItem> FinishedGoodsReceiptItem { get; }
    DbSet<FinishedGoodsTransaction> FinishedGoodsTransaction { get; }
    DbSet<PackingMaterialUsage> PackingMaterialUsage { get; }
    DbSet<PackingOrder> PackingOrder { get; }
    DbSet<PackingOrderItem> PackingOrderItem { get; }
    DbSet<PackingSpecification> PackingSpecification { get; }
    DbSet<PackingSpecificationMaterial> PackingSpecificationMaterial { get; }
    DbSet<PackingTypeMaterial> PackingTypeMaterial { get; }
    DbSet<PackingVerification> PackingVerification { get; }
    DbSet<BilletCastMaster> BilletCastMaster { get; }
    DbSet<CastingBatch> CastingBatch { get; }
    DbSet<CastingChemicalComposition> CastingChemicalComposition { get; }
    DbSet<CastingRejection> CastingRejection { get; }
    DbSet<HomogenizationBatch> HomogenizationBatch { get; }
    DbSet<HomogenizationBatchItem> HomogenizationBatchItem { get; }
    DbSet<HomogenizationTemperatureLog> HomogenizationTemperatureLog { get; }
    DbSet<MeltingBatch> MeltingBatch { get; }
    DbSet<MeltingChemicalComposition> MeltingChemicalComposition { get; }
    DbSet<MeltingObservation> MeltingObservation { get; }
    DbSet<MeltingOutput> MeltingOutput { get; }
    DbSet<MeltingProcessLog> MeltingProcessLog { get; }
    DbSet<MeltingRawMaterial> MeltingRawMaterial { get; }

    DbSet<Company> Company { get; }
    DbSet<Branch> Branch { get; }
    DbSet<Configuration> Configuration { get; }
    DbSet<Forms> Forms { get; }
    DbSet<FormBusinessRules> FormBusinessRules { get; }
    DbSet<FormRulesPermission> FormRulesPermission { get; }
    DbSet<Role> Role { get; }
    DbSet<Users> Users { get; }
    DbSet<UsersInRole> UsersInRole { get; }
    DbSet<State> State { get; }
    DbSet<Plant> Plant { get; }

    // Core Domain Masters
    DbSet<Machine> Machine { get; }
    DbSet<MachineProcessMapping> MachineProcessMapping { get; }
    DbSet<MachineType> MachineType { get; }
    DbSet<EntityRemark> EntityRemark { get; }
    DbSet<ReasonCode> ReasonCode { get; }
    DbSet<ProcessMaster> ProcessMaster { get; }
    DbSet<ProcessRouteMaster> ProcessRouteMaster { get; }
    DbSet<ProcessRouteStep> ProcessRouteStep { get; }
    DbSet<StatusMaster> StatusMaster { get; }
    DbSet<Uom> Uom { get; }
    DbSet<Warehouse> Warehouse { get; }
    DbSet<WarehouseLocation> WarehouseLocation { get; }

    // Product & Technical Masters
    DbSet<Alloy> Alloy { get; }
    DbSet<Category> Category { get; }
    DbSet<DieMaster> DieMaster { get; }
    DbSet<FinishMaster> FinishMaster { get; }
    DbSet<FinishTreatmentMapping> FinishTreatmentMapping { get; }
    DbSet<ItemMaster> ItemMaster { get; }
    DbSet<ItemPlantMapping> ItemPlantMapping { get; }
    DbSet<PackingMaterial> PackingMaterial { get; }
    DbSet<PackingType> PackingType { get; }
    DbSet<ProfileDimension> ProfileDimension { get; }
    DbSet<ProfileMaster> ProfileMaster { get; }
    DbSet<ProfilePlantMapping> ProfilePlantMapping { get; }
    DbSet<ProfileTolerance> ProfileTolerance { get; }
    DbSet<Temper> Temper { get; }
    DbSet<TreatmentMaster> TreatmentMaster { get; }

    // Tooling Lifecycle
    DbSet<DieBluePrints> DieBluePrints { get; }
    DbSet<DiePreparation> DiePreparation { get; }
    DbSet<DieTrial> DieTrial { get; }

    // Order & Technical Review
    DbSet<Customer> Customer { get; }
    DbSet<CustomerDeliveryAddress> CustomerDeliveryAddress { get; }
    DbSet<SalesOrder> SalesOrder { get; }
    DbSet<SalesOrderItem> SalesOrderItem { get; }
    DbSet<TechnicalFeasibilityReview> TechnicalFeasibilityReview { get; }

    // BOM & Process Routing
    DbSet<BillOfMaterial> BillOfMaterial { get; }
    DbSet<BillOfMaterialItem> BillOfMaterialItem { get; }
    DbSet<BOMDieAssignment> BOMDieAssignment { get; }

    // Module 05: Inventory, Procurement & Production Orders
    DbSet<Supplier> Supplier { get; }
    DbSet<ProductionOrder> ProductionOrder { get; }
    DbSet<ProductionOrderItem> ProductionOrderItem { get; }
    DbSet<GoodsReceipt> GoodsReceipt { get; }
    DbSet<GoodsReceiptItem> GoodsReceiptItem { get; }
    DbSet<RawMaterialLot> RawMaterialLot { get; }
    DbSet<StockBalance> StockBalance { get; }
    DbSet<MaterialRequest> MaterialRequest { get; }
    DbSet<MaterialRequestItem> MaterialRequestItem { get; }
    DbSet<MaterialIssue> MaterialIssue { get; }
    DbSet<MaterialIssueItem> MaterialIssueItem { get; }
    DbSet<MaterialReservation> MaterialReservation { get; }

    // Module 06: Quality Check & Inward Returns
    DbSet<QualityCheck> QualityCheck { get; }
    DbSet<QualityCheckItem> QualityCheckItem { get; }
    DbSet<QualityCheckParameter> QualityCheckParameter { get; }
    DbSet<InwardReturn> InwardReturn { get; }
    DbSet<InwardReturnItem> InwardReturnItem { get; }

    // Module 07: Production Execution
    DbSet<ProductionOperation> ProductionOperation { get; }
    DbSet<ProductionOperationOperator> ProductionOperationOperator { get; }
    DbSet<JobCard> JobCard { get; }
    DbSet<JobCardOperation> JobCardOperation { get; }
    DbSet<JobCardWorker> JobCardWorker { get; }
    DbSet<BilletHeatingCharge> BilletHeatingCharge { get; }
    DbSet<BilletHeatingChargeItem> BilletHeatingChargeItem { get; }
    DbSet<ExtrusionRun> ExtrusionRun { get; }
    DbSet<ExtrusionRunItem> ExtrusionRunItem { get; }
    DbSet<ExtrusionRunParameter> ExtrusionRunParameter { get; }
    DbSet<CoolingLog> CoolingLog { get; }
    DbSet<StretchingLog> StretchingLog { get; }
    DbSet<ProductionBatch> ProductionBatch { get; }
    DbSet<CuttingLog> CuttingLog { get; }
    DbSet<CuttingLogItem> CuttingLogItem { get; }
    DbSet<ProductionOutput> ProductionOutput { get; }
    DbSet<ProductionRejection> ProductionRejection { get; }
    DbSet<DocumentSequence> DocumentSequence { get; }

    void SetRowVersionOriginalValue<TEntity>(TEntity entity, byte[]? rowVersion) where TEntity : class;
    Task<IDbContextTransaction?> BeginTransactionIfRelationalAsync(CancellationToken cancellationToken = default);
    Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> operation, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
