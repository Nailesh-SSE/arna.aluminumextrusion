using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityCheck.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/qualitycheck")]
public class QualityCheckController : ControllerBase
{
    private readonly ISender _sender;

    public QualityCheckController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<QualityCheckDto>>> GetAll(
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0,
        [FromQuery] string? checkType = null,
        [FromQuery] string? statusCode = null, [FromQuery] int companyId = 0) {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var result = await _sender.Send(new GetAllQualityChecksQuery(effBranchId, effPlantId, checkType, statusCode, allowedPlants));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<QualityCheckDto>> GetById(int id)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var result = await _sender.Send(new GetQualityCheckByIdQuery(id, effBranchId, 0, allowedPlants));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("draft")]
    public async Task<ActionResult<Result>> SaveDraft([FromBody] SaveQualityCheckDraftDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        var userId = Request.ResolveUserId(dto.UpdatedBy);
        dto.UpdatedBy = userId;
        dto.InspectorUserId ??= userId;
        var result = await _sender.Send(new SaveQualityCheckDraftCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("release-lines")]
    public async Task<ActionResult<Result>> ReleaseLines([FromBody] ReleaseQualityLinesDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        dto.ReleasedByUserId = Request.ResolveUserId(dto.ReleasedByUserId);
        var result = await _sender.Send(new ReleaseApprovedQualityLinesCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("complete")]
    public async Task<ActionResult<Result<QualityCheckDto>>> Complete([FromBody] CompleteQualityCheckDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        var userId = Request.ResolveUserId(dto.UpdatedBy);
        dto.UpdatedBy = userId;
        dto.InspectorUserId ??= userId;
        var result = await _sender.Send(new CompleteQualityCheckCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
