using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.InwardReturn.Commands;
using Arna.Aluminium.Extrusion.Application.Core.InwardReturn.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/inwardreturn")]
public class InwardReturnController : ControllerBase
{
    private readonly ISender _sender;

    public InwardReturnController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<InwardReturnDto>>> GetAll(
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0,
        [FromQuery] string? returnType = null,
        [FromQuery] string? statusCode = null, [FromQuery] int companyId = 0) {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var result = await _sender.Send(new GetAllInwardReturnsQuery(effBranchId, effPlantId, returnType, statusCode, allowedPlants));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InwardReturnDto>> GetById(int id)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var result = await _sender.Send(new GetInwardReturnByIdQuery(id, effBranchId, 0, allowedPlants));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<InwardReturnDto>>> Create([FromBody] CreateInwardReturnDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        dto.CreatedBy = Request.ResolveUserId(dto.CreatedBy);
        var result = await _sender.Send(new CreateInwardReturnCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("approve")]
    public async Task<ActionResult<Result>> Approve([FromBody] ApproveInwardReturnDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        dto.ApprovedByUserId = Request.ResolveUserId(dto.ApprovedByUserId);
        var result = await _sender.Send(new ApproveInwardReturnCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("dispatch")]
    public async Task<ActionResult<Result>> Dispatch([FromBody] DispatchInwardReturnDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new DispatchInwardReturnCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("replace")]
    public async Task<ActionResult<Result>> MarkReplaced([FromBody] MarkInwardReturnReplacedDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new MarkInwardReturnReplacedCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("cancel")]
    public async Task<ActionResult<Result>> Cancel([FromBody] CancelInwardReturnDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new CancelInwardReturnCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
