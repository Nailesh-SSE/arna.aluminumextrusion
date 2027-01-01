using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.AccessControl.State.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.State.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.AccessControlController;

[ApiController]
[Route("api/state")]
public class StateController : ControllerBase
{
    private readonly ISender _sender;

    public StateController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<StateDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0)
    {
        var (effBranchId, _) = Request.ResolveScope(branchId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        var result = await _sender.Send(new GetAllStatesQuery(effBranchId));
        if (allowedBranchIds != null)
        {
            var set = allowedBranchIds.ToHashSet();
            result = result.Where(s => s.BranchId <= 0 || set.Contains(s.BranchId)).ToList();
        }
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StateDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetStateByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateStateDto dto)
    {
        var result = await _sender.Send(new CreateStateCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateStateDto dto)
    {
        var result = await _sender.Send(new UpdateStateCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteStateCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
