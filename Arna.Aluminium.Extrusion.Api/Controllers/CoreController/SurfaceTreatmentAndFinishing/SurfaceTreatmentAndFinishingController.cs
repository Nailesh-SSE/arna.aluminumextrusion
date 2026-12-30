using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.Commands;
using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "ProductionSession")]
[ApiController]
[Route("api/surface-treatment")]
public class SurfaceTreatmentAndFinishingController(ISender sender) : ControllerBase
{
    private static bool IsPlantAllowed(int plantId, List<int>? allowed)
        => plantId <= 0 || allowed == null || allowed.Count == 0 || allowed.Contains(plantId);

    [HttpGet("orders")]
    public async Task<ActionResult<List<SurfaceTreatmentOrderDto>>> GetOrders(
        [FromQuery] int companyId = 0, [FromQuery] int branchId = 0, [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetAllSurfaceTreatmentOrdersQuery(co, pl, ho)));
    }

    [HttpPost("orders")]
    public async Task<ActionResult<Result<int>>> CreateOrder([FromBody] CreateSurfaceTreatmentOrderDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CreateSurfaceTreatmentOrderCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpGet("vendor-movements")]
    public async Task<ActionResult<List<SurfaceVendorMovementDto>>> GetVendorMovements(
        [FromQuery] int surfaceTreatmentItemId = 0,
        [FromQuery] int companyId = 0,
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        return Ok(await sender.Send(new GetSurfaceVendorMovementsQuery(surfaceTreatmentItemId, co, pl, ho)));
    }

    [HttpPost("vendor-movements")]
    public async Task<ActionResult<Result<int>>> RecordVendorMovement([FromBody] RecordSurfaceVendorMovementDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new RecordSurfaceVendorMovementCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("items/complete")]
    public async Task<ActionResult<Result<int>>> CompleteItem([FromBody] CompleteSurfaceTreatmentItemDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (!IsPlantAllowed(pl, allowedPlants)) return Forbid();
        var result = await sender.Send(new CompleteSurfaceTreatmentItemCommand(dto, co, pl, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
