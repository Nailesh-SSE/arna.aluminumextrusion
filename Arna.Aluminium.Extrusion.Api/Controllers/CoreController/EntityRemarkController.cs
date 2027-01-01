using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Commands;
using Arna.Aluminium.Extrusion.Application.Core.EntityRemark.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/remarks")]
public class EntityRemarkController : ControllerBase
{
    private readonly ISender _sender;

    public EntityRemarkController(ISender sender) => _sender = sender;

    [HttpGet("entity")]
    public async Task<ActionResult<List<EntityRemarkDto>>> GetForEntity(
        [FromQuery] string moduleName,
        [FromQuery] int entityId,
        [FromQuery] string? entityName = null)
    {
        bool isGlobal = string.Equals(Request.Headers["X-Is-Global"].FirstOrDefault(), "true", StringComparison.OrdinalIgnoreCase);
        bool isHoScoped = Request.IsCompanyScoped();
        int companyId = Request.ResolveCompanyId();
        var (branchId, plantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var allowedBranches = Request.ResolveAllowedBranchIds();

        var result = await _sender.Send(new GetEntityRemarksQuery(
            moduleName,
            entityId,
            ScopeBranchId: branchId,
            ScopePlantId: plantId,
            ScopeCompanyId: companyId,
            IsGlobal: isGlobal,
            IsCompanyScoped: isHoScoped,
            AllowedBranchIds: allowedBranches,
            AllowedPlantIds: allowedPlants,
            EntityName: entityName));

        return Ok(result);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<EntityRemarkDto>>> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? moduleName = null,
        [FromQuery] int? entityId = null,
        [FromQuery] string? entityName = null,
        [FromQuery] string? remarkType = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] int companyId = 0,
        [FromQuery] int branchId = 0,
        [FromQuery] int plantId = 0)
    {
        bool isGlobal = string.Equals(Request.Headers["X-Is-Global"].FirstOrDefault(), "true", StringComparison.OrdinalIgnoreCase);
        bool isHoScoped = Request.IsCompanyScoped();
        int resolvedHoId = Request.ResolveCompanyId(companyId);
        var (resolvedBranchId, resolvedPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranches = Request.ResolveAllowedBranchIds();

        var paging = new PagedQueryRequest(pageNumber, pageSize, searchTerm);
        var result = await _sender.Send(new GetPagedEntityRemarksQuery(
            paging,
            ScopeBranchId: resolvedBranchId,
            ScopePlantId: resolvedPlantId,
            ScopeCompanyId: resolvedHoId,
            IsGlobal: isGlobal,
            IsCompanyScoped: isHoScoped,
            AllowedBranchIds: allowedBranches,
            AllowedPlantIds: allowedPlants,
            ModuleName: moduleName,
            EntityId: entityId,
            EntityName: entityName,
            RemarkType: remarkType,
            FromDate: fromDate,
            ToDate: toDate));

        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateEntityRemarkDto dto)
    {
        dto.UserId = Request.ResolveUserId(dto.UserId);
        var (resolvedBranchId, resolvedPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId ?? 0);
        if (dto.BranchId <= 0 && resolvedBranchId > 0) dto.BranchId = resolvedBranchId;
        if (!dto.PlantId.HasValue && resolvedPlantId > 0) dto.PlantId = resolvedPlantId;

        var result = await _sender.Send(new CreateEntityRemarkCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
