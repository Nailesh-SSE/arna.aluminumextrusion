using Arna.Aluminium.Extrusion.Application.AccessControl.Plant.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.Plant.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.AccessControlController;

[ApiController]
[Route("api/plant")]
public class PlantController : ControllerBase
{
    private readonly ISender _sender;

    public PlantController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<PlantDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0)
    {
        var (effBranchId, _) = Request.ResolveScope(branchId, 0);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        var result = await _sender.Send(new GetAllPlantsQuery(effBranchId));
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, p => p.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlantDto>> GetById(int id)
    {
        var (effBranchId, _) = Request.ResolveScope();
        var result = await _sender.Send(new GetPlantByIdQuery(id, effBranchId));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("by-branch/{branchId:int}")]
    public async Task<ActionResult<List<PlantDto>>> GetByBranch(int branchId)
    {
        var (effBranchId, _) = Request.ResolveScope(branchId, 0);
        var result = await _sender.Send(new GetPlantsByBranchQuery(effBranchId));
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreatePlantDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new CreatePlantCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdatePlantDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new UpdatePlantCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeletePlantCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
