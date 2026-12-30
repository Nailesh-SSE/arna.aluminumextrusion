using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Commands;
using Arna.Aluminium.Extrusion.Application.Core.WipAndTraceability.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "ProductionSession")]
[ApiController]
[Route("api/wip-traceability")]
public class WipAndTraceabilityController(ISender sender) : ControllerBase
{
    private static bool IsPlantAllowed(int plantId, List<int>? allowed)
        => plantId <= 0 || allowed == null || allowed.Count == 0 || allowed.Contains(plantId);

    [HttpGet("batches")]
    public async Task<ActionResult<List<WipBatchDto>>> GetBatches(
        [FromQuery] int companyId = 0,
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllWipBatchesQuery(co, pl, ho)));
    }

    [HttpGet("transfers")]
    public async Task<ActionResult<List<WipTransferDto>>> GetTransfers(
        [FromQuery] int companyId = 0,
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllWipTransfersQuery(co, pl, ho)));
    }

    [HttpGet("traceability/{wipBatchId:int}")]
    public async Task<ActionResult<BatchTraceabilityDto>> GetTraceability(int wipBatchId)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new GetBatchTraceabilityQuery(wipBatchId, co, pl));
        return result != null ? Ok(result) : NotFound();
    }

    [HttpPost("batches/from-output")]
    public async Task<ActionResult<Result<int>>> CreateFromOutput([FromBody] CreateWipFromOutputDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new CreateWipBatchFromOutputCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("transfers")]
    public async Task<ActionResult<Result<int>>> CreateTransfer([FromBody] CreateWipTransferDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new CreateWipTransferCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("transfers/{id:int}/dispatch")]
    public async Task<ActionResult<Result<int>>> DispatchTransfer(int id)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new DispatchWipTransferCommand(id, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("transfers/receive")]
    public async Task<ActionResult<Result<int>>> ReceiveTransfer([FromBody] ReceiveWipTransferDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new ReceiveWipTransferCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("batches/split")]
    public async Task<ActionResult<Result<int>>> SplitBatch([FromBody] SplitWipBatchDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new SplitWipBatchCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("scrap/recover")]
    public async Task<ActionResult<Result<int>>> RecoverScrap([FromBody] CreateScrapRecoveryDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new RecoverScrapCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
