using Arna.Aluminium.Extrusion.Api.Attributes;
using Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.AccessControlController;

[ApiController]
[Route("api/forms")]
public class FormController : ControllerBase
{
    private readonly ISender _sender;

    public FormController(ISender sender) => _sender = sender;

    [AuthorizeGlobalAdmin]
    [HttpGet]
    public async Task<ActionResult<List<FormDto>>> GetAll()
    {
        var result = await _sender.Send(new GetAllFormQuery());
        return Ok(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FormDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetFormByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpGet("parent/{parentId:int}")]
    public async Task<ActionResult<List<FormDto>>> GetByParentId(int parentId)
    {
        var result = await _sender.Send(new GetFormByParentIdQuery(parentId));
        return Ok(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpGet("check-code/{formCode}")]
    public async Task<ActionResult<FormDto>> CheckFormCode(string formCode)
    {
        var result = await _sender.Send(new CheckFormCodeQuery(formCode));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("by-role")]
    public async Task<ActionResult<List<FormDto>>> GetMenuFormsByRole([FromQuery] int roleId, [FromQuery] int branchId = 0)
    {
        var result = await _sender.Send(new GetMenuFormsByRoleQuery(roleId, branchId));
        return Ok(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateFormsDto dto)
    {
        var result = await _sender.Send(new CreateFormCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateFormsDto dto)
    {
        var result = await _sender.Send(new UpdateFormCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteFormCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
