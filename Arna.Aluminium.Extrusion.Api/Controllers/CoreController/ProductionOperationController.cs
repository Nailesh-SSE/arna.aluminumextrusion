using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOperation.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/productionoperation")]
public class ProductionOperationController : ControllerBase
{
    private readonly ISender _sender;
    public ProductionOperationController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<ProductionOperationDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int? pageNumber = null, [FromQuery] int? pageSize = null, [FromQuery] string? searchTerm = null)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        return Ok(await _sender.Send(new GetAllProductionOperationsQuery(effBranchId, effPlantId, allowedPlants, filterByUserId, pageNumber, pageSize, searchTerm, AllowedBranchIds: allowedBranchIds)));
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<ProductionOperationDto>>> GetPaged([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50, [FromQuery] string? searchTerm = null, [FromQuery] string? sortBy = null, [FromQuery] bool sortDescending = false)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        return Ok(await _sender.Send(new GetPagedProductionOperationsQuery(effBranchId, effPlantId, allowedPlants, filterByUserId, new PagedQueryRequest(pageNumber, pageSize, searchTerm, sortBy, sortDescending), AllowedBranchIds: allowedBranchIds)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductionOperationDto>> GetById(int id)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var result = await _sender.Send(new GetProductionOperationByIdQuery(id));
        if (result == null || (effBranchId > 0 && result.BranchId != effBranchId) || (allowedPlants != null && allowedPlants.Any() && !allowedPlants.Contains(result.PlantId)))
            return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateProductionOperationDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        dto.CreatedBy = Request.ResolveUserId(dto.CreatedBy);
        var result = await _sender.Send(new CreateProductionOperationCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateProductionOperationDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new UpdateProductionOperationCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeleteProductionOperationCommand(id, Request.ResolveUserId(1)));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("workflow/jobcard/{jobCardId:int}")]
    public async Task<ActionResult<JobCardBilletContextDto>> GetJobCardBilletContext(int jobCardId)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        var result = await _sender.Send(new GetJobCardBilletContextQuery(jobCardId, effBranchId, allowedPlants, filterByUserId));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("workflow/heating-context")]
    public async Task<ActionResult<HeatingContextDto>> GetHeatingContext([FromQuery] int materialIssueId, [FromQuery] int? excludeChargeId = null)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var result = await _sender.Send(new GetHeatingContextQuery(materialIssueId, excludeChargeId, effBranchId, allowedPlants));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("workflow/extrusion-context")]
    public async Task<ActionResult<ExtrusionContextDto>> GetExtrusionContext([FromQuery] int productionOperationId, [FromQuery] int? excludeRunId = null)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        var result = await _sender.Send(new GetExtrusionContextQuery(productionOperationId, excludeRunId, effBranchId, allowedPlants, filterByUserId));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("workflow/cooling-context")]
    public async Task<ActionResult<CoolingContextDto>> GetCoolingContext([FromQuery] int extrusionRunId, [FromQuery] int? excludeCoolingId = null)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        var result = await _sender.Send(new GetCoolingContextQuery(extrusionRunId, excludeCoolingId, effBranchId, allowedPlants, filterByUserId));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("workflow/stretching-context")]
    public async Task<ActionResult<StretchingContextDto>> GetStretchingContext([FromQuery] int extrusionRunId, [FromQuery] int? excludeStretchingId = null)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        var result = await _sender.Send(new GetStretchingContextQuery(extrusionRunId, excludeStretchingId, effBranchId, allowedPlants, filterByUserId));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("workflow/cutting-context")]
    public async Task<ActionResult<CuttingContextDto>> GetCuttingContext([FromQuery] int productionOperationId, [FromQuery] int? excludeCuttingId = null)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        var result = await _sender.Send(new GetCuttingContextQuery(productionOperationId, excludeCuttingId, effBranchId, allowedPlants, filterByUserId));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpGet("workflow/output-context")]
    public async Task<ActionResult<OutputRejectionContextDto>> GetOutputRejectionContext([FromQuery] int productionOperationId, [FromQuery] int productionBatchId, [FromQuery] int? excludeOutputId = null, [FromQuery] int? excludeRejectionId = null)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        var result = await _sender.Send(new GetOutputRejectionContextQuery(productionOperationId, productionBatchId, excludeOutputId, excludeRejectionId, effBranchId, allowedPlants, filterByUserId));
        return result == null ? NotFound() : Ok(result);
    }
}
