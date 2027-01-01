using Arna.Aluminium.Extrusion.Api.Attributes;
using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.AccessControlController;

[ApiController]
[Route("api/configuration")]
[AuthorizeGlobalAdmin]
public class ConfigurationController : ControllerBase
{
    private readonly ISender _sender;

    public ConfigurationController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<ConfigurationDto>>> GetAll([FromQuery] int? branchId = null, [FromQuery] int companyId = 0)
    {
        int effBranchId = branchId.HasValue && branchId.Value > 0 ? branchId.Value : 0;
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        var result = await _sender.Send(new GetAllConfigurationQuery(branchId));
        if (allowedBranchIds != null)
        {
            var set = allowedBranchIds.ToHashSet();
            result = result.Where(c => !c.BranchId.HasValue || c.BranchId.Value <= 0 || set.Contains(c.BranchId.Value)).ToList();
        }
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ConfigurationDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetConfigurationByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("by-key-name")]
    public async Task<ActionResult<List<ConfigurationDto>>> GetByKeyName([FromQuery] string configKey, [FromQuery] string configName, [FromQuery] int? branchId = null)
    {
        var result = await _sender.Send(new GetByKeyNameQuery(configKey, configName, branchId));
        return Ok(result);
    }

    [HttpGet("check-duplicate")]
    public async Task<ActionResult<bool>> CheckDuplicate([FromQuery] int id, [FromQuery] int? branchId, [FromQuery] string configKey, [FromQuery] string configValue)
    {
        var result = await _sender.Send(new CheckDuplicateQuery(id, branchId, configKey, configValue));
        return Ok(result);
    }

    [HttpGet("search-keys")]
    public async Task<ActionResult<string[]>> SearchKeys([FromQuery] string search)
    {
        var result = await _sender.Send(new SearchKeysQuery(search ?? ""));
        return Ok(result);
    }

    [HttpGet("search-names")]
    public async Task<ActionResult<string[]>> SearchNames([FromQuery] string search)
    {
        var result = await _sender.Send(new SearchNamesQuery(search ?? ""));
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateConfigurationDto dto)
    {
        var result = await _sender.Send(new CreateConfigurationCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateConfigurationDto dto)
    {
        var result = await _sender.Send(new UpdateConfigurationCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteConfigurationCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
