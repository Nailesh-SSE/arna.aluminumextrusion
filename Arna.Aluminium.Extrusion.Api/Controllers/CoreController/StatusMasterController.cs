using Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.StatusMaster.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/statusmaster")]
public class StatusMasterController : ControllerBase
{
    private readonly ISender _sender;

    public StatusMasterController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<StatusMasterDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] string? group = null, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId, 0);
        var result = await _sender.Send(new GetAllStatusMastersQuery(effBranchId, group));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        if (allowedBranchIds != null)
        {
            var set = allowedBranchIds.ToHashSet();
            result = result.Where(x => x.BranchId <= 0 || set.Contains(x.BranchId)).ToList();
        }
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StatusMasterDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetStatusMasterByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("by-group/{group}")]
    public async Task<ActionResult<List<StatusMasterDto>>> GetByGroup(string group, [FromQuery] int branchId = 0)
    {
        var (effBranchId, _) = Request.ResolveScope(branchId, 0);
        var result = await _sender.Send(new GetStatusMastersByGroupQuery(group, effBranchId));
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateStatusMasterDto dto)
    {
        var result = await _sender.Send(new CreateStatusMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateStatusMasterDto dto)
    {
        var result = await _sender.Send(new UpdateStatusMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteStatusMasterCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
