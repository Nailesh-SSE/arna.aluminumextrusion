using Arna.Aluminium.Extrusion.Application.Core.PackingType.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingType.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/packingtype")]
public class PackingTypeController : ControllerBase
{
    private readonly ISender _sender;

    public PackingTypeController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<PackingTypeDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId);
        var result = await _sender.Send(new GetAllPackingTypesQuery(effBranchId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PackingTypeDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetPackingTypeByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreatePackingTypeDto dto)
    {
        var result = await _sender.Send(new CreatePackingTypeCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdatePackingTypeDto dto)
    {
        var result = await _sender.Send(new UpdatePackingTypeCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeletePackingTypeCommand(id, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
