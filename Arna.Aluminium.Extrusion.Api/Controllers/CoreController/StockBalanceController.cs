using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.StockBalance.Commands;
using Arna.Aluminium.Extrusion.Application.Core.StockBalance.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/stockbalance")]
public class StockBalanceController : ControllerBase
{
    private readonly ISender _sender;

    public StockBalanceController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<StockBalanceDto>>> GetAll(
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0,
        [FromQuery] int warehouseId = 0,
        [FromQuery] int itemId = 0)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var result = await _sender.Send(new GetStockBalancesQuery(effBranchId, effPlantId, warehouseId, itemId, allowedPlants));
        return Ok(result);
    }

    [HttpPost("adjust")]
    public async Task<ActionResult<Result>> Adjust([FromBody] StockAdjustmentDto dto)
    {
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new AdjustStockBalanceCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}

