using Arna.Aluminium.Extrusion.Application.Core.FinishMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.FinishMaster.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/finishmaster")]
public class FinishMasterController : ControllerBase
{
    private readonly ISender _sender;

    public FinishMasterController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<FinishMasterDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, effPlantId) = Request.ResolveScope(branchId, plantId);
        var result = await _sender.Send(new GetAllFinishesQuery(effBranchId, effPlantId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FinishMasterDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetFinishByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateFinishMasterDto dto)
    {
        var result = await _sender.Send(new CreateFinishMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateFinishMasterDto dto)
    {
        var result = await _sender.Send(new UpdateFinishMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeleteFinishMasterCommand(id, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
