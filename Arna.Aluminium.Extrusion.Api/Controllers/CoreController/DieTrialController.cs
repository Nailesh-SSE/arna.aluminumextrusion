using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.DieTrial.Commands;
using Arna.Aluminium.Extrusion.Application.Core.DieTrial.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/dietrial")]
public class DieTrialController : ControllerBase
{
    private readonly ISender _sender;

    public DieTrialController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<DieTrialDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int? pageNumber = null, [FromQuery] int? pageSize = null, [FromQuery] string? searchTerm = null)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        var result = await _sender.Send(new GetAllDieTrialsQuery(effBranchId, effPlantId, allowedPlants, pageNumber, pageSize, searchTerm, AllowedBranchIds: allowedBranchIds));
        return Ok(result);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<DieTrialDto>>> GetPaged([FromQuery] int branchId = 0, [FromQuery] int plantId = 0, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50, [FromQuery] string? searchTerm = null, [FromQuery] string? sortBy = null, [FromQuery] bool sortDescending = false)
    {
        var (effBranchId, effPlantId, allowedPlants) = Request.ResolveScopeWithAllowedPlants(branchId, plantId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId);
        return Ok(await _sender.Send(new GetPagedDieTrialsQuery(effBranchId, effPlantId, allowedPlants, new PagedQueryRequest(pageNumber, pageSize, searchTerm, sortBy, sortDescending), AllowedBranchIds: allowedBranchIds)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DieTrialDto>> GetById(int id)
    {
        var (effBranchId, _, allowedPlants) = Request.ResolveScopeWithAllowedPlants();
        var result = await _sender.Send(new GetDieTrialByIdQuery(id));
        if (result == null || (effBranchId > 0 && result.BranchId != effBranchId) || (allowedPlants != null && allowedPlants.Any() && !allowedPlants.Contains(result.PlantId)))
            return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateDieTrialDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0 && dto.PlantId <= 0) dto.PlantId = effPlantId;
        dto.CreatedBy = Request.ResolveUserId(dto.CreatedBy);
        var result = await _sender.Send(new CreateDieTrialCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateDieTrialDto dto)
    {
        var (effBranchId, effPlantId) = Request.ResolveScope(dto.BranchId, dto.PlantId);
        dto.BranchId = effBranchId;
        if (effPlantId > 0 && dto.PlantId <= 0) dto.PlantId = effPlantId;
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new UpdateDieTrialCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = "ProductionSession")]
    [HttpPost("update/recover")]
    public async Task<ActionResult<Result>> Recover([FromBody] RecoverDieTrialDto dto, [FromServices] Application.Common.Interfaces.IApplicationDbContext context)
    {
        var (branch, plant, plants) = Request.ResolveScopeWithAllowedPlants();
        var branches = await Request.ResolveCompanyBranchIdsAsync(branch);
        var trial = await _sender.Send(new GetDieTrialByIdQuery(dto.Id));
        if (trial == null || (branch > 0 && trial.BranchId != branch) || (plant > 0 && trial.PlantId != plant) ||
            (branches != null && !branches.Contains(trial.BranchId)) ||
            (plants != null && plants.Any() && !plants.Contains(trial.PlantId)))
            return NotFound();
        if (!int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var actor) ||
            !await new Application.Common.Workflows.ToolingRecovery(context).CanRecoverAsync(actor, Request.ResolveRoleId(),
                "DieTrial", trial.BranchId, trial.PlantId, HttpContext.RequestAborted))
            return Ok(Result.Failure("You need trial edit permission for this plant."));
        return Ok(await _sender.Send(new RecoverDieTrialCommand(dto.Id, dto.Token, dto.Restart, dto.Reason, actor)));
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeleteDieTrialCommand(id, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
