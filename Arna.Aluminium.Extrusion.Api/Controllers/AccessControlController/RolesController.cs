using Arna.Aluminium.Extrusion.Application.AccessControl.Role.Commands;
using Arna.Aluminium.Extrusion.Application.AccessControl.Role.Queries;
using Arna.Aluminium.Extrusion.Infrastructure.DB_Connection;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Arna.Aluminium.Extrusion.Api.Extensions;

namespace Arna.Aluminium.Extrusion.Api.Controllers.AccessControlController;

[ApiController]
[Route("api/roles")]
public class RolesController : ControllerBase
{
    private readonly ISender _sender;
    private readonly ApplicationDbContext _context;

    public RolesController(ISender sender, ApplicationDbContext context)
    {
        _sender = sender;
        _context = context;
    }

    private async Task<bool> IsCallerGlobalAsync()
    {
        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int callerId);
        if (callerId <= 0) return false;

        return await _context.Users.AsNoTracking()
            .Where(u => u.Id == callerId && !u.IsDelete && u.IsActive)
            .Select(u => u.IsGlobal)
            .FirstOrDefaultAsync();
    }

    [HttpGet]
    public async Task<ActionResult<List<RoleDto>>> GetAll([FromQuery] int roleId = 0, [FromQuery] int branchId = 0, [FromQuery] int companyId = 0)
    {
        bool isCallerGlobal = await IsCallerGlobalAsync();
        var (effBranchId, _) = Request.ResolveScope(branchId);
        var allowedBranchIds = await Request.ResolveCompanyBranchIdsAsync(effBranchId, companyId);
        var result = await _sender.Send(new GetAllRoleQuery(roleId, effBranchId));
        if (!isCallerGlobal)
        {
            // Non-global users can never see SuperAdmin (Id == 1) or pure global roles (no Company/Branch/Plant)
            int effCompanyId = Request.ResolveCompanyId(companyId);
            result = result.Where(r =>
                r.Id != 1 &&
                (
                    (r.BranchId.HasValue && (effBranchId <= 0 || r.BranchId.Value == effBranchId)) ||
                    (effCompanyId > 0 && r.CompanyId == effCompanyId && (!r.BranchId.HasValue || r.BranchId.Value <= 0))
                )).ToList();

            if (allowedBranchIds != null)
            {
                var set = allowedBranchIds.ToHashSet();
                result = result.Where(r =>
                    (effCompanyId > 0 && r.CompanyId == effCompanyId && (!r.BranchId.HasValue || r.BranchId.Value <= 0)) ||
                    (r.BranchId.HasValue && set.Contains(r.BranchId.Value))).ToList();
            }
        }
        else if (allowedBranchIds != null)
        {
            int effCompanyId = Request.ResolveCompanyId(companyId);
            var set = allowedBranchIds.ToHashSet();
            result = result.Where(r =>
                r.IsGlobalRole ||
                (effCompanyId > 0 && r.CompanyId == effCompanyId) ||
                (r.BranchId.HasValue && set.Contains(r.BranchId.Value))).ToList();
        }
        return Ok(result);
    }

    [HttpGet("by-level")]
    public async Task<ActionResult<List<RoleDto>>> GetByLevel([FromQuery] int sessionRoleId = 1)
    {
        bool isCallerGlobal = await IsCallerGlobalAsync();
        var result = await _sender.Send(new GetRolesByLevelQuery(sessionRoleId));
        if (!isCallerGlobal)
        {
            result = result.Where(r => r.Id != 1 && !r.IsGlobalRole).ToList();
        }
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoleDto>> GetById(int id)
    {
        if (id == 1 && !await IsCallerGlobalAsync())
        {
            return NotFound();
        }

        var result = await _sender.Send(new GetRoleByIdQuery(id));
        if (result == null) return NotFound();

        if (result.IsGlobalRole && !await IsCallerGlobalAsync())
        {
            return NotFound();
        }

        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<ActionResult<Result<int>>> Create([FromBody] CreateRoleDto dto)
    {
        bool hasAnyScope = (dto.CompanyId.HasValue && dto.CompanyId.Value > 0)
                        || (dto.BranchId.HasValue && dto.BranchId.Value > 0)
                        || (dto.PlantId.HasValue && dto.PlantId.Value > 0);
        if (!hasAnyScope && !await IsCallerGlobalAsync())
        {
            return BadRequest(Result<int>.Failure("Only Global Administrators can configure global scope."));
        }

        var result = await _sender.Send(new CreateRoleCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("update")]
    public async Task<ActionResult<Result>> Update([FromBody] UpdateRoleDto dto)
    {
        if (dto.Id == 1 && !await IsCallerGlobalAsync())
        {
            return BadRequest(Result.Failure("Only Global Administrators can modify the Super Administrator role."));
        }

        var result = await _sender.Send(new UpdateRoleCommand { Dto = dto });
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }

    [HttpPost("delete/{id:int}")]
    public async Task<ActionResult<Result>> Delete(int id)
    {
        if (id == 1)
        {
            return BadRequest(Result.Failure("The default Super Administrator system role cannot be deleted."));
        }

        int.TryParse(Request.Headers["X-User-Id"].FirstOrDefault(), out int deletedBy);
        var result = await _sender.Send(new DeleteRoleCommand(id, deletedBy > 0 ? deletedBy : 1));
        return result.IsSuccess ? Ok(result) : BadRequest(result);
    }
}
