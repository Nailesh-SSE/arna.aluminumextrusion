using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "ProductionSession")]
[ApiController]
[Route("api/packing-finished-goods")]
public class PackingAndFinishedGoodsController(ISender sender) : ControllerBase
{
    private static bool IsPlantAllowed(int plantId, List<int>? allowed)
        => plantId <= 0 || allowed == null || allowed.Count == 0 || allowed.Contains(plantId);

    [HttpGet("orders")]
    public async Task<ActionResult<List<PackingOrderDto>>> GetOrders(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllPackingOrdersQuery(co, pl, ho)));
    }

    [HttpPost("orders")]
    public async Task<ActionResult<Result<int>>> CreateOrder([FromBody] CreatePackingOrderDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CreatePackingOrderCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("bundles")]
    public async Task<ActionResult<List<BundleDto>>> GetBundles(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllBundlesQuery(co, pl, ho)));
    }

    [HttpPost("bundles")]
    public async Task<ActionResult<Result<int>>> CreateBundle([FromBody] CreateBundleDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CreateBundleCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("bundles/material-usage")]
    public async Task<ActionResult<Result<int>>> RecordMaterialUsage([FromBody] RecordPackingMaterialUsageDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new RecordPackingMaterialUsageCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("bundles/verify")]
    public async Task<ActionResult<Result<int>>> VerifyBundle([FromBody] VerifyBundleDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new VerifyBundleCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("receipts")]
    public async Task<ActionResult<List<FinishedGoodsReceiptDto>>> GetReceipts(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllFinishedGoodsReceiptsQuery(co, pl, ho)));
    }

    [HttpPost("receipts")]
    public async Task<ActionResult<Result<int>>> CreateReceipt([FromBody] CreateFinishedGoodsReceiptDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CreateFinishedGoodsReceiptCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("bundles/move")]
    public async Task<ActionResult<Result<int>>> MoveBundle([FromBody] MoveFinishedGoodsBundleDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new MoveFinishedGoodsBundleCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
