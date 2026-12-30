using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Commands;
using Arna.Aluminium.Extrusion.Application.Core.PackingAndFinishedGoods.PackingSpecification.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController.PackingAndFinishedGoods;

[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "ProductionSession")]
[ApiController]
[Route("api/packing-finished-goods/packing-specification")]
public class PackingSpecificationController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<PackingSpecificationRecordDto>>> GetAll(
        [FromQuery] int companyId = 0,
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0)
    {
        var ho = Request.ResolveCompanyId(companyId);
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        if (pl > 0 && allowedPlants != null && allowedPlants.Count > 0 && !allowedPlants.Contains(pl)) return Forbid();
        var items = await sender.Send(new GetAllPackingSpecificationRecordsQuery(co, pl, ho));
        return Ok(items.FilterByAllowedPlants(pl, allowedPlants, x => x.PlantId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Result<PackingSpecificationRecordDto>>> GetById(int id)
    {
        var ho = Request.ResolveCompanyId();
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (pl > 0 && allowedPlants != null && allowedPlants.Count > 0 && !allowedPlants.Contains(pl)) return Forbid();
        var result = await sender.Send(new GetPackingSpecificationByIdQuery(id, co, pl, ho));
        return result.IsSuccess ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<ActionResult<Result<int>>> Create([FromBody] PackingSpecificationRecordDto dto)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(dto.BranchId, dto.PlantId);
        if (pl > 0 && allowedPlants != null && allowedPlants.Count > 0 && !allowedPlants.Contains(pl)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new CreatePackingSpecificationCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Result<int>>> Update(int id, [FromBody] PackingSpecificationRecordDto dto)
    {
        dto.Id = id;
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants(dto.BranchId, dto.PlantId);
        if (pl > 0 && allowedPlants != null && allowedPlants.Count > 0 && !allowedPlants.Contains(pl)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new UpdatePackingSpecificationCommand(dto, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<Result<int>>> Delete(int id)
    {
        var (co, pl, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        if (pl > 0 && allowedPlants != null && allowedPlants.Count > 0 && !allowedPlants.Contains(pl)) return Forbid();
        var userId = Request.ResolveUserId();
        var result = await sender.Send(new DeletePackingSpecificationCommand(id, co, pl, userId));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}