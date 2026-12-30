using Arna.Aluminium.Extrusion.Application.Core.Temper.Commands;
using Arna.Aluminium.Extrusion.Application.Core.Temper.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/temper")]
public class TemperController : ControllerBase
{
    private readonly ISender _sender;

    public TemperController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<TemperDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId);
        var result = await _sender.Send(new GetAllTempersQuery(effBranchId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TemperDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetTemperByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateTemperDto dto)
    {
        var result = await _sender.Send(new CreateTemperCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateTemperDto dto)
    {
        var result = await _sender.Send(new UpdateTemperCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeleteTemperCommand(id, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
