using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.CoolingLog.Commands;
using Arna.Aluminium.Extrusion.Application.Core.CoolingLog.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/coolinglog")]
public class CoolingLogController : ControllerBase
{
    private readonly ISender _sender;
    public CoolingLogController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<CoolingLogDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int? pageNumber = null, [FromQuery] int? pageSize = null, [FromQuery] string? searchTerm = null)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        return Ok(await _sender.Send(new GetAllCoolingLogsQuery(effBranchId, effPlantId, allowedPlants, filterByUserId, pageNumber, pageSize, searchTerm, AllowedBranchIds: allowedBranchIds)));
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<CoolingLogDto>>> GetPaged([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50, [FromQuery] string? searchTerm = null, [FromQuery] string? sortBy = null, [FromQuery] bool sortDescending = false)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        return Ok(await _sender.Send(new GetPagedCoolingLogsQuery(effBranchId, effPlantId, allowedPlants, filterByUserId, new PagedQueryRequest(pageNumber, pageSize, searchTerm, sortBy, sortDescending), AllowedBranchIds: allowedBranchIds)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CoolingLogDto>> GetById(int id)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var filterByUserId = await Request.ResolveOperatorFilterUserIdAsync();
        var result = await _sender.Send(new GetCoolingLogByIdQuery(id));
        if (result == null || (effBranchId > 0 && result.BranchId != effBranchId) || (allowedPlants != null && allowedPlants.Any() && !allowedPlants.Contains(result.PlantId))
            || (filterByUserId is int uid && result.OperatorUserId != uid))
            return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateCoolingLogDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        dto.CreatedBy = Request.ResolveUserId(dto.CreatedBy);
        var result = await _sender.Send(new CreateCoolingLogCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateCoolingLogDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new UpdateCoolingLogCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeleteCoolingLogCommand(id, Request.ResolveUserId(1)));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
