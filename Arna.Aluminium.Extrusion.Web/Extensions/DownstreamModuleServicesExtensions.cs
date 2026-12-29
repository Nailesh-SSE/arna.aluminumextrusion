using Microsoft.Extensions.DependencyInjection;

namespace Arna.Aluminium.Extrusion.Web.Extensions;

public static class DownstreamModuleServicesExtensions
{
    public static IServiceCollection AddDownstreamTableServices(this IServiceCollection services)
    {
        services.AddScoped<Interfaces.Core.WipAndTraceability.IBatchGenealogyService, Services.Core.WipAndTraceability.BatchGenealogyService>();
        services.AddScoped<Interfaces.Core.WipAndTraceability.IProductionBatchRawMaterialService, Services.Core.WipAndTraceability.ProductionBatchRawMaterialService>();
        services.AddScoped<Interfaces.Core.WipAndTraceability.IScrapRecoveryService, Services.Core.WipAndTraceability.ScrapRecoveryService>();
        services.AddScoped<Interfaces.Core.WipAndTraceability.IWIPBatchService, Services.Core.WipAndTraceability.WIPBatchService>();
        services.AddScoped<Interfaces.Core.WipAndTraceability.IWIPTransactionService, Services.Core.WipAndTraceability.WIPTransactionService>();
        services.AddScoped<Interfaces.Core.WipAndTraceability.IWIPTransferService, Services.Core.WipAndTraceability.WIPTransferService>();
        services.AddScoped<Interfaces.Core.WipAndTraceability.IWIPTransferReceiptService, Services.Core.WipAndTraceability.WIPTransferReceiptService>();
        services.AddScoped<Interfaces.Core.HeatTreatmentAndAgeing.IAgeingBatchService, Services.Core.HeatTreatmentAndAgeing.AgeingBatchService>();
        services.AddScoped<Interfaces.Core.HeatTreatmentAndAgeing.IAgeingBatchItemService, Services.Core.HeatTreatmentAndAgeing.AgeingBatchItemService>();
        services.AddScoped<Interfaces.Core.HeatTreatmentAndAgeing.IAgeingPlanService, Services.Core.HeatTreatmentAndAgeing.AgeingPlanService>();
        services.AddScoped<Interfaces.Core.HeatTreatmentAndAgeing.IAgeingPlanItemService, Services.Core.HeatTreatmentAndAgeing.AgeingPlanItemService>();
        services.AddScoped<Interfaces.Core.HeatTreatmentAndAgeing.IAgeingTemperatureLogService, Services.Core.HeatTreatmentAndAgeing.AgeingTemperatureLogService>();
        services.AddScoped<Interfaces.Core.QualityManagement.INonConformanceService, Services.Core.QualityManagement.NonConformanceService>();
        services.AddScoped<Interfaces.Core.QualityManagement.IProductionQualityCheckService, Services.Core.QualityManagement.ProductionQualityCheckService>();
        services.AddScoped<Interfaces.Core.QualityManagement.IQualityInspectionResultService, Services.Core.QualityManagement.QualityInspectionResultService>();
        services.AddScoped<Interfaces.Core.QualityManagement.IQualityInspectionSampleService, Services.Core.QualityManagement.QualityInspectionSampleService>();
        services.AddScoped<Interfaces.Core.QualityManagement.IQualityMeasurementService, Services.Core.QualityManagement.QualityMeasurementService>();
        services.AddScoped<Interfaces.Core.QualityManagement.IQualityParameterMasterService, Services.Core.QualityManagement.QualityParameterMasterService>();
        services.AddScoped<Interfaces.Core.QualityManagement.IQualityPlanService, Services.Core.QualityManagement.QualityPlanService>();
        services.AddScoped<Interfaces.Core.QualityManagement.IQualityPlanCheckpointService, Services.Core.QualityManagement.QualityPlanCheckpointService>();
        services.AddScoped<Interfaces.Core.QualityManagement.IQualityPlanCheckpointParameterService, Services.Core.QualityManagement.QualityPlanCheckpointParameterService>();
        services.AddScoped<Interfaces.Core.QualityManagement.IQualityReleaseService, Services.Core.QualityManagement.QualityReleaseService>();
        services.AddScoped<Interfaces.Core.QualityManagement.IReworkOrderService, Services.Core.QualityManagement.ReworkOrderService>();
        services.AddScoped<Interfaces.Core.QualityManagement.IReworkResultService, Services.Core.QualityManagement.ReworkResultService>();
        services.AddScoped<Interfaces.Core.SurfaceTreatmentAndFinishing.ISurfaceTreatmentItemService, Services.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentItemService>();
        services.AddScoped<Interfaces.Core.SurfaceTreatmentAndFinishing.ISurfaceTreatmentOrderService, Services.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrderService>();
        services.AddScoped<Interfaces.Core.SurfaceTreatmentAndFinishing.ISurfaceTreatmentProcessLogService, Services.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentProcessLogService>();
        services.AddScoped<Interfaces.Core.SurfaceTreatmentAndFinishing.ISurfaceVendorMovementService, Services.Core.SurfaceTreatmentAndFinishing.SurfaceVendorMovementService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IBarcodeLabelService, Services.Core.PackingAndFinishedGoods.BarcodeLabelService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IBundleService, Services.Core.PackingAndFinishedGoods.BundleService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IBundleItemService, Services.Core.PackingAndFinishedGoods.BundleItemService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IBundleTareWeightService, Services.Core.PackingAndFinishedGoods.BundleTareWeightService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IFinishedGoodsReceiptService, Services.Core.PackingAndFinishedGoods.FinishedGoodsReceiptService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IFinishedGoodsReceiptItemService, Services.Core.PackingAndFinishedGoods.FinishedGoodsReceiptItemService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IFinishedGoodsTransactionService, Services.Core.PackingAndFinishedGoods.FinishedGoodsTransactionService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IPackingMaterialUsageService, Services.Core.PackingAndFinishedGoods.PackingMaterialUsageService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IPackingOrderService, Services.Core.PackingAndFinishedGoods.PackingOrderService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IPackingOrderItemService, Services.Core.PackingAndFinishedGoods.PackingOrderItemService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IPackingSpecificationService, Services.Core.PackingAndFinishedGoods.PackingSpecificationService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IPackingSpecificationMaterialService, Services.Core.PackingAndFinishedGoods.PackingSpecificationMaterialService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IPackingTypeMaterialService, Services.Core.PackingAndFinishedGoods.PackingTypeMaterialService>();
        services.AddScoped<Interfaces.Core.PackingAndFinishedGoods.IPackingVerificationService, Services.Core.PackingAndFinishedGoods.PackingVerificationService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.IBilletCastMasterService, Services.Core.MeltingAndCasting.BilletCastMasterService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.ICastingBatchService, Services.Core.MeltingAndCasting.CastingBatchService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.ICastingChemicalCompositionService, Services.Core.MeltingAndCasting.CastingChemicalCompositionService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.ICastingRejectionService, Services.Core.MeltingAndCasting.CastingRejectionService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.IHomogenizationBatchService, Services.Core.MeltingAndCasting.HomogenizationBatchService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.IHomogenizationBatchItemService, Services.Core.MeltingAndCasting.HomogenizationBatchItemService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.IHomogenizationTemperatureLogService, Services.Core.MeltingAndCasting.HomogenizationTemperatureLogService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.IMeltingBatchService, Services.Core.MeltingAndCasting.MeltingBatchService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.IMeltingChemicalCompositionService, Services.Core.MeltingAndCasting.MeltingChemicalCompositionService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.IMeltingObservationService, Services.Core.MeltingAndCasting.MeltingObservationService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.IMeltingOutputService, Services.Core.MeltingAndCasting.MeltingOutputService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.IMeltingProcessLogService, Services.Core.MeltingAndCasting.MeltingProcessLogService>();
        services.AddScoped<Interfaces.Core.MeltingAndCasting.IMeltingRawMaterialService, Services.Core.MeltingAndCasting.MeltingRawMaterialService>();
        return services;
    }
}