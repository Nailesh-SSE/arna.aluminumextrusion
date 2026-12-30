using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MaterialReservation.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/materialreservation")]
public class MaterialReservationController : ControllerBase
{
    private readonly ISender _sender;

    public MaterialReservationController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<MaterialReservationDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int? pageNumber = null, [FromQuery] int? pageSize = null, [FromQuery] string? searchTerm = null)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        var result = await _sender.Send(new GetAllMaterialReservationsQuery(effBranchId, effPlantId, allowedPlants, pageNumber, pageSize, searchTerm, AllowedBranchIds: allowedBranchIds));
        return Ok(result);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<MaterialReservationDto>>> GetPaged([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50, [FromQuery] string? searchTerm = null, [FromQuery] string? sortBy = null, [FromQuery] bool sortDescending = false)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        return Ok(await _sender.Send(new GetPagedMaterialReservationsQuery(effBranchId, effPlantId, allowedPlants, new PagedQueryRequest(pageNumber, pageSize, searchTerm, sortBy, sortDescending), AllowedBranchIds: allowedBranchIds)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MaterialReservationDto>> GetById(int id)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var result = await _sender.Send(new GetMaterialReservationByIdQuery(id));
        if (result == null || (effBranchId > 0 && result.BranchId != effBranchId) || (allowedPlants != null && allowedPlants.Any() && !allowedPlants.Contains(result.PlantId)))
            return NotFound();
        return Ok(result);
    }

    [HttpGet("pending")]
    public async Task<ActionResult<List<PendingMaterialAllocationDto>>> GetPendingAllocations([FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var result = await _sender.Send(new GetPendingMaterialAllocationsQuery(effBranchId, effPlantId, allowedPlants));
        return Ok(result);
    }

    [HttpPost("auto-allocate/{materialRequestItemId:int}")]
    public async Task<ActionResult<Result>> AutoAllocate(int materialRequestItemId, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(branchId, plantId);
        var userId = Request.ResolveUserId();
        var result = await _sender.Send(new AutoAllocateMaterialReservationCommand(materialRequestItemId, effBranchId, effPlantId, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateMaterialReservationDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        dto.CreatedBy = Request.ResolveUserId(dto.CreatedBy);

        var result = await _sender.Send(new CreateMaterialReservationCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("cancel/{id:int}")]
    public async Task<ActionResult<Result>> Cancel(int id)
    {
        var userId = Request.ResolveUserId();
        var result = await _sender.Send(new CancelMaterialReservationCommand(id, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}

