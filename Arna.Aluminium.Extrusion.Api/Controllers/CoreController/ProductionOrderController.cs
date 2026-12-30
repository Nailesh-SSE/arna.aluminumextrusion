using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProductionOrder.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/productionorder")]
public class ProductionOrderController : ControllerBase
{
    private readonly ISender _sender;

    public ProductionOrderController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<ProductionOrderDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int? pageNumber = null, [FromQuery] int? pageSize = null, [FromQuery] string? searchTerm = null)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        var result = await _sender.Send(new GetAllProductionOrdersQuery(effBranchId, effPlantId, allowedPlants, pageNumber, pageSize, searchTerm, AllowedBranchIds: allowedBranchIds));
        return Ok(result);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<ProductionOrderDto>>> GetPaged([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50, [FromQuery] string? searchTerm = null, [FromQuery] string? sortBy = null, [FromQuery] bool sortDescending = false)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        return Ok(await _sender.Send(new GetPagedProductionOrdersQuery(effBranchId, effPlantId, allowedPlants, new PagedQueryRequest(pageNumber, pageSize, searchTerm, sortBy, sortDescending), AllowedBranchIds: allowedBranchIds)));
    }

    [HttpGet("ready-for-planning")]
    public async Task<ActionResult<List<SalesOrderReadyForPlanningDto>>> GetReadyForPlanning([FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var result = await _sender.Send(new GetSalesOrdersReadyForPlanningQuery(effBranchId, effPlantId, allowedPlants));
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductionOrderDto>> GetById(int id)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var result = await _sender.Send(new GetProductionOrderByIdQuery(id));
        if (result == null || (effBranchId > 0 && result.BranchId != effBranchId) || (allowedPlants != null && allowedPlants.Any() && !allowedPlants.Contains(result.PlantId)))
            return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateProductionOrderDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        dto.CreatedBy = Request.ResolveUserId(dto.CreatedBy);
        var result = await _sender.Send(new CreateProductionOrderCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateProductionOrderDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new UpdateProductionOrderCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var deletedBy = Request.ResolveUserId();
        var result = await _sender.Send(new DeleteProductionOrderCommand(id, deletedBy));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("release/{id:int}")]
    public async Task<ActionResult<Result>> Release(int id, [FromQuery] int userId = 1)
    {
        var effUserId = Request.ResolveUserId(userId);
        var result = await _sender.Send(new ReleaseProductionOrderCommand(id, effUserId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("check-availability/{id:int}")]
    public async Task<ActionResult<Result<ProductionOrderStockAvailabilityDto>>> CheckStockAvailability(int id)
    {
        var result = await _sender.Send(new CheckProductionOrderStockAvailabilityQuery(id));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("cancel/{id:int}")]
    public async Task<ActionResult<Result>> Cancel(int id, [FromQuery] int userId = 1)
    {
        var effUserId = Request.ResolveUserId(userId);
        var result = await _sender.Send(new CancelProductionOrderCommand(id, effUserId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}

