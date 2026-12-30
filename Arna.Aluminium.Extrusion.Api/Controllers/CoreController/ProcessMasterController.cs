using Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ProcessMaster.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/processmaster")]
public class ProcessMasterController : ControllerBase
{
    private readonly ISender _sender;

    public ProcessMasterController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<ProcessMasterDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] string? category = null, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId, 0);
        var result = await _sender.Send(new GetAllProcessMastersQuery(effBranchId, category));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProcessMasterDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetProcessMasterByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateProcessMasterDto dto)
    {
        var result = await _sender.Send(new CreateProcessMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateProcessMasterDto dto)
    {
        var result = await _sender.Send(new UpdateProcessMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteProcessMasterCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
