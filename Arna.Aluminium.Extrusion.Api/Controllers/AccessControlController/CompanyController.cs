using Arna.Aluminium.Extrusion.Api.Attributes;
using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.AccessControlController;

[ApiController]
[Route("api/company")]
public class CompanyController : ControllerBase
{
    private readonly ISender _sender;

    public CompanyController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<CompanyDto>>> GetAll()
    {
        bool isGlobal = string.Equals(Request.Headers["X-Is-Global"].FirstOrDefault(), "true", StringComparison.OrdinalIgnoreCase);
        int? filterHoId = isGlobal ? null : (Request.ResolveCompanyId() is int hoId && hoId > 0 ? hoId : -1);
        var result = await _sender.Send(new GetAllCompaniesQuery(filterHoId));
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CompanyDto>> GetById(int id)
    {
        bool isGlobal = string.Equals(Request.Headers["X-Is-Global"].FirstOrDefault(), "true", StringComparison.OrdinalIgnoreCase);
        if (!isGlobal && Request.ResolveCompanyId() != id)
            return NotFound();

        var result = await _sender.Send(new GetCompanyByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateCompanyDto dto)
    {
        dto.CreatedBy = Request.ResolveUserId(dto.CreatedBy);
        var result = await _sender.Send(new CreateCompanyCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateCompanyDto dto)
    {
        dto.UpdatedBy = Request.ResolveUserId(dto.UpdatedBy);
        var result = await _sender.Send(new UpdateCompanyCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        var result = await _sender.Send(new DeleteCompanyCommand(id, Request.ResolveUserId()));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
