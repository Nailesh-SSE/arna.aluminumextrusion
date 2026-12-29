using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProcessRouteStep.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/processroutestep")]
public class ProcessRouteStepController : ControllerBase
{
    private readonly ISender _sender;

    public ProcessRouteStepController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<ProcessRouteStepDto>>> GetAll([FromQuery] int routeMasterId = 0)
    {
        var result = await _sender.Send(new GetAllProcessRouteStepsQuery(routeMasterId));
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProcessRouteStepDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetProcessRouteStepByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("by-route/{routeMasterId:int}")]
    public async Task<ActionResult<List<ProcessRouteStepDto>>> GetByRoute(int routeMasterId)
    {
        var result = await _sender.Send(new GetStepsByRouteMasterQuery(routeMasterId));
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateProcessRouteStepDto dto)
    {
        dto.CreatedBy = Request.ResolveUserId(dto.CreatedBy);
        var result = await _sender.Send(new CreateProcessRouteStepCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateProcessRouteStepDto dto)
    {
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new UpdateProcessRouteStepCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeleteProcessRouteStepCommand(id, Request.ResolveUserId(1)));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
