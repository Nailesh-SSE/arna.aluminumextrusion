using Arna.Aluminium.Extrusion.Api.Attributes;
using Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.FormBusinessRules.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.AccessControlController;

[ApiController]
[Route("api/form-business-rules")]
[AuthorizeGlobalAdmin]
public class FormBusinessRulesController : ControllerBase
{
    private readonly ISender _sender;

    public FormBusinessRulesController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<FormBusinessRulesDto>>> GetAll([FromQuery] int formId = 0)
    {
        var result = await _sender.Send(new GetAllFormBusinessRulesQuery(formId));
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FormBusinessRulesDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetFormBusinessRulesByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateFormBusinessRulesDto dto)
    {
        var result = await _sender.Send(new CreateFormBusinessRulesCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateFormBusinessRulesDto dto)
    {
        var result = await _sender.Send(new UpdateFormBusinessRulesCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeleteFormBusinessRulesCommand(id));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
