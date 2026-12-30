using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Commands;
using Arna.Aluminium.Extrusion.Application.Core.MeltingAndCasting.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "ProductionSession")]
[ApiController]
[Route("api/melting-casting")]
public class MeltingAndCastingController(ISender sender) : ControllerBase
{
    private static bool IsPlantAllowed(int plantId, List<int>? allowed)
        => plantId <= 0 || allowed == null || allowed.Count == 0 || allowed.Contains(plantId);

    [HttpGet("melting-batches")]
    public async Task<ActionResult<List<MeltingBatchDto>>> GetMeltingBatches(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllMeltingBatchesQuery(co, pl, ho)));
    }

    [HttpPost("melting-batches")]
    public async Task<ActionResult<Result<int>>> CreateMeltingBatch([FromBody] CreateMeltingBatchDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CreateMeltingBatchCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("melting-batches/chemistry")]
    public async Task<ActionResult<Result<int>>> RecordChemistry([FromBody] RecordMeltingChemistryDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new RecordMeltingChemistryCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("casting-batches")]
    public async Task<ActionResult<List<CastingBatchDto>>> GetCastingBatches(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllCastingBatchesQuery(co, pl, ho)));
    }

    [HttpPost("casting-batches")]
    public async Task<ActionResult<Result<int>>> CreateCastingBatch([FromBody] CreateCastingBatchDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CreateCastingBatchCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("casting-batches/complete")]
    public async Task<ActionResult<Result<int>>> CompleteCastingBatch([FromBody] CompleteCastingBatchDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CompleteCastingBatchCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("homogenization-batches")]
    public async Task<ActionResult<List<HomogenizationBatchDto>>> GetHomogenizationBatches(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllHomogenizationBatchesQuery(co, pl, ho)));
    }

    [HttpPost("homogenization-items/complete")]
    public async Task<ActionResult<Result<int>>> CompleteHomogenizationItem([FromBody] CompleteHomogenizationItemDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CompleteHomogenizationItemCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
