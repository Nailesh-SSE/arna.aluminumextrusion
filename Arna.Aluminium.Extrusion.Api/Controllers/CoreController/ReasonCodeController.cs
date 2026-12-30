using Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ReasonCode.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/reasoncode")]
public class ReasonCodeController : ControllerBase
{
    private readonly ISender _sender;

    public ReasonCodeController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<ReasonCodeDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] string? reasonType = null, [FromQuery] int companyId = 0) {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var result = await _sender.Send(new GetAllReasonCodesQuery(effBranchId, effPlantId, reasonType, allowedPlants));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReasonCodeDto>> GetById(int id)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var result = await _sender.Send(new GetReasonCodeByIdQuery(id));
        if (result == null || (effBranchId > 0 && result.BranchId != effBranchId) || (result.PlantId.HasValue && allowedPlants != null && allowedPlants.Any() && !allowedPlants.Contains(result.PlantId.Value)))
            return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateReasonCodeDto dto)
    {
        var result = await _sender.Send(new CreateReasonCodeCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateReasonCodeDto dto)
    {
        var result = await _sender.Send(new UpdateReasonCodeCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteReasonCodeCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
