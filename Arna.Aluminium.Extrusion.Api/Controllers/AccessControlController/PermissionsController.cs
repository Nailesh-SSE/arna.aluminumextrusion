using Arna.Aluminium.Extrusion.Api.Attributes;
using Arna.Aluminium.Extrusion.Application.AccessControl.FormRulesPermission.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.FormRulesPermission.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.AccessControlController;

[ApiController]
[Route("api/permissions")]
public class PermissionsController : ControllerBase
{
    private readonly ISender _sender;

    public PermissionsController(ISender sender) => _sender = sender;

    [AuthorizeGlobalAdmin]
    [HttpGet("by-role/{roleId:int}")]
    public async Task<ActionResult<List<FormRulesPermissionDto>>> GetByRole(int roleId)
    {
        var result = await _sender.Send(new GetRolePermissionsQuery(roleId));
        return Ok(result);
    }

    [HttpGet("grouped/{roleId:int}")]
    public async Task<ActionResult<Dictionary<string, List<string>>>> GetGroupedRolePermissions(int roleId)
    {
        var result = await _sender.Send(new GetGroupedRolePermissionsQuery(roleId));
        return Ok(result);
    }

    [HttpGet("check-rights")]
    public async Task<ActionResult<RoleRightsResponseDto>> CheckRoleRights([FromQuery] string formName, [FromQuery] int roleId)
    {
        var result = await _sender.Send(new CheckRoleRightsQuery(formName, roleId));
        return Ok(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpPost("save")]
    public async Task<ActionResult<Result>> Save([FromBody] SaveFormPermissionDto dto)
    {
        var result = await _sender.Send(new SaveFormPermissionCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
