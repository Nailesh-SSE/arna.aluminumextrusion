using Arna.Aluminium.Extrusion.Application.Core.Uom.Commands;
using Arna.Aluminium.Extrusion.Application.Core.Uom.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/uom")]
public class UomController : ControllerBase
{
    private readonly ISender _sender;

    public UomController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<UomDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId, 0);
        var result = await _sender.Send(new GetAllUomsQuery(effBranchId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UomDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetUomByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateUomDto dto)
    {
        var result = await _sender.Send(new CreateUomCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateUomDto dto)
    {
        var result = await _sender.Send(new UpdateUomCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteUomCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("seed-defaults")]
    public async Task<ActionResult<Result>> SeedDefaults([FromQuery] int branchId = 0)
    {
        var (effBranchId, _) = Request.ResolveScope(branchId, 0);
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int userId);
        var result = await _sender.Send(new SeedDefaultUomsCommand(effBranchId > 0 ? effBranchId : 1, userId > 0 ? userId : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
