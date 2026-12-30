using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Commands;
using Arna.Aluminium.Extrusion.Application.Core.GoodsReceipt.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/goodsreceipt")]
public class GoodsReceiptController : ControllerBase
{
    private readonly ISender _sender;

    public GoodsReceiptController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<GoodsReceiptDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var result = await _sender.Send(new GetAllGoodsReceiptsQuery(effBranchId, effPlantId, allowedPlants));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GoodsReceiptDto>> GetById(int id)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var result = await _sender.Send(new GetGoodsReceiptByIdQuery(id, effBranchId, 0, allowedPlants));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateGoodsReceiptDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        dto.CreatedBy = Request.ResolveUserId(dto.CreatedBy);
        var result = await _sender.Send(new CreateGoodsReceiptCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateGoodsReceiptDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0) dto.PlantId = effPlantId;
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new UpdateGoodsReceiptCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var deletedBy = Request.ResolveUserId();
        var result = await _sender.Send(new DeleteGoodsReceiptCommand(id, deletedBy));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("post/{id:int}")]
    public async Task<ActionResult<Result>> Post(int id, [FromQuery] int userId = 1)
    {
        var effUserId = Request.ResolveUserId(userId);
        var result = await _sender.Send(new PostGoodsReceiptCommand(id, effUserId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}

