using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

namespace Arna.Aluminium.Extrusion.Web.Services.Core;

public class WipAndTraceabilityService(HttpService http) : IWipAndTraceabilityService
{
    public async Task<List<WipBatchDto>> GetBatchesAsync() =>
        await http.GetAsync<List<WipBatchDto>>("api/wip-traceability/batches") ?? new();

    public async Task<List<WipTransferDto>> GetTransfersAsync() =>
        await http.GetAsync<List<WipTransferDto>>("api/wip-traceability/transfers") ?? new();

    public Task<BatchTraceabilityDto?> GetTraceabilityAsync(int wipBatchId) =>
        http.GetAsync<BatchTraceabilityDto>($"api/wip-traceability/traceability/{wipBatchId}");

    public Task<Result<int>> CreateFromOutputAsync(CreateWipFromOutputDto dto) =>
        http.PostResultAsync<CreateWipFromOutputDto, int>("api/wip-traceability/batches/from-output", dto);

    public Task<Result<int>> CreateTransferAsync(CreateWipTransferDto dto) =>
        http.PostResultAsync<CreateWipTransferDto, int>("api/wip-traceability/transfers", dto);

    public Task<Result<int>> DispatchTransferAsync(int transferId) =>
        http.PostResultAsync<object, int>($"api/wip-traceability/transfers/{transferId}/dispatch", new { });

    public Task<Result<int>> ReceiveTransferAsync(ReceiveWipTransferDto dto) =>
        http.PostResultAsync<ReceiveWipTransferDto, int>("api/wip-traceability/transfers/receive", dto);

    public Task<Result<int>> SplitBatchAsync(SplitWipBatchDto dto) =>
        http.PostResultAsync<SplitWipBatchDto, int>("api/wip-traceability/batches/split", dto);

    public Task<Result<int>> RecoverScrapAsync(CreateScrapRecoveryDto dto) =>
        http.PostResultAsync<CreateScrapRecoveryDto, int>("api/wip-traceability/scrap/recover", dto);
}

public class HeatTreatmentAndAgeingService(HttpService http) : IHeatTreatmentAndAgeingService
{
    public async Task<List<AgeingPlanDto>> GetPlansAsync() =>
        await http.GetAsync<List<AgeingPlanDto>>("api/heat-treatment/plans") ?? new();

    public async Task<List<AgeingBatchDto>> GetBatchesAsync() =>
        await http.GetAsync<List<AgeingBatchDto>>("api/heat-treatment/batches") ?? new();

    public Task<Result<int>> CreatePlanAsync(CreateAgeingPlanDto dto) =>
        http.PostResultAsync<CreateAgeingPlanDto, int>("api/heat-treatment/plans", dto);

    public Task<Result<int>> CreateBatchAsync(CreateAgeingBatchDto dto) =>
        http.PostResultAsync<CreateAgeingBatchDto, int>("api/heat-treatment/batches", dto);

    public Task<Result<int>> CompleteBatchAsync(CompleteAgeingBatchDto dto) =>
        http.PostResultAsync<CompleteAgeingBatchDto, int>("api/heat-treatment/batches/complete", dto);
}

public class QualityManagementService(HttpService http) : IQualityManagementService
{
    public async Task<List<QualityParameterMasterDto>> GetParametersAsync() =>
        await http.GetAsync<List<QualityParameterMasterDto>>("api/quality-management/parameters") ?? new();

    public Task<Result<int>> CreateParameterAsync(CreateQualityParameterDto dto) =>
        http.PostResultAsync<CreateQualityParameterDto, int>("api/quality-management/parameters", dto);

    public async Task<List<QualityPlanDto>> GetPlansAsync() =>
        await http.GetAsync<List<QualityPlanDto>>("api/quality-management/plans") ?? new();

    public Task<Result<int>> CreatePlanAsync(CreateQualityPlanDto dto) =>
        http.PostResultAsync<CreateQualityPlanDto, int>("api/quality-management/plans", dto);

    public async Task<List<QualityReleaseDto>> GetReleasesAsync() =>
        await http.GetAsync<List<QualityReleaseDto>>("api/quality-management/releases") ?? new();

    public Task<Result<int>> CreateReleaseSplitAsync(CreateQualityReleaseSplitDto dto) =>
        http.PostResultAsync<CreateQualityReleaseSplitDto, int>("api/quality-management/releases/split", dto);

    public async Task<List<NonConformanceDto>> GetNonConformancesAsync() =>
        await http.GetAsync<List<NonConformanceDto>>("api/quality-management/non-conformances") ?? new();

    public async Task<List<ReworkOrderDto>> GetReworkOrdersAsync() =>
        await http.GetAsync<List<ReworkOrderDto>>("api/quality-management/rework-orders") ?? new();

    public Task<Result<int>> CreateReworkOrderAsync(CreateReworkOrderDto dto) =>
        http.PostResultAsync<CreateReworkOrderDto, int>("api/quality-management/rework-orders", dto);

    public Task<Result<int>> CompleteReworkOrderAsync(CompleteReworkOrderDto dto) =>
        http.PostResultAsync<CompleteReworkOrderDto, int>("api/quality-management/rework-orders/complete", dto);

    public async Task<List<ProductionQualityCheckDto>> GetProductionChecksAsync(string? subjectType = null)
    {
        var url = string.IsNullOrWhiteSpace(subjectType)
            ? "api/quality-management/production-checks"
            : $"api/quality-management/production-checks?subjectType={Uri.EscapeDataString(subjectType)}";
        return await http.GetAsync<List<ProductionQualityCheckDto>>(url) ?? new();
    }

    public async Task<Result<ProductionQualityCheckDto>> GetProductionCheckByIdAsync(int id) =>
        await http.GetAsync<Result<ProductionQualityCheckDto>>($"api/quality-management/production-checks/{id}")
        ?? Result<ProductionQualityCheckDto>.Failure("Production quality check not found.");

    public Task<Result<int>> SaveProductionCheckAsync(SaveProductionQualityCheckDto dto) =>
        http.PostResultAsync<SaveProductionQualityCheckDto, int>("api/quality-management/production-checks", dto);

    public Task<Result<int>> CompleteProductionCheckAsync(CompleteProductionQualityCheckDto dto) =>
        http.PostResultAsync<CompleteProductionQualityCheckDto, int>("api/quality-management/production-checks/complete", dto);
}

public class SurfaceTreatmentAndFinishingService(HttpService http) : ISurfaceTreatmentAndFinishingService
{
    public async Task<List<SurfaceTreatmentOrderDto>> GetOrdersAsync() =>
        await http.GetAsync<List<SurfaceTreatmentOrderDto>>("api/surface-treatment/orders") ?? new();

    public Task<Result<int>> CreateOrderAsync(CreateSurfaceTreatmentOrderDto dto) =>
        http.PostResultAsync<CreateSurfaceTreatmentOrderDto, int>("api/surface-treatment/orders", dto);

    public async Task<List<SurfaceVendorMovementDto>> GetVendorMovementsAsync(int surfaceTreatmentItemId = 0) =>
        await http.GetAsync<List<SurfaceVendorMovementDto>>(
            $"api/surface-treatment/vendor-movements?surfaceTreatmentItemId={surfaceTreatmentItemId}") ?? new();

    public Task<Result<int>> RecordVendorMovementAsync(RecordSurfaceVendorMovementDto dto) =>
        http.PostResultAsync<RecordSurfaceVendorMovementDto, int>("api/surface-treatment/vendor-movements", dto);

    public Task<Result<int>> CompleteItemAsync(CompleteSurfaceTreatmentItemDto dto) =>
        http.PostResultAsync<CompleteSurfaceTreatmentItemDto, int>("api/surface-treatment/items/complete", dto);
}

public class PackingAndFinishedGoodsService(HttpService http) : IPackingAndFinishedGoodsService
{
    public async Task<List<PackingOrderDto>> GetOrdersAsync() =>
        await http.GetAsync<List<PackingOrderDto>>("api/packing-finished-goods/orders") ?? new();

    public Task<Result<int>> CreateOrderAsync(CreatePackingOrderDto dto) =>
        http.PostResultAsync<CreatePackingOrderDto, int>("api/packing-finished-goods/orders", dto);

    public async Task<List<BundleDto>> GetBundlesAsync() =>
        await http.GetAsync<List<BundleDto>>("api/packing-finished-goods/bundles") ?? new();

    public Task<Result<int>> CreateBundleAsync(CreateBundleDto dto) =>
        http.PostResultAsync<CreateBundleDto, int>("api/packing-finished-goods/bundles", dto);

    public Task<Result<int>> RecordMaterialUsageAsync(RecordPackingMaterialUsageDto dto) =>
        http.PostResultAsync<RecordPackingMaterialUsageDto, int>("api/packing-finished-goods/bundles/material-usage", dto);

    public Task<Result<int>> VerifyBundleAsync(VerifyBundleDto dto) =>
        http.PostResultAsync<VerifyBundleDto, int>("api/packing-finished-goods/bundles/verify", dto);

    public async Task<List<FinishedGoodsReceiptDto>> GetReceiptsAsync() =>
        await http.GetAsync<List<FinishedGoodsReceiptDto>>("api/packing-finished-goods/receipts") ?? new();

    public Task<Result<int>> CreateReceiptAsync(CreateFinishedGoodsReceiptDto dto) =>
        http.PostResultAsync<CreateFinishedGoodsReceiptDto, int>("api/packing-finished-goods/receipts", dto);

    public Task<Result<int>> MoveBundleAsync(MoveFinishedGoodsBundleDto dto) =>
        http.PostResultAsync<MoveFinishedGoodsBundleDto, int>("api/packing-finished-goods/bundles/move", dto);
}

public class MeltingAndCastingService(HttpService http) : IMeltingAndCastingService
{
    public async Task<List<MeltingBatchDto>> GetMeltingBatchesAsync() =>
        await http.GetAsync<List<MeltingBatchDto>>("api/melting-casting/melting-batches") ?? new();

    public Task<Result<int>> CreateMeltingBatchAsync(CreateMeltingBatchDto dto) =>
        http.PostResultAsync<CreateMeltingBatchDto, int>("api/melting-casting/melting-batches", dto);

    public Task<Result<int>> RecordChemistryAsync(RecordMeltingChemistryDto dto) =>
        http.PostResultAsync<RecordMeltingChemistryDto, int>("api/melting-casting/melting-batches/chemistry", dto);

    public async Task<List<CastingBatchDto>> GetCastingBatchesAsync() =>
        await http.GetAsync<List<CastingBatchDto>>("api/melting-casting/casting-batches") ?? new();

    public Task<Result<int>> CreateCastingBatchAsync(CreateCastingBatchDto dto) =>
        http.PostResultAsync<CreateCastingBatchDto, int>("api/melting-casting/casting-batches", dto);

    public Task<Result<int>> CompleteCastingBatchAsync(CompleteCastingBatchDto dto) =>
        http.PostResultAsync<CompleteCastingBatchDto, int>("api/melting-casting/casting-batches/complete", dto);

    public async Task<List<HomogenizationBatchDto>> GetHomogenizationBatchesAsync() =>
        await http.GetAsync<List<HomogenizationBatchDto>>("api/melting-casting/homogenization-batches") ?? new();

    public Task<Result<int>> CompleteHomogenizationItemAsync(CompleteHomogenizationItemDto dto) =>
        http.PostResultAsync<CompleteHomogenizationItemDto, int>("api/melting-casting/homogenization-items/complete", dto);
}
