using Arna.Aluminium.Extrusion.Application.Core.Alloy.Commands;
using Arna.Aluminium.Extrusion.Application.Core.Alloy.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/alloy")]
public class AlloyController : ControllerBase
{
    private readonly ISender _sender;

    public AlloyController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<AlloyDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId);
        var result = await _sender.Send(new GetAllAlloysQuery(effBranchId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AlloyDto>> GetById(int id)
    {
        var (effBranchId, _) = Request.ResolveScope();
        var result = await _sender.Send(new GetAlloyByIdQuery(id, effBranchId));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateAlloyDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new CreateAlloyCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateAlloyDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new UpdateAlloyCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var (effBranchId, _) = Request.ResolveScope();
        var result = await _sender.Send(new DeleteAlloyCommand(id, effBranchId, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
