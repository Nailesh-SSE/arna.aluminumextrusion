using Arna.Aluminium.Extrusion.Application.Core.ItemMaster.Commands;
using Arna.Aluminium.Extrusion.Application.Core.ItemMaster.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/itemmaster")]
public class ItemMasterController : ControllerBase
{
    private readonly ISender _sender;

    public ItemMasterController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<ItemMasterDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] string? itemType = null, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId);
        var result = await _sender.Send(new GetAllItemsQuery(effBranchId, itemType));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ItemMasterDto>> GetById(int id)
    {
        var (effBranchId, _) = Request.ResolveScope();
        var result = await _sender.Send(new GetItemByIdQuery(id, effBranchId));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateItemMasterDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new CreateItemMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateItemMasterDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new UpdateItemMasterCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var (effBranchId, _) = Request.ResolveScope();
        var result = await _sender.Send(new DeleteItemMasterCommand(id, effBranchId, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
