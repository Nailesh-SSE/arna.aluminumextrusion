using Arna.Aluminium.Extrusion.Application.Core.WarehouseLocation.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WarehouseLocation.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/warehouselocation")]
public class WarehouseLocationController : ControllerBase
{
    private readonly ISender _sender;

    public WarehouseLocationController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<WarehouseLocationDto>>> GetAll([FromQuery] int warehouseId = 0, [FromQuery] int plantId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, effPlantId) = Request.ResolveScope(0, plantId);
        var result = await _sender.Send(new GetAllWarehouseLocationsQuery(warehouseId, effPlantId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WarehouseLocationDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetWarehouseLocationByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("by-warehouse/{warehouseId:int}")]
    public async Task<ActionResult<List<WarehouseLocationDto>>> GetByWarehouse(int warehouseId)
    {
        var result = await _sender.Send(new GetWarehouseLocationsByWarehouseQuery(warehouseId));
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateWarehouseLocationDto dto)
    {
        var result = await _sender.Send(new CreateWarehouseLocationCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateWarehouseLocationDto dto)
    {
        var result = await _sender.Send(new UpdateWarehouseLocationCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteWarehouseLocationCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
