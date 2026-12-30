using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.Core.Supplier.Commands;
using Arna.Aluminium.Extrusion.Application.Core.Supplier.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Api.Controllers.CoreController;

[ApiController]
[Route("api/supplier")]
public class SupplierController : ControllerBase
{
    private readonly ISender _sender;

    public SupplierController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<SupplierDto>>> GetAll([FromQuery] int branchId = 0, [FromQuery] int companyId = 0) {
        var (effBranchId, _) = Request.ResolveScope(branchId, 0);
        var result = await _sender.Send(new GetAllSuppliersQuery(effBranchId));
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        return Ok(result.FilterByCompanyBranches(allowedBranchIds, x => x.BranchId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplierDto>> GetById(int id)
    {
        var result = await _sender.Send(new GetSupplierByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateSupplierDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new CreateSupplierCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateSupplierDto dto)
    {
        var (effBranchId, _) = Request.ResolveScope(dto.BranchId, 0);
        dto.BranchId = effBranchId;
        var result = await _sender.Send(new UpdateSupplierCommand(dto));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteSupplierCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}

