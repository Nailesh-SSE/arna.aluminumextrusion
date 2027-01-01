using Arna.Aluminium.Extrusion.Api.Attributes;
using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.UsersInRole.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.AccessControlController;

[ApiController]
[Route("api/users-in-role")]
[AuthorizeGlobalAdmin]
public class UsersInRoleController : ControllerBase
{
    private readonly ISender _sender;

    public UsersInRoleController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<UsersInRoleDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0)
    {
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(branchId, companyId);
        var result = await _sender.Send(new GetAllUsersInRoleQuery(branchId));
        if (allowedBranchIds != null)
        {
            var set = allowedBranchIds.ToHashSet();
            result = result.Where(u => u.BranchId <= 0 || set.Contains(u.BranchId)).ToList();
        }
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsersInRoleDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetUsersInRoleByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateUsersInRoleDto dto)
    {
        var result = await _sender.Send(new CreateUsersInRoleCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateUsersInRoleDto dto)
    {
        var result = await _sender.Send(new UpdateUsersInRoleCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteUsersInRoleCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
