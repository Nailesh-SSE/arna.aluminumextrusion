using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Commands;
using Arna.Aluminium.Extrusion.Application.Core.SurfaceTreatmentAndFinishing.SurfaceTreatmentOrder.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController.SurfaceTreatmentAndFinishing;

[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "ProductionSession")]
[ApiController]
[Route("api/surface-treatment/surface-treatment-order")]
public class SurfaceTreatmentOrderController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<SurfaceTreatmentOrderRecordDto>>> GetAll(
        [FromQuery] int companyId = 0,
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (pl > 0 && allowedPlants != null && allowedPlants.Count > 0 && !allowedPlants.Contains(pl)) return Forbid();
        var items = await sender.Send(new GetAllSurfaceTreatmentOrderRecordsQuery(co, pl, ho));
        return Ok(items.FilterByAllowedPlants(pl, allowedPlants, x => x.PlantId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Result<SurfaceTreatmentOrderRecordDto>>> GetById(int id)
    {
        var ho = Request.ResolveCompanyId();
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (pl > 0 && allowedPlants != null && allowedPlants.Count > 0 && !allowedPlants.Contains(pl)) return Forbid();
        var result = await sender.Send(new GetSurfaceTreatmentOrderByIdQuery(id, co, pl, ho));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<int>>> Create([FromBody] SurfaceTreatmentOrderRecordDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(dto.BranchId, dto.PlantId);
        if (pl > 0 && allowedPlants != null && allowedPlants.Count > 0 && !allowedPlants.Contains(pl)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new CreateSurfaceTreatmentOrderRecordCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Result<int>>> Update(int id, [FromBody] SurfaceTreatmentOrderRecordDto dto)
    {
        dto.Id = id;
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(dto.BranchId, dto.PlantId);
        if (pl > 0 && allowedPlants != null && allowedPlants.Count > 0 && !allowedPlants.Contains(pl)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new UpdateSurfaceTreatmentOrderCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Result<int>>> Delete(int id)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (pl > 0 && allowedPlants != null && allowedPlants.Count > 0 && !allowedPlants.Contains(pl)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new DeleteSurfaceTreatmentOrderCommand(id, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}