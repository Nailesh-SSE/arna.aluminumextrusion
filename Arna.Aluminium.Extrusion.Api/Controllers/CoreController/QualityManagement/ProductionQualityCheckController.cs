using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Commands;
using Arna.Aluminium.Extrusion.Application.Core.QualityManagement.ProductionQualityCheck.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController.QualityManagement;

[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "ProductionSession")]
[ApiController]
[Route("api/quality-management/production-checks")]
public class ProductionQualityCheckController(ISender sender) : ControllerBase
{
    private static bool IsPlantAllowed(int plantId, List<int>? allowed)
        => plantId <= 0 || allowed == null || allowed.Count == 0 || allowed.Contains(plantId);

    [HttpGet]
    public async Task<ActionResult<List<ProductionQualityCheckDto>>> GetAll(
        [FromQuery] int companyId = 0,
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0,
        [FromQuery] string? subjectType = null)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var items = await sender.Send(new GetAllProductionQualityChecksQuery(co, pl, ho, subjectType));
        return Ok(items.FilterByAllowedPlants(pl, allowedPlants, x => x.PlantId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Result<ProductionQualityCheckDto>>> GetById(int id)
    {
        var ho = Request.ResolveCompanyId();
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new GetProductionQualityCheckByIdQuery(id, co, pl, ho));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<int>>> Save([FromBody] SaveProductionQualityCheckDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new SaveProductionQualityCheckCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("complete")]
    public async Task<ActionResult<Result<int>>> Complete([FromBody] CompleteProductionQualityCheckDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CompleteProductionQualityCheckCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
