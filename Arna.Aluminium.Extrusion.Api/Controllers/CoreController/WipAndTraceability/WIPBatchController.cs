using System.Security.Claims;
using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.WIPBatch.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController.WipAndTraceability;

[Authorize(AuthenticationSchemes = "ProductionSession")]
[ApiController]
[Route("api/wip-traceability/wipbatch")]
public class WIPBatchController(ISender sender) : ControllerBase
{
    private int? GetAuthenticatedUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(claim, out var id) && id > 0 ? id : null;
    }

    private bool IsPlantAuthorized(int requestedPlantId, List<int>? allowedPlants)
        => requestedPlantId <= 0 || allowedPlants == null || allowedPlants.Count == 0 || allowedPlants.Contains(requestedPlantId);

    [HttpGet]
    public async Task<ActionResult<List<WIPBatchRecordDto>>> GetAll(
        [FromQuery] int companyId = 0,
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0,
        [FromQuery] int beforeId = int.MaxValue,
        [FromQuery] int pageSize = 50)
    {
        if (GetAuthenticatedUserId() == null) return Forbid();
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAuthorized(pl, allowedPlants)) return Forbid();
        var items = await sender.Send(new GetAllWIPBatchRecordsQuery(co, pl, ho, beforeId, pageSize));
        return Ok(items.FilterByAllowedPlants(pl, allowedPlants, x => x.PlantId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Result<WIPBatchRecordDto>>> GetById(int id)
    {
        if (GetAuthenticatedUserId() == null) return Forbid();
        var ho = Request.ResolveCompanyId();
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAuthorized(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new GetWIPBatchByIdQuery(id, co, pl, ho));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<int>>> Create([FromBody] WIPBatchRecordDto dto)
    {
        var userId = GetAuthenticatedUserId();
        if (userId == null) return Forbid();
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(dto.BranchId, dto.PlantId);
        if (!IsPlantAuthorized(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CreateWIPBatchCommand(dto, co, pl, userId.Value));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Result<int>>> Update(int id, [FromBody] WIPBatchRecordDto dto)
    {
        var userId = GetAuthenticatedUserId();
        if (userId == null) return Forbid();
        dto.Id = id;
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(dto.BranchId, dto.PlantId);
        if (!IsPlantAuthorized(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new UpdateWIPBatchCommand(dto, co, pl, userId.Value));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Result<int>>> Delete(int id)
    {
        var userId = GetAuthenticatedUserId();
        if (userId == null) return Forbid();
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAuthorized(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new DeleteWIPBatchCommand(id, co, pl, userId.Value));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
