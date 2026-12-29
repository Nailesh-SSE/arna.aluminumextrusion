using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IWipAndTraceabilityService
{
    Task<List<WipBatchDto>> GetBatchesAsync();
    Task<List<WipTransferDto>> GetTransfersAsync();
    Task<BatchTraceabilityDto?> GetTraceabilityAsync(int wipBatchId);
    Task<Result<int>> CreateFromOutputAsync(CreateWipFromOutputDto dto);
    Task<Result<int>> CreateTransferAsync(CreateWipTransferDto dto);
    Task<Result<int>> DispatchTransferAsync(int transferId);
    Task<Result<int>> ReceiveTransferAsync(ReceiveWipTransferDto dto);
    Task<Result<int>> SplitBatchAsync(SplitWipBatchDto dto);
    Task<Result<int>> RecoverScrapAsync(CreateScrapRecoveryDto dto);
}

public interface IHeatTreatmentAndAgeingService
{
    Task<List<AgeingPlanDto>> GetPlansAsync();
    Task<List<AgeingBatchDto>> GetBatchesAsync();
    Task<Result<int>> CreatePlanAsync(CreateAgeingPlanDto dto);
    Task<Result<int>> CreateBatchAsync(CreateAgeingBatchDto dto);
    Task<Result<int>> CompleteBatchAsync(CompleteAgeingBatchDto dto);
}

public interface IQualityManagementService
{
    Task<List<QualityParameterMasterDto>> GetParametersAsync();
    Task<Result<int>> CreateParameterAsync(CreateQualityParameterDto dto);
    Task<List<QualityPlanDto>> GetPlansAsync();
    Task<Result<int>> CreatePlanAsync(CreateQualityPlanDto dto);
    Task<List<QualityReleaseDto>> GetReleasesAsync();
    Task<Result<int>> CreateReleaseSplitAsync(CreateQualityReleaseSplitDto dto);
    Task<List<NonConformanceDto>> GetNonConformancesAsync();
    Task<List<ReworkOrderDto>> GetReworkOrdersAsync();
    Task<Result<int>> CreateReworkOrderAsync(CreateReworkOrderDto dto);
    Task<Result<int>> CompleteReworkOrderAsync(CompleteReworkOrderDto dto);
    Task<List<ProductionQualityCheckDto>> GetProductionChecksAsync(string? subjectType = null);
    Task<Result<ProductionQualityCheckDto>> GetProductionCheckByIdAsync(int id);
    Task<Result<int>> SaveProductionCheckAsync(SaveProductionQualityCheckDto dto);
    Task<Result<int>> CompleteProductionCheckAsync(CompleteProductionQualityCheckDto dto);
}

public interface ISurfaceTreatmentAndFinishingService
{
    Task<List<SurfaceTreatmentOrderDto>> GetOrdersAsync();
    Task<Result<int>> CreateOrderAsync(CreateSurfaceTreatmentOrderDto dto);
    Task<List<SurfaceVendorMovementDto>> GetVendorMovementsAsync(int surfaceTreatmentItemId = 0);
    Task<Result<int>> RecordVendorMovementAsync(RecordSurfaceVendorMovementDto dto);
    Task<Result<int>> CompleteItemAsync(CompleteSurfaceTreatmentItemDto dto);
}

public interface IPackingAndFinishedGoodsService
{
    Task<List<PackingOrderDto>> GetOrdersAsync();
    Task<Result<int>> CreateOrderAsync(CreatePackingOrderDto dto);
    Task<List<BundleDto>> GetBundlesAsync();
    Task<Result<int>> CreateBundleAsync(CreateBundleDto dto);
    Task<Result<int>> RecordMaterialUsageAsync(RecordPackingMaterialUsageDto dto);
    Task<Result<int>> VerifyBundleAsync(VerifyBundleDto dto);
    Task<List<FinishedGoodsReceiptDto>> GetReceiptsAsync();
    Task<Result<int>> CreateReceiptAsync(CreateFinishedGoodsReceiptDto dto);
    Task<Result<int>> MoveBundleAsync(MoveFinishedGoodsBundleDto dto);
}

public interface IMeltingAndCastingService
{
    Task<List<MeltingBatchDto>> GetMeltingBatchesAsync();
    Task<Result<int>> CreateMeltingBatchAsync(CreateMeltingBatchDto dto);
    Task<Result<int>> RecordChemistryAsync(RecordMeltingChemistryDto dto);
    Task<List<CastingBatchDto>> GetCastingBatchesAsync();
    Task<Result<int>> CreateCastingBatchAsync(CreateCastingBatchDto dto);
    Task<Result<int>> CompleteCastingBatchAsync(CompleteCastingBatchDto dto);
    Task<List<HomogenizationBatchDto>> GetHomogenizationBatchesAsync();
    Task<Result<int>> CompleteHomogenizationItemAsync(CompleteHomogenizationItemDto dto);
}
