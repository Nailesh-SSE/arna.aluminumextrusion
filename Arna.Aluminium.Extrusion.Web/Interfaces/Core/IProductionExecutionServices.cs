using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IProductionOperationService
{
    Task<List<ProductionOperationDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<ProductionOperationDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<ProductionOperationDto?> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateProductionOperationDto model);
    Task<Result> UpdateAsync(UpdateProductionOperationDto model);
    Task<bool> DeleteAsync(int id);
    Task<JobCardBilletContextDto?> GetJobCardBilletContextAsync(int jobCardId);
    Task<HeatingContextDto?> GetHeatingContextAsync(int materialIssueId, int? excludeChargeId = null);
    Task<ExtrusionContextDto?> GetExtrusionContextAsync(int productionOperationId, int? excludeRunId = null);
    Task<CoolingContextDto?> GetCoolingContextAsync(int extrusionRunId, int? excludeCoolingId = null);
    Task<StretchingContextDto?> GetStretchingContextAsync(int extrusionRunId, int? excludeStretchingId = null);
    Task<CuttingContextDto?> GetCuttingContextAsync(int productionOperationId, int? excludeCuttingId = null);
    Task<OutputRejectionContextDto?> GetOutputRejectionContextAsync(int productionOperationId, int productionBatchId, int? excludeOutputId = null, int? excludeRejectionId = null);
    Task<Result> ClaimStageTaskAsync(string stageType, int recordId, int userId = 0);
    Task<Result> ReleaseStageTaskClaimAsync(string stageType, int recordId, int userId = 0);
}

public interface IJobCardService
{
    Task<List<JobCardDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<JobCardDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<JobCardDto?> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateJobCardDto model);
    Task<Result> UpdateAsync(UpdateJobCardDto model);
    Task<bool> DeleteAsync(int id);
}

public interface IBilletHeatingChargeService
{
    Task<List<BilletHeatingChargeDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<BilletHeatingChargeDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<BilletHeatingChargeDto?> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateBilletHeatingChargeDto model);
    Task<Result> UpdateAsync(UpdateBilletHeatingChargeDto model);
    Task<bool> DeleteAsync(int id);
}

public interface IExtrusionRunService
{
    Task<List<ExtrusionRunDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<ExtrusionRunDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<ExtrusionRunDto?> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateExtrusionRunDto model);
    Task<Result> UpdateAsync(UpdateExtrusionRunDto model);
    Task<bool> DeleteAsync(int id);
}

public interface ICoolingLogService
{
    Task<List<CoolingLogDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<CoolingLogDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<CoolingLogDto?> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateCoolingLogDto model);
    Task<Result> UpdateAsync(UpdateCoolingLogDto model);
    Task<bool> DeleteAsync(int id);
}

public interface IStretchingLogService
{
    Task<List<StretchingLogDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<StretchingLogDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<StretchingLogDto?> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateStretchingLogDto model);
    Task<Result> UpdateAsync(UpdateStretchingLogDto model);
    Task<bool> DeleteAsync(int id);
}

public interface IProductionBatchService
{
    Task<List<ProductionBatchDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<ProductionBatchDto?> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateProductionBatchDto model);
    Task<Result> UpdateAsync(UpdateProductionBatchDto model);
    Task<bool> DeleteAsync(int id);
}

public interface ICuttingLogService
{
    Task<List<CuttingLogDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<CuttingLogDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<CuttingLogDto?> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateCuttingLogDto model);
    Task<Result> UpdateAsync(UpdateCuttingLogDto model);
    Task<bool> DeleteAsync(int id);
}

public interface IProductionOutputService
{
    Task<List<ProductionOutputDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<ProductionOutputDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<ProductionOutputDto?> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateProductionOutputDto model);
    Task<Result> UpdateAsync(UpdateProductionOutputDto model);
    Task<bool> DeleteAsync(int id);
}

public interface IProductionRejectionService
{
    Task<List<ProductionRejectionDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<PagedResult<ProductionRejectionDto>> GetPagedAsync(PagedQueryRequest paging, int branchId = 0, int plantId = 0);
    Task<Result<int>> CreateAsync(CreateProductionRejectionDto model);
    Task<Result> UpdateAsync(UpdateProductionRejectionDto model);
    Task<bool> DeleteAsync(int id);
}
