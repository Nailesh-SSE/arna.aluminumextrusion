using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.Commands;
using Arna.Aluminium.Extrusion.Application.Core.HeatTreatmentAndAgeing.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "ProductionSession")]
[ApiController]
[Route("api/heat-treatment")]
public class HeatTreatmentAndAgeingController(ISender sender) : ControllerBase
{
    private static bool IsPlantAllowed(int plantId, List<int>? allowed)
        => plantId <= 0 || allowed == null || allowed.Count == 0 || allowed.Contains(plantId);

    [HttpGet("plans")]
    public async Task<ActionResult<List<AgeingPlanDto>>> GetPlans(
        [FromQuery] int companyId = 0,
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllAgeingPlansQuery(co, pl, ho)));
    }

    [HttpGet("batches")]
    public async Task<ActionResult<List<AgeingBatchDto>>> GetBatches(
        [FromQuery] int companyId = 0,
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllAgeingBatchesQuery(co, pl, ho)));
    }

    [HttpPost("plans")]
    public async Task<ActionResult<Result<int>>> CreatePlan([FromBody] CreateAgeingPlanDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new CreateAgeingPlanCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("batches")]
    public async Task<ActionResult<Result<int>>> CreateBatch([FromBody] CreateAgeingBatchDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new CreateAgeingBatchCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("batches/complete")]
    public async Task<ActionResult<Result<int>>> CompleteBatch([FromBody] CompleteAgeingBatchDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new CompleteAgeingBatchCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
