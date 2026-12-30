using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DiePreparation.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/diepreparation")]
public class DiePreparationController : ControllerBase
{
    private readonly ISender _sender;

    public DiePreparationController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<DiePreparationDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int? pageNumber = null, [FromQuery] int? pageSize = null, [FromQuery] string? searchTerm = null)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        var result = await _sender.Send(new GetAllDiePreparationsQuery(effBranchId, effPlantId, allowedPlants, pageNumber, pageSize, searchTerm, AllowedBranchIds: allowedBranchIds));
        return Ok(result);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<DiePreparationDto>>> GetPaged([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50, [FromQuery] string? searchTerm = null, [FromQuery] string? sortBy = null, [FromQuery] bool sortDescending = false)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        return Ok(await _sender.Send(new GetPagedDiePreparationsQuery(effBranchId, effPlantId, allowedPlants, new PagedQueryRequest(pageNumber, pageSize, searchTerm, sortBy, sortDescending), AllowedBranchIds: allowedBranchIds)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DiePreparationDto>> GetById(int id)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var result = await _sender.Send(new GetDiePreparationByIdQuery(id));
        if (result == null || (effBranchId > 0 && result.BranchId != effBranchId) || (allowedPlants != null && allowedPlants.Any() && !allowedPlants.Contains(result.PlantId)))
            return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateDiePreparationDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0 && dto.PlantId <= 0) dto.PlantId = effPlantId;
        dto.CreatedBy = Request.ResolveUserId(dto.CreatedBy);
        var result = await _sender.Send(new CreateDiePreparationCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateDiePreparationDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0 && dto.PlantId <= 0) dto.PlantId = effPlantId;
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new UpdateDiePreparationCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeleteDiePreparationCommand(id, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
