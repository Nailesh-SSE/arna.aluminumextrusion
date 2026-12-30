using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "ProductionSession")]
[ApiController]
[Route("api/quality-management")]
public class QualityManagementController(ISender sender) : ControllerBase
{
    private static bool IsPlantAllowed(int plantId, List<int>? allowed)
        => plantId <= 0 || allowed == null || allowed.Count == 0 || allowed.Contains(plantId);

    [HttpGet("parameters")]
    public async Task<ActionResult<List<QualityParameterMasterDto>>> GetParameters(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllQualityParametersQuery(co, pl, ho)));
    }

    [HttpPost("parameters")]
    public async Task<ActionResult<Result<int>>> CreateParameter([FromBody] CreateQualityParameterDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CreateQualityParameterCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("plans")]
    public async Task<ActionResult<List<QualityPlanDto>>> GetPlans(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllQualityPlansQuery(co, pl, ho)));
    }

    [HttpPost("plans")]
    public async Task<ActionResult<Result<int>>> CreatePlan([FromBody] CreateQualityPlanDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CreateQualityPlanCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("releases")]
    public async Task<ActionResult<List<QualityReleaseDto>>> GetReleases(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllQualityReleasesQuery(co, pl, ho)));
    }

    [HttpPost("releases/split")]
    public async Task<ActionResult<Result<int>>> CreateReleaseSplit([FromBody] CreateQualityReleaseSplitDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CreateQualityReleaseSplitCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("non-conformances")]
    public async Task<ActionResult<List<NonConformanceDto>>> GetNonConformances(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllNonConformancesQuery(co, pl, ho)));
    }

    [HttpGet("rework-orders")]
    public async Task<ActionResult<List<ReworkOrderDto>>> GetReworkOrders(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllReworkOrdersQuery(co, pl, ho)));
    }

    [HttpPost("rework-orders")]
    public async Task<ActionResult<Result<int>>> CreateReworkOrder([FromBody] CreateReworkOrderDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CreateReworkOrderCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("rework-orders/complete")]
    public async Task<ActionResult<Result<int>>> CompleteReworkOrder([FromBody] CompleteReworkOrderDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CompleteReworkOrderCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
