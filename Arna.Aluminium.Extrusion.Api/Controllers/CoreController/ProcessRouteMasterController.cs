using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteMaster.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/processroutemaster")]
public class ProcessRouteMasterController : ControllerBase
{
    private readonly ISender _sender;

    public ProcessRouteMasterController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<ProcessRouteMasterDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, effPlantId) = Request.ResolveScope(branchId, plantId);
        var result = await _sender.Send(new GetAllProcessRouteMastersQuery(effBranchId, effPlantId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProcessRouteMasterDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetProcessRouteMasterByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("by-plant/{plantId:int}")]
    public async Task<ActionResult<List<ProcessRouteMasterDto>>> GetByPlant(int plantId)
    {
        var result = await _sender.Send(new GetProcessRoutesByPlantQuery(plantId));
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateProcessRouteMasterDto dto)
    {
        var result = await _sender.Send(new CreateProcessRouteMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateProcessRouteMasterDto dto)
    {
        var result = await _sender.Send(new UpdateProcessRouteMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteProcessRouteMasterCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
