using Arna.Aluminium.Extrusion.Api.Attributes;
using Arna.Aluminium.Extrusion.Api.Extensions;
using Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.Branch.Queries;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Arna.Aluminium.Extrusion.Api.Controllers.AccessControlController;

[ApiController]
[Route("api/branch")]
public class BranchController : ControllerBase
{
    private readonly ISender _sender;

    public BranchController(ISender sender) => _sender = sender;

    [HttpGet]
    public async Task<ActionResult<List<BranchDto>>> GetAll()
    {
        var result = await _sender.Send(new GetAllBranchQuery());

        // Non-global users can only see branches within their authorised scope
        var isGlobalHeader = string.Equals(Request.Headers["X-Is-Global"].FirstOrDefault(), "true", StringComparison.OrdinalIgnoreCase);
        if (!isGlobalHeader)
        {
            if (Request.IsCompanyScoped())
            {
                int companyId = Request.ResolveCompanyId();
                var allowedBranches = Request.ResolveAllowedBranchIds();
                result = result.Where(c =>
                    (companyId > 0 && c.CompanyId == companyId) ||
                    (allowedBranches.Count > 0 && allowedBranches.Contains(c.Id))).ToList();
            }
            else if (int.TryParse(Request.Headers["X-Branch-Id"].FirstOrDefault(), out int branchId) && branchId > 0)
            {
                result = result.Where(c => c.Id == branchId).ToList();
            }
        }

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BranchDto>> GetById(int id)
    {
        var isGlobalHeader = string.Equals(Request.Headers["X-Is-Global"].FirstOrDefault(), "true", StringComparison.OrdinalIgnoreCase);
        var result = await _sender.Send(new GetBranchByIdQuery(id));
        if (result == null) return NotFound();

        if (!isGlobalHeader)
        {
            if (Request.IsCompanyScoped())
            {
                int companyId = Request.ResolveCompanyId();
                if (result.CompanyId != companyId)
                    return NotFound();
            }
            else if (int.TryParse(Request.Headers["X-Branch-Id"].FirstOrDefault(), out int branchId) && branchId > 0 && id != branchId)
            {
                return NotFound();
            }
        }

        return Ok(result);
    }

    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<BranchDto>>> GetByUserId(int userId)
    {
        var result = await _sender.Send(new GetBranchByUserIdQuery(userId));
        return Ok(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateBranchDto dto)
    {
        var result = await _sender.Send(new CreateBranchCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateBranchDto dto)
    {
        var result = await _sender.Send(new UpdateBranchCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [AuthorizeGlobalAdmin]
    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteBranchCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
